using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Update
{
    public  class UpdateContactGroupCommand : IRequest<ApiResponse<string>>
    {
         public string? OfflineId { get; set; }
         public required string ContactGroup { get; set; }
         public string? MasterContactGroupId { get; set; } = null;
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public required string ModifiedBy { get; set; }
         public string? SessionId { get; set; }
         public required string ContactGroupId { get; set; }
        internal class UpdateContactGroupCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateContactGroupCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateContactGroupCommand request, CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session = await startSession.StartDatabaseSession(cancellationToken);
                var auditService = new AuditService(applicationDbContext,session);
                try
                {
                    var systemSessionDetails = new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.ModifiedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }
                    var filter = Builders<CrmMstContactGroupEntity>.Filter.Eq(x => x.ContactGroupId, request.ContactGroupId);
                    var oldLeadType = await applicationDbContext.CrmMstContactGroup.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldLeadType == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Contact type not found", "ERROR");
                    }
                    var updateContactType = Builders<CrmMstContactGroupEntity>.Update
                        .Set(x => x.ContactGroup, request.ContactGroup)
                        .Set(x => x.MasterContactGroupId, request.MasterContactGroupId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstContactGroup.UpdateOneAsync(session, filter,
                        updateContactType,
                        cancellationToken: cancellationToken);
                    var newLeadType = await applicationDbContext.CrmMstContactGroup.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_CONTACT_GROUP",
                        request.ContactGroupId, oldLeadType, newLeadType, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.ContactGroupId,
                        "Update",
                        "Record update successfully",
                        "SUCCESS"
                    );
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(string.Empty, "Error", "Something went wrong: " + ex.Message, "ERROR");
                }
            }
        }
    }
}
