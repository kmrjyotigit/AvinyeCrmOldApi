using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.communication.Commands.Update
{
    public  class UpdateCommunicationCommand : IRequest<ApiResponse<string>>
    {
        public required string CommunicationType { get; set; }
        public string? CommunicationDetail { get; set; }
        public bool? IsCallAllow { get; set; }
        public bool? IsMessageAllow { get; set; }
        public bool? IsWhatsappAllow { get; set; }
        public string? TimeSlot { get; set; }
        public string?ContactPriorityStatus { get; set; }
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public required string ModifiedBy { get; set; }
        public string? SessionId { get; set; }
        public string? CompanyCode { get; set; }
        public string? LocationCode { get; set; }
        public string? BranchCode { get; set; }
        public string? NodeCode { get; set; }
        public string? FinancialYearId { get; set; }
        public required string ContactBookDetailId { get; set; }
        internal class UpdateCommunicationCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateCommunicationCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateCommunicationCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBusinessTrade = Builders<CrmMstContactBookDetailEntity>.Filter
                        .Eq(x => x.ContactBookDetailId, request.ContactBookDetailId);
                    if (filterBusinessTrade != null)
                    {
                        var updateBusinessTrade = Builders<CrmMstContactBookDetailEntity>.Update
                            // .Set(x => x.ContactBookId, request.ContactBookId)
                            .Set(x => x.CommunicationType, request.CommunicationType)
                             .Set(x => x.CommunicationDetail, request.CommunicationDetail)
                            // .Set(x => x.ContactPersonId, request.ContactPersonId)
                            // .Set(x => x.OrganizationId, request.OrganizationId)
                            // .Set(x => x.LedgerId, request.LedgerId)
                            // .Set(x => x.ContactRowId, request.ContactRowId)
                            // .Set(x => x.CompanyRowId, request.CompanyRowId)
                            .Set(x => x.IsCallAllow, request.IsCallAllow)
                            .Set(x => x.IsMessageAllow, request.IsMessageAllow)
                            .Set(x => x.IsWhatsappAllow, request.IsWhatsappAllow)
                            .Set(x => x.TimeSlot, request.TimeSlot)
                            .Set(x => x.ContactPriorityStatus, request.ContactPriorityStatus)
                            .Set(x => x.IsActive, request.IsActive)
                            .Set(x => x.IsDeleted, request.IsDeleted)
                            .Set(x => x.LastModifiedBy, request.ModifiedBy)
                            .Set(x => x.LastModifiedOn, DateTime.Now)
                            .Set(x => x.CompanyCode, request.CompanyCode)
                            .Set(x => x.LocationCode, request.LocationCode)
                            .Set(x => x.BranchCode, request.BranchCode)
                            .Set(x => x.NodeCode, request.NodeCode)
                            .Set(x => x.FinancialYearId, request.FinancialYearId);
                        await applicationDbContext.CrmMstContactBookDetail.UpdateOneAsync(session, filterBusinessTrade,
                            updateBusinessTrade,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.CommunicationDetail.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.CommunicationDetail.ToString(), "Record Not Found");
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
