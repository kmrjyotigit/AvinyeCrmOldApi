using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Delete
{
    public class DeleteOrganizationGroupCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
        public string? SessionId { get; set; }
        public required string OrganizationGroupId { get; set; }
        internal class DeleteOrganizationGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteOrganizationGroupCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteOrganizationGroupCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBuilder = Builders<CrmMstOrganizationGroupEntity>.Filter;
                    var filter1 = filterBuilder.Eq(x => x.OrganizationGroupId, request.OrganizationGroupId);
                    var filter2 = filterBuilder.Ne(x => x.MasterOrganizationGroupId,"");
                    var combinedFilter = filterBuilder.And(filter1, filter2);
                    var checkOrganizationType =
                        applicationDbContext.CrmMstOrganizationGroup.Find(combinedFilter).ToListAsync(cancellationToken: cancellationToken).Result;
                    if (checkOrganizationType.Count != 0)
                    {
                        var filterOrganizationCategory = Builders<CrmMstOrganizationGroupEntity>.Filter
                            .Eq(x => x.OrganizationGroupId, request.OrganizationGroupId);
                        var result =
                            await applicationDbContext.CrmMstOrganizationGroup.DeleteOneAsync(filterOrganizationCategory,
                                cancellationToken);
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
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
