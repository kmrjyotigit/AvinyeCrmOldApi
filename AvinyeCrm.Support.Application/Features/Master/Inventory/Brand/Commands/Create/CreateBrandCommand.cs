using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessTrade;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.Inventory.Brand.Commands.Create;

public class CreateBusinessTradeCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string BusinessTrade { get; set; }
     public string? MasterBusinessTradeId { get; set; } = null;
     public int? IsActive { get; set; } = 1;
     public int? IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? BusinessTradeCode { get; set; }
     public string? BusinessTradeId = Guid.NewGuid().ToString();
    internal class CreateBusinessTradeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateBusinessTradeCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateBusinessTradeCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TRADE");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstBusinessTradeUtilityCommand crmMstBusinessTradeUtilityCommand =
                    new CrmMstBusinessTradeUtilityCommand();
                List<string?> businessTradePrefixCode = crmMstBusinessTradeUtilityCommand.GetBusinessTradeCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(businessTradePrefixCode[0]);
                request.BusinessTradeCode = businessTradePrefixCode[1]??"";
                var businessTrade = mapper.Map<CrmMstBusinessTradeEntity>(request);
                businessTrade.CompanyCode = systemSessionDetails.CompanyCode;
                businessTrade.LocationCode = systemSessionDetails.LocationCode;
                businessTrade.BranchCode = systemSessionDetails.BranchCode;
                businessTrade.NodeCode = systemSessionDetails.NodeCode;
                businessTrade.FinancialYearId = systemSessionDetails.FinancialYearId;
                businessTrade.CreatedBy = systemSessionDetails.UserId;
                businessTrade.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstBusinessTrade.InsertOneAsync(session, businessTrade,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_BUSINESS_TRADE", businessTrade.BusinessTradeId??string.Empty,null, businessTrade,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (businessTrade.BusinessTradeId != null)
                    {
                        return new ApiResponse<string>(
                            businessTrade.BusinessTradeId  ?? string.Empty,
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

