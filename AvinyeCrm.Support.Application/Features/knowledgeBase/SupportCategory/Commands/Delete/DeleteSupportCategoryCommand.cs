using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Delete
{
    public class DeleteSupportCategoryCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
        public string? SessionId { get; set; }
        public required string SupportCategoryId { get; set; }
        internal class DeleteSupportCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteSupportCategoryCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteSupportCategoryCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBuilder = Builders<CrmMstSupportCategoryEntity>.Filter;
                    var filter1 = filterBuilder.Eq(x => x.SupportCategoryId, request.SupportCategoryId);
                    var filter2 = filterBuilder.Ne(x => x.MasterSupportCategoryId,"0");
                    var combinedFilter = filterBuilder.And(filter1, filter2);
                    var checkSupportCategory =
                        applicationDbContext.CrmMstSupportCategory.Find(combinedFilter).ToListAsync(cancellationToken: cancellationToken).Result;
                    if (checkSupportCategory.Count != 0)
                    {
                        var filterSupportCategoryTypes = Builders<CrmMstSupportCategoryEntity>.Filter
                            .Eq(x => x.SupportCategoryId, request.SupportCategoryId);
                        var result =
                            await applicationDbContext.CrmMstSupportCategory.DeleteOneAsync(filterSupportCategoryTypes,
                                cancellationToken);
                        return new ApiResponse<string>(request.SupportCategoryId.ToString(),
                            "Record Update successfully");
                    }
                    else
                    {
                        return new ApiResponse<string>(request.SupportCategoryId.ToString(), "Record Not Found");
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
