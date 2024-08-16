using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.LeadType;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Create;

public class CreateLeadTypeCommand :IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
    public required string LeadType { get; set; }
    public string? MasterLeadTypeId { get; set; } = null;
    public byte IsActive { get; set; } = 1;
    public byte IsDeleted { get; set; } = 0;
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
    public int? RecordNumber { get; set; }
    public string? LeadTypeCode { get; set; }
    public string? LeadTypeId = Guid.NewGuid().ToString();
    internal class CreateLeadTypeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateLeadTypeCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateLeadTypeCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE-LED_TYPE");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstLeadTypeUtilityCommand crmMstLeadTypeUtilityCommand =
                    new CrmMstLeadTypeUtilityCommand();
                List<string?> leadTypePrefixCode = crmMstLeadTypeUtilityCommand.GetLeadTypeCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(leadTypePrefixCode[0]);
                request.LeadTypeCode = leadTypePrefixCode[1]?.ToString();
                var leadType = mapper.Map<CrmMstLeadTypeEntity>(request);
                leadType.CompanyCode = systemSessionDetails.CompanyCode;
                leadType.LocationCode = systemSessionDetails.LocationCode;
                leadType.BranchCode = systemSessionDetails.BranchCode;
                leadType.NodeCode = systemSessionDetails.NodeCode;
                leadType.FinancialYearId = systemSessionDetails.FinancialYearId;
                leadType.CreatedBy = systemSessionDetails.UserId;
                leadType.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstLeadType.InsertOneAsync(session, leadType,
                        cancellationToken: cancellationToken);

                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_LED_TYPE", leadType.LeadTypeId,null, leadType,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (leadType.LeadType != null)
                    {
                        return new ApiResponse<string>(
                            leadType.LeadTypeId ?? string.Empty,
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

