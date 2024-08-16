using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Update
{
    public  class UpdateContactTypeCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
         public required string ContactType { get; set; }
         public string? MasterContactTypeId { get; set; } = null;
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public required string ModifiedBy { get; set; }
         public string? SessionId { get; set; }
         public string? FinancialYearId { get; set; }="FY-101";
         public required string ContactTypeId { get; set; }
        internal class UpdateContactTypeCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateContactTypeCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateContactTypeCommand request, CancellationToken cancellationToken)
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
                    var filter = Builders<CrmMstContactTypeEntity>.Filter.Eq(x => x.ContactTypeId, request.ContactTypeId);
                    var oldLeadType = await applicationDbContext.CrmMstContactType.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldLeadType == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Contact type not found", "ERROR");
                    }
                    var updateContactType = Builders<CrmMstContactTypeEntity>.Update
                        .Set(x => x.ContactType, request.ContactType)
                        .Set(x => x.MasterContactTypeId, request.MasterContactTypeId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstContactType.UpdateOneAsync(session, filter,
                        updateContactType,
                        cancellationToken: cancellationToken);

                    var newLeadType = await applicationDbContext.CrmMstContactType.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_CONTACT_TYPE",
                        request.ContactTypeId, oldLeadType, newLeadType, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.ContactTypeId,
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

