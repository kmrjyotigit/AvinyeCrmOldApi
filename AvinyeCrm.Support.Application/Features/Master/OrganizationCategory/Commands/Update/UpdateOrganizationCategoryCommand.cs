using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Update
{
    public  class UpdateOrganizationCategoryCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
         public required string OrganizationCategory { get; set; }
         public string? MasterOrganizationCategoryId { get; set; } = null;
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public required string ModifiedBy { get; set; }
         public string? SessionId { get; set; }
         public required string OrganizationCategoryId { get; set; }
        internal class UpdateOrganizationCategoryCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateOrganizationCategoryCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateOrganizationCategoryCommand request, CancellationToken cancellationToken)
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
                    var filter = Builders<CrmMstOrganizationCategoryEntity>.Filter.Eq(x => x.OrganizationCategoryId, request.OrganizationCategoryId);
                    var oldDepartment = await applicationDbContext.CrmMstOrganizationCategory.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldDepartment == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Organization Category  not found", "ERROR");
                    }
                    var updateOrganizationCategory = Builders<CrmMstOrganizationCategoryEntity>.Update
                        .Set(x => x.OrganizationCategory, request.OrganizationCategory)
                        .Set(x => x.MasterOrganizationCategoryId, request.MasterOrganizationCategoryId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstOrganizationCategory.UpdateOneAsync(session, filter,
                        updateOrganizationCategory,
                        cancellationToken: cancellationToken);

                    var newLeadType = await applicationDbContext.CrmMstOrganizationCategory.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_ORGANIZATION_CATEGORY",
                        request.OrganizationCategoryId, oldDepartment, newLeadType, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.OrganizationCategoryId,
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

