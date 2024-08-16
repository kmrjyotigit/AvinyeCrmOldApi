using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Update
{
    public  class UpdateDesignationCommand : IRequest<ApiResponse<string>>
    {
         public string? OfflineId { get; set; }
         public required string Designation { get; set; }
         public string? MasterDesignationId { get; set; } = null;
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public required string ModifiedBy { get; set; }
         public string? SessionId { get; set; }
         public required string DesignationId { get; set; }
        internal class UpdateDesignationCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateDesignationCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateDesignationCommand request, CancellationToken cancellationToken)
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
                    var filter = Builders<CrmMstDesignationEntity>.Filter.Eq(x => x.DesignationId, request.DesignationId);
                    var oldLeadType = await applicationDbContext.CrmMstDesignation.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldLeadType == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Contact type not found", "ERROR");
                    }
                    var updateDesignation = Builders<CrmMstDesignationEntity>.Update
                        .Set(x => x.Designation, request.Designation)
                        .Set(x => x.MasterDesignationId, request.MasterDesignationId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstDesignation.UpdateOneAsync(session, filter,
                        updateDesignation,
                        cancellationToken: cancellationToken);

                    var newLeadType = await applicationDbContext.CrmMstDesignation.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_DESIGNATION",
                        request.DesignationId, oldLeadType, newLeadType, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.DesignationId,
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

