using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Update
{
    public  class UpdateSupportCategoryCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public required string SupportCategory { get; set; }
        public string? MasterSupportCategoryId { get; set; } = null;
        public int? PriorityIndex { get; set; } = null;
        public string? SupportTat { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; } = DateTime.Now;
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public string?SessionId { get; set; }
        public int? RecordNumber { get; set; }
        public string? SupportCategoryCode { get; set; }
        public readonly string? supportCategoryId = Guid.NewGuid().ToString();
        internal class UpdateSupportCategoryCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateSupportCategoryCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateSupportCategoryCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterOrganizationType = Builders<CrmMstSupportCategoryEntity>.Filter
                        .Eq(x => x.SupportCategoryId, request.supportCategoryId);
                    if (filterOrganizationType != null)
                    {
                        var updateOrganizationType = Builders<CrmMstSupportCategoryEntity>.Update
                            .Set(x => x.SupportCategory, request.SupportCategory)
                            .Set(x => x.MasterSupportCategoryId, request.MasterSupportCategoryId)
                            .Set(x => x.PriorityIndex, request.PriorityIndex)
                            .Set(x => x.SupportTat, request.SupportTat)
                            .Set(x => x.IsActive, request.IsActive)
                            .Set(x => x.IsDeleted, request.IsDeleted)
                            .Set(x => x.LastModifiedBy, request.ModifiedBy)
                            .Set(x => x.LastModifiedOn, DateTime.Now)
                            .Set(x => x.CompanyCode, request.CompanyCode)
                            .Set(x => x.LocationCode, request.LocationCode)
                            .Set(x => x.BranchCode, request.BranchCode)
                            .Set(x => x.NodeCode, request.NodeCode)
                            .Set(x => x.FinancialYearId, request.FinancialYearId);
                        await applicationDbContext.CrmMstSupportCategory.UpdateOneAsync(session, filterOrganizationType,
                            updateOrganizationType,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.supportCategoryId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.supportCategoryId.ToString(), "Record Not Found");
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
