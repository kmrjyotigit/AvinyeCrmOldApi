using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Delete
{
    public class DeleteSupportActivityCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
        public string? SessionId { get; set; }
        public required string SupportActivityId { get; set; }
        internal class DeleteProfessionCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteSupportActivityCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteSupportActivityCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBuilder = Builders<CrmMstSupportActivityEntity>.Filter;
                    var filter1 = filterBuilder.Eq(x => x.SupportActivityId, request.SupportActivityId);
                    var filter2 = filterBuilder.Ne(x => x.MasterSupportActivityId,"0");
                    var combinedFilter = filterBuilder.And(filter1, filter2);
                    var checkSupportActivity =
                        applicationDbContext.CrmMstSupportActivity.Find(combinedFilter).ToListAsync(cancellationToken: cancellationToken).Result;
                    if (checkSupportActivity.Count != 0)
                    {
                        var filterSupportActivityTypes = Builders<CrmMstSupportActivityEntity>.Filter
                            .Eq(x => x.SupportActivityId, request.SupportActivityId);
                        var result =
                            await applicationDbContext.CrmMstSupportActivity.DeleteOneAsync(filterSupportActivityTypes,
                                cancellationToken);
                        return new ApiResponse<string>(request.SupportActivityId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.SupportActivityId.ToString(), "Record Not Found");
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
