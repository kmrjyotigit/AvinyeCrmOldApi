using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Update
{
    public  class UpdateOrganizationGroupCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public required string OrganizationGroup { get; set; }
        public string? MasterOrganizationGroupId { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public required string ModifiedBy { get; set; }
        public string? SessionId { get; set; }
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public required string OrganizationGroupId { get; set; }
        internal class UpdateOrganizationGroupCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateOrganizationGroupCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateOrganizationGroupCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterOrganizationType = Builders<CrmMstOrganizationGroupEntity>.Filter
                        .Eq(x => x.OrganizationGroupId, request.OrganizationGroupId);
                    if (filterOrganizationType != null)
                    {
                        var updateOrganizationType = Builders<CrmMstOrganizationGroupEntity>.Update
                            .Set(x => x.OrganizationGroup, request.OrganizationGroup)
                            .Set(x => x.MasterOrganizationGroupId, request.MasterOrganizationGroupId)
                            .Set(x => x.IsActive, request.IsActive)
                            .Set(x => x.IsDeleted, request.IsDeleted)
                            .Set(x => x.LastModifiedBy, request.ModifiedBy)
                            .Set(x => x.LastModifiedOn, DateTime.Now)
                            .Set(x => x.CompanyCode, request.CompanyCode)
                            .Set(x => x.LocationCode, request.LocationCode)
                            .Set(x => x.BranchCode, request.BranchCode)
                            .Set(x => x.NodeCode, request.NodeCode)
                            .Set(x => x.FinancialYearId, request.FinancialYearId);
                        await applicationDbContext.CrmMstOrganizationGroup.UpdateOneAsync(session, filterOrganizationType,
                            updateOrganizationType,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.OrganizationGroupId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.OrganizationGroupId.ToString(), "Record Not Found");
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
