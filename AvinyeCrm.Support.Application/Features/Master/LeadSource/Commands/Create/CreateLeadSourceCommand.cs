using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.LeadSource;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Create;

public class CreateLeadSourceCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string LeadSource { get; set; }
     public string? MasterLeadSourceId { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? LeadSourceCode { get; set; }
     public string? LeadSourceId = Guid.NewGuid().ToString();
    internal class CreateLeadSourceCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateLeadSourceCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateLeadSourceCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_LED_SOURCE");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstLeadSourceUtilityCommand crmMstLeadSourceUtilityCommand =
                     new CrmMstLeadSourceUtilityCommand();
                 List<string?> leadSourcePrefixCode = crmMstLeadSourceUtilityCommand.GetLeadSourceCode(applicationDbContext);
                 request.RecordNumber =Convert.ToInt32(leadSourcePrefixCode[0]);
                 request.LeadSourceCode = leadSourcePrefixCode[1]?.ToString();
                 var leadSource = mapper.Map<CrmMstLeadSourceEntity>(request);
                 leadSource.CompanyCode = systemSessionDetails.CompanyCode;
                 leadSource.LocationCode = systemSessionDetails.LocationCode;
                 leadSource.BranchCode = systemSessionDetails.BranchCode;
                 leadSource.NodeCode = systemSessionDetails.NodeCode;
                 leadSource.FinancialYearId = systemSessionDetails.FinancialYearId;
                 leadSource.CreatedBy = systemSessionDetails.UserId;
                 leadSource.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstLeadSource.InsertOneAsync(session, leadSource,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_LED_SOURCE", leadSource.LeadSourceId??string.Empty,null, leadSource,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (leadSource.LeadSourceId != null)
                    {
                        return new ApiResponse<string>(
                            leadSource.LeadSourceId ?? string.Empty,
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

