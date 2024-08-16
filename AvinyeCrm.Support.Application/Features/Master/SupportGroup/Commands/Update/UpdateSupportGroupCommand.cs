using AvinyeCrm.Crm.Domain.Entites;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Update
{
    public  class UpdateSupportGroupCommand : IRequest<ApiResponse<string>>
    {
        public string? offlineId { get; set; }
        public required string supportGroup { get; set; }
        public string? masterSupportGroupId { get; set; } = null;
        public byte iSActive { get; set; } = 1;
        public byte iSDeleted { get; set; } = 0;
        public string? modifiedBy { get; set; }
        public DateTime? modifiedOn { get; set; } = DateTime.Now;
        public string? companyCode { get; set; } = "COM-101";
        public string? locationCode { get; set; }="LOC-101";
        public string? branchCode { get; set; }="BRA-101";
        public string? nodeCode { get; set; }="NOC-101";
        public string? financialYearId { get; set; }="FY-101";
        public string?sessionId { get; set; }
        public string? supportGroupId = Guid.NewGuid().ToString();
        internal class UpdateSupportGroupCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateSupportGroupCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateSupportGroupCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterOrganizationType = Builders<CrmMstSupportGroupEntity>.Filter
                        .Eq(x => x.supportGroupId, request.supportGroupId);
                    if (filterOrganizationType != null)
                    {
                        var updateOrganizationType = Builders<CrmMstSupportGroupEntity>.Update
                            .Set(x => x.supportGroup, request.supportGroup)
                            .Set(x => x.masterSupportGroupId, request.masterSupportGroupId)

                            .Set(x => x.iSActive, request.iSActive)
                            .Set(x => x.iSDeleted, request.iSDeleted)
                            .Set(x => x.lastModifiedBy, request.modifiedBy)
                            .Set(x => x.lastModifiedOn, DateTime.Now)
                            .Set(x => x.companyCode, request.companyCode)
                            .Set(x => x.locationCode, request.locationCode)
                            .Set(x => x.branchCode, request.branchCode)
                            .Set(x => x.nodeCode, request.nodeCode)
                            .Set(x => x.financialYearId, request.financialYearId);
                        await applicationDbContext.CrmMstSupportGroup.UpdateOneAsync(session, filterOrganizationType,
                            updateOrganizationType,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.supportGroupId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.supportGroupId.ToString(), "Record Not Found");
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
