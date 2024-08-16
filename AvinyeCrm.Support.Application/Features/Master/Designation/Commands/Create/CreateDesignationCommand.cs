using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.Department;
using AvinyeCrm.Support.Application.Features.Utility.Commands.Designation;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Create;

public class CreateDesignationCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string Designation { get; set; }
     public string? MasterDesignationId { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? DesignationCode { get; set; }
     public string? DesignationId = Guid.NewGuid().ToString();
    internal class CreateDepartmentCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateDesignationCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateDesignationCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_DESIGNATION");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstDesignationUtilityCommand crmMstDesignationUtilityCommand =
                    new CrmMstDesignationUtilityCommand();
                List<string?> leadTypePrefixCode = crmMstDesignationUtilityCommand.GetDesignationCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(leadTypePrefixCode[0]);
                request.DesignationCode = leadTypePrefixCode[1]??"";
                var designation = mapper.Map<CrmMstDesignationEntity>(request);
                designation.CompanyCode = systemSessionDetails.CompanyCode;
                designation.LocationCode = systemSessionDetails.LocationCode;
                designation.BranchCode = systemSessionDetails.BranchCode;
                designation.NodeCode = systemSessionDetails.NodeCode;
                designation.FinancialYearId = systemSessionDetails.FinancialYearId;
                designation.CreatedBy = systemSessionDetails.UserId;
                designation.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstDesignation.InsertOneAsync(session, designation,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_DESIGNATION", designation.DesignationId??string.Empty,null, designation,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (designation.DesignationId != null)
                    {
                        return new ApiResponse<string>(
                            designation.DesignationId  ?? string.Empty,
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

