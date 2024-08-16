using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessType;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Create;

public class CreateBusinessTypeCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string BusinessType { get; set; }
     public string? MasterBusinessTypeId { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? BusinessTypeCode { get; set; }
     public string? BusinessTypeId = Guid.NewGuid().ToString();
    internal class CreateBusinessTypeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateBusinessTypeCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateBusinessTypeCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TYPE");
            try
            {
                var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                    .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstBusinessTypeUtilityCommand crmMstBusinessTypeUtilityCommand =
                    new CrmMstBusinessTypeUtilityCommand();
                List<string?> businessTypePrefixCode = crmMstBusinessTypeUtilityCommand.GetBusinessTypeCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(businessTypePrefixCode[0]);
                request.BusinessTypeCode = businessTypePrefixCode[1]??"";
                var businessType = mapper.Map<CrmMstBusinessTypeEntity>(request);
                businessType.CompanyCode = systemSessionDetails.CompanyCode;
                businessType.LocationCode = systemSessionDetails.LocationCode;
                businessType.BranchCode = systemSessionDetails.BranchCode;
                businessType.NodeCode = systemSessionDetails.NodeCode;
                businessType.FinancialYearId = systemSessionDetails.FinancialYearId;
                businessType.CreatedBy = systemSessionDetails.UserId;
                businessType.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstBusinessType.InsertOneAsync(session, businessType,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_BUSINESS_TYPE", businessType.BusinessTypeId??string.Empty,null, businessType,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (businessType.BusinessTypeId != null)
                    {
                        return new ApiResponse<string>(
                            businessType.BusinessTypeId  ?? string.Empty,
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
