using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.communication.Commands.Delete
{
    public class DeleteCommunicationCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
        public string? SessionId { get; set; }
        public required string ContactBookDetailId { get; set; }
        internal class DeleteBusinessTradeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteCommunicationCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteCommunicationCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBusinessTrades =
                        applicationDbContext.CrmMstContactBookDetail.Find(x=>x.ContactBookDetailId==request.ContactBookDetailId).ToListAsync(cancellationToken: cancellationToken).Result;
                    if (filterBusinessTrades.Count != 0)
                    {
                        var filterBusinessTrade = Builders<CrmMstContactBookDetailEntity>.Filter
                            .Eq(x => x.ContactBookDetailId, request.ContactBookDetailId);
                        var result =
                            await applicationDbContext.CrmMstContactBookDetail.DeleteOneAsync(filterBusinessTrade,
                                cancellationToken);
                        return new ApiResponse<string>(request.ContactBookDetailId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.ContactBookDetailId.ToString(), "Record Not Found");
                    }
                }
                catch (Exception ex)
                {
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
