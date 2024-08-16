using AutoMapper;
using AvinyeCrm.Crm.Domain.Entites;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Commands.Delete
{
    public class DeleteSupportTypeCommand : IRequest<ApiResponse<string>>
    {
        public string? deletedBy { get; set; }
        public string? sessionId { get; set; }
        public required string supportTypeGlobalId { get; set; }
        internal class DeleteSupportTypeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteSupportTypeCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteSupportTypeCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBuilder = Builders<CrmMstSupportTypeEntity>.Filter;
                    var filter1 = filterBuilder.Eq(x => x.supportTypeId, request.supportTypeGlobalId);
                    var filter2 = filterBuilder.Ne(x => x.masterSupportTypeId,"0");
                    var combinedFilter = filterBuilder.And(filter1, filter2);
                    var checkSupportType =
                        applicationDbContext.CrmMstSupportType.Find(combinedFilter).ToListAsync(cancellationToken: cancellationToken).Result;
                    if (checkSupportType.Count != 0)
                    {
                        var filterSupportCategoryTypes = Builders<CrmMstSupportTypeEntity>.Filter
                            .Eq(x => x.supportTypeId, request.supportTypeGlobalId);
                        var result =
                            await applicationDbContext.CrmMstSupportType.DeleteOneAsync(filterSupportCategoryTypes,
                                cancellationToken);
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
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
