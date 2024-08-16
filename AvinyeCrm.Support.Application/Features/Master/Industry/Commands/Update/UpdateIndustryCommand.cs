using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Update
{
    public class UpdateIndustryCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public required string Industry { get; set; }
        public string? MasterIndustryId { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public required string ModifiedBy { get; set; }
        public string? SessionId { get; set; }
        public required string IndustryId { get; set; }

        internal class UpdateIndustryCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateIndustryCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateIndustryCommand request,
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
                        Builders<CrmMstIndustryEntity>.Filter.Eq(x => x.IndustryId, request.IndustryId);
                    var oldDepartment = await applicationDbContext.CrmMstIndustry.Find(filter)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (oldDepartment == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Business Trade not found", "ERROR");
                    }

                    var updateBusinessTrade = Builders<CrmMstIndustryEntity>.Update
                        .Set(x => x.Industry, request.Industry)
                        .Set(x => x.MasterIndustryId, request.MasterIndustryId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstIndustry.UpdateOneAsync(session, filter,
                        updateBusinessTrade,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    var newLeadType = await applicationDbContext.CrmMstIndustry.Find(filter)
                        .FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_BUSINESS_TRADE",
                        request.IndustryId, oldDepartment, newLeadType, systemSessionDetails, cancellationToken);
                    return new ApiResponse<string>(
                        request.IndustryId,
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
