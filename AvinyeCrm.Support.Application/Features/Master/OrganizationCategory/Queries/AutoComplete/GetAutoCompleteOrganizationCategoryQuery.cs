using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Queries.AutoComplete
{
    public class AutoCompleteOrganizationCategoryQuery : IRequest<List<CrmMstOrganizationCategoryAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteContactTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteOrganizationCategoryQuery, List<CrmMstOrganizationCategoryAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstOrganizationCategoryAutoCompDto>> Handle(AutoCompleteOrganizationCategoryQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstOrganizationCategoryEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.OrganizationCategory, new BsonRegularExpression(request.SearchParam, "i"));
                }
                var contactType = await applicationDbContext.CrmMstOrganizationCategory
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstOrganizationCategoryAutoCompDto
                {
                    OrganizationCategoryId = x.OrganizationCategoryId,
                    OrganizationCategory = x.OrganizationCategory
                }).ToList();
            }
        }
    }
}
