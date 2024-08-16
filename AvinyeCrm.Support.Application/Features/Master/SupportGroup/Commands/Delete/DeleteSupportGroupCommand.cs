using AutoMapper;
using AvinyeCrm.Crm.Domain.Entites;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Delete
{
    public class DeleteSupportGroupCommand : IRequest<ApiResponse<string>>
    {
        public string? deletedBy { get; set; }
        public string? sessionId { get; set; }
        public required string supportGroupId { get; set; }
        internal class DeleteSupportGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteSupportGroupCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteSupportGroupCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBuilder = Builders<CrmMstSupportGroupEntity>.Filter;
                    var filter1 = filterBuilder.Eq(x => x.supportGroupId, request.supportGroupId);
                    var filter2 = filterBuilder.Ne(x => x.masterSupportGroupId,"0");
                    var combinedFilter = filterBuilder.And(filter1, filter2);
                    var checkSupportGroup =
                        applicationDbContext.CrmMstSupportGroup.Find(combinedFilter).ToListAsync(cancellationToken: cancellationToken).Result;
                    if (checkSupportGroup.Count != 0)
                    {
                        var filterSupportCategoryTypes = Builders<CrmMstSupportGroupEntity>.Filter
                            .Eq(x => x.supportGroupId, request.supportGroupId);
                        var result =
                            await applicationDbContext.CrmMstSupportGroup.DeleteOneAsync(filterSupportCategoryTypes,
                                cancellationToken);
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
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
