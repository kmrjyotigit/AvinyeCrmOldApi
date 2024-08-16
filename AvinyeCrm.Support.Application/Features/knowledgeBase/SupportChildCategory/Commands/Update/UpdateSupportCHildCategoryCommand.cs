using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Update
{
    public  class UpdateSupportChildCategoryCommand : IRequest<ApiResponse<string>>
    {
         public required string SupportChildCategory { get; set; }
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public string? ModifiedBy { get; set; }
         public DateTime? ModifiedOn { get; set; } = DateTime.Now;
         public string?SessionId { get; set; }
         public required string SupportChildCategoryId { get; set; }
        internal class UpdateSupportChildCategoryCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateSupportChildCategoryCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateSupportChildCategoryCommand request, CancellationToken cancellationToken)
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
                    var filter = Builders<CrmMstSupportChildCategoryEntity>.Filter.Eq(x => x.SupportChildCategoryId, request.SupportChildCategoryId);
                    var oldDepartment = await applicationDbContext.CrmMstSupportChildCategory.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldDepartment == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Business Trade not found", "ERROR");
                    }
                    var updateSupportChildCategory = Builders<CrmMstSupportChildCategoryEntity>.Update
                        .Set(x => x.SupportChildCategory, request.SupportChildCategory)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstSupportChildCategory.UpdateOneAsync(session, filter,
                        updateSupportChildCategory,
                        cancellationToken: cancellationToken);
                    var newSupportChildCategory = await applicationDbContext.CrmMstSupportChildCategory.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_BUSINESS_TRADE",
                        request.SupportChildCategoryId, oldDepartment, newSupportChildCategory, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.SupportChildCategoryId,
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


//
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.Master;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Update
// {
//     public  class UpdateSupportChildCategoryCommand : IRequest<ApiResponse<string>>
//     {
//         public required string SupportChildCategory { get; set; }
//         public string? SupportCategoryGlobalId { get; set; } = null;
//         public byte IsActive { get; set; } = 1;
//         public byte IsDeleted { get; set; } = 0;
//         public string? ModifiedBy { get; set; }
//         public DateTime? ModifiedOn { get; set; } = DateTime.Now;
//         public string? CompanyCode { get; set; } = "COM-101";
//         public string? LocationCode { get; set; }="LOC-101";
//         public string? BranchCode { get; set; }="BRA-101";
//         public string? NodeCode { get; set; }="NOC-101";
//         public string? FinancialYearId { get; set; }="FY-101";
//         public string?SessionId { get; set; }
//         public string? SupportChildCategoryId { get; set; }
//         internal class UpdateSupportCategoryCommandHandler(ICrMDbContext applicationDbContext)
//             : IRequestHandler<UpdateSupportChildCategoryCommand, ApiResponse<string>>
//         {
//             public async Task<ApiResponse<string>> Handle(UpdateSupportChildCategoryCommand request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var filterOrganizationType = Builders<CrmMstSupportChildCategoryEntity>.Filter
//                         .Eq(x => x.SupportChildCategoryId, request.SupportChildCategoryId);
//                     if (filterOrganizationType != null)
//                     {
//                         var updateOrganizationType = Builders<CrmMstSupportChildCategoryEntity>.Update
//                             .Set(x => x.SupportChildCategory, request.SupportChildCategory)
//                             .Set(x => x.SupportCategoryId, request.SupportCategoryGlobalId)
//                             .Set(x => x.SupportChildCategoryId, request.SupportChildCategoryId)
//
//                             .Set(x => x.IsActive, request.IsActive)
//                             .Set(x => x.IsDeleted, request.IsDeleted)
//                             .Set(x => x.LastModifiedBy, request.ModifiedBy)
//                             .Set(x => x.LastModifiedOn, DateTime.Now)
//                             .Set(x => x.CompanyCode, request.CompanyCode)
//                             .Set(x => x.LocationCode, request.LocationCode)
//                             .Set(x => x.BranchCode, request.BranchCode)
//                             .Set(x => x.NodeCode, request.NodeCode)
//                             .Set(x => x.FinancialYearId, request.FinancialYearId);
//                         await applicationDbContext.CrmMstSupportChildCategory.UpdateOneAsync(session, filterOrganizationType,
//                             updateOrganizationType,
//                             cancellationToken: cancellationToken);
//                         await session.CommitTransactionAsync(cancellationToken);
//                         return new ApiResponse<string>(request.SupportChildCategoryId.ToString(),
//                             "Record Update successfully");
//                     }
//                     else
//                     {
//                         return new ApiResponse<string>(request.SupportChildCategoryId.ToString(), "Record Not Found");
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ex.Message, "Error");
//                 }
//             }
//         }
//     }
// }
