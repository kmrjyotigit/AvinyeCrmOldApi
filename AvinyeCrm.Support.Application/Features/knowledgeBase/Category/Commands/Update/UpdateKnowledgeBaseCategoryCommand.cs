using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Update
{
    public  class UpdateKnowledgeBaseCategoryCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public required string KnowledgeBaseCategory { get; set; }
        public string? KnowledgeBaseCategoryShortDetail { get; set; } = null;
        public string? SupportCategoryId { get; set; } = null;
        public string? SupportCategory { get; set; } = null;
        public string? SupportTypeId { get; set; } = null;
        public string? SupportGroup { get; set; } = null;
        public int? PriorityIndex { get; set; } = null;
        public string? SupportTat { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public string? ModifiedBy { get; set; }
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public string?SessionId { get; set; }
        public int? RecordNumber { get; set; }
        public string? KnowledgeBaseCategoryCode { get; set; }
        public readonly string? KnowledgeBaseCategoryId = Guid.NewGuid().ToString();

        internal class UpdateKnowledgeBaseCategoryCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateKnowledgeBaseCategoryCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateKnowledgeBaseCategoryCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterKnowledgeBase = Builders<CrmMstKnowledgeBaseCategoryEntity>.Filter
                        .Eq(x => x.KnowledgeBaseCategoryId, request.KnowledgeBaseCategoryId);
                    if (filterKnowledgeBase != null)
                    {
                        var updateKnowledgeBase = Builders<CrmMstKnowledgeBaseCategoryEntity>.Update
                            .Set(x => x.KnowledgeBaseCategory, request.KnowledgeBaseCategory)
                            .Set(x => x.KnowledgeBaseCategoryShortDetail, request.KnowledgeBaseCategoryShortDetail)
                            .Set(x => x.PriorityIndex, request.PriorityIndex)
                            .Set(x => x.SupportTat, request.SupportTat)
                            .Set(x => x.SupportCategory, request.SupportCategory)
                            .Set(x => x.SupportCategoryId, request.SupportCategoryId)
                            .Set(x => x.SupportGroupId, request.SupportGroup)
                            .Set(x => x.SupportCategoryId, request.SupportCategoryId)
                            .Set(x => x.SupportTypeId, request.SupportTypeId)
                            .Set(x => x.IsActive, request.IsActive)
                            .Set(x => x.IsDeleted, request.IsDeleted)
                            .Set(x => x.LastModifiedBy, request.ModifiedBy)
                            .Set(x => x.LastModifiedOn, DateTime.Now)
                            .Set(x => x.CompanyCode, request.CompanyCode)
                            .Set(x => x.LocationCode, request.LocationCode)
                            .Set(x => x.BranchCode, request.BranchCode)
                            .Set(x => x.NodeCode, request.NodeCode)
                            .Set(x => x.FinancialYearId, request.FinancialYearId);
                        await applicationDbContext.CrmMstKnowledgeBaseCategory.UpdateOneAsync(session, filterKnowledgeBase,
                            updateKnowledgeBase,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.KnowledgeBaseCategoryId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.KnowledgeBaseCategoryId.ToString(), "Record Not Found");
                    }
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
