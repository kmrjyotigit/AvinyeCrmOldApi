using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Update
{
    public  class UpdateSupportActivityCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public required string SupportActivity { get; set; }
        public string? MasterSupportActivityId { get; set; } = null;
        public string? SupportType { get; set; } = null;
        public string? SupportPriority { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public required string ModifiedBy { get; set; }
        public string? SessionId { get; set; }
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? financialYearId { get; set; }="FY-101";
        public string? supportTypeCode { get; set; }
        public required string supportActivityId { get; set; }
        internal class UpdateSupportActivityCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateSupportActivityCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateSupportActivityCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterOrganizationType = Builders<CrmMstSupportActivityEntity>.Filter
                        .Eq(x => x.SupportActivityId, request.supportActivityId);
                    if (filterOrganizationType != null)
                    {
                        var updateOrganizationType = Builders<CrmMstSupportActivityEntity>.Update
                            .Set(x => x.SupportActivity, request.SupportActivity)
                            .Set(x => x.MasterSupportActivityId, request.MasterSupportActivityId)
                            .Set(x => x.SupportActivityType, request.SupportType)
                            .Set(x => x.SupportPriority, request.SupportPriority)
                            .Set(x => x.IsActive, request.IsActive)
                            .Set(x => x.IsDeleted, request.IsDeleted)
                            .Set(x => x.LastModifiedBy, request.ModifiedBy)
                            .Set(x => x.LastModifiedOn, DateTime.Now)
                            .Set(x => x.CompanyCode, request.CompanyCode)
                            .Set(x => x.LocationCode, request.LocationCode)
                            .Set(x => x.BranchCode, request.BranchCode)
                            .Set(x => x.NodeCode, request.NodeCode)
                            .Set(x => x.FinancialYearId, request.financialYearId);
                        await applicationDbContext.CrmMstSupportActivity.UpdateOneAsync(session, filterOrganizationType,
                            updateOrganizationType,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.supportActivityId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.supportActivityId.ToString(), "Record Not Found");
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
