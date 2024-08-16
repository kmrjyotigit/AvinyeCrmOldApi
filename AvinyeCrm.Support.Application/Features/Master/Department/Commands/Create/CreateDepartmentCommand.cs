using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.Department;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.Department.Commands.Create;

public class CreateDepartmentCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string Department { get; set; }
     public string? MasterDepartmentId { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? DepartmentCode { get; set; }
     public string? DepartmentId = Guid.NewGuid().ToString();
    internal class CreateDepartmentCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateDepartmentCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_DEPARTMENT");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstDepartmentUtilityCommand crmMstDepartmentUtilityCommand =
                    new CrmMstDepartmentUtilityCommand();
                List<string?> leadTypePrefixCode = crmMstDepartmentUtilityCommand.GetDepartmentCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(leadTypePrefixCode[0]);
                request.DepartmentCode = leadTypePrefixCode[1]??"";
                var department = mapper.Map<CrmMstDepartmentEntity>(request);
                department.CompanyCode = systemSessionDetails.CompanyCode;
                department.LocationCode = systemSessionDetails.LocationCode;
                department.BranchCode = systemSessionDetails.BranchCode;
                department.NodeCode = systemSessionDetails.NodeCode;
                department.FinancialYearId = systemSessionDetails.FinancialYearId;
                department.CreatedBy = systemSessionDetails.UserId;
                department.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstDepartment.InsertOneAsync(session, department,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_DEPARTMENT", department.DepartmentId??string.Empty,null, department,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (department.DepartmentId != null)
                    {
                        return new ApiResponse<string>(
                            department.DepartmentId  ?? string.Empty,
                            "Saved",
                            "Record saved successfully",
                            "SUCCESS"
                        );
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(string.Empty, "Error", "Something went wrong", "ERROR");
                    }
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new ApiResponse<string>(string.Empty, "Error", "Something went wrong: " + ex.Message, "ERROR");
            }
        }
    }
}
