using AvinyeCrm.Crm.Domain.Entites;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Commands.Update
{
    public  class UpdateSupportTypeCommand : IRequest<ApiResponse<string>>
    {
        public string? offlineId { get; set; }
        public required string supportType { get; set; }
        public string? masterSupportTypeId { get; set; } = null;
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
        public string? supportTypeGlobalId = Guid.NewGuid().ToString();
        internal class UpdateSupportGroupCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateSupportTypeCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateSupportTypeCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterSupportType = Builders<CrmMstSupportTypeEntity>.Filter
                        .Eq(x => x.supportTypeId, request.supportTypeGlobalId);
                    if (filterSupportType != null)
                    {
                        var updateOrganizationType = Builders<CrmMstSupportTypeEntity>.Update
                            .Set(x => x.supportType, request.supportType)
                            .Set(x => x.masterSupportTypeId, request.masterSupportTypeId)

                            .Set(x => x.iSActive, request.iSActive)
                            .Set(x => x.iSDeleted, request.iSDeleted)
                            .Set(x => x.lastModifiedBy, request.modifiedBy)
                            .Set(x => x.lastModifiedOn, DateTime.Now)
                            .Set(x => x.companyCode, request.companyCode)
                            .Set(x => x.locationCode, request.locationCode)
                            .Set(x => x.branchCode, request.branchCode)
                            .Set(x => x.nodeCode, request.nodeCode)
                            .Set(x => x.financialYearId, request.financialYearId);
                        await applicationDbContext.CrmMstSupportType.UpdateOneAsync(session, filterSupportType,
                            updateOrganizationType,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.supportTypeGlobalId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.supportTypeGlobalId.ToString(), "Record Not Found");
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
