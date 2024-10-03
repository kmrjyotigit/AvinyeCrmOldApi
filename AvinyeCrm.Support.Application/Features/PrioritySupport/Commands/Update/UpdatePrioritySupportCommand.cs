using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Update;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Update
{
    public class UpdatePrioritySupportCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public required string BusinessTrade { get; set; }
        public string? MasterBusinessTradeId { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public required string ModifiedBy { get; set; }
        public string? SessionId { get; set; }
        public required string BusinessTradeId { get; set; }

        internal class UpdateBusinessTradeCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateBusinessTradeCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateBusinessTradeCommand request,
                CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session = await startSession.StartDatabaseSession(cancellationToken);
                var auditService = new AuditService(applicationDbContext,session);
                try
                {
                    var systemSessionDetails =
                        new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.ModifiedBy,
                            request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired",
                            "SESSION_EXPIRE");
                    }

                    var filter =
                        Builders<CrmMstBusinessTradeEntity>.Filter.Eq(x => x.BusinessTradeId, request.BusinessTradeId);
                    var oldDepartment = await applicationDbContext.CrmMstBusinessTrade.Find(filter)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (oldDepartment == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Business Trade not found", "ERROR");
                    }

                    var updateBusinessTrade = Builders<CrmMstBusinessTradeEntity>.Update
                        .Set(x => x.BusinessTradeId, request.BusinessTradeId)
                        .Set(x => x.MasterBusinessTradeId, request.MasterBusinessTradeId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstBusinessTrade.UpdateOneAsync(session, filter,
                        updateBusinessTrade,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    var newLeadType = await applicationDbContext.CrmMstBusinessTrade.Find(filter)
                        .FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_BUSINESS_TRADE",
                        request.BusinessTradeId, oldDepartment, newLeadType, systemSessionDetails, cancellationToken);
                    return new ApiResponse<string>(
                        request.BusinessTradeId,
                        "Update",
                        "Record update successfully",
                        "SUCCESS"
                    );
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(string.Empty, "Error", "Something went wrong: " + ex.Message,
                        "ERROR");
                }
            }
        }
    }
}
