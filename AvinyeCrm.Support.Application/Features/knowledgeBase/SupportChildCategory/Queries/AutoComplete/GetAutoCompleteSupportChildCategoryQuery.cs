using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Queries.AutoComplete
{
    public class AutoCompleteSupportChildCategoryQuery : IRequest<List<CrmMstSupportChildCategoryAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteSupportChildCategoryQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteSupportChildCategoryQuery, List<CrmMstSupportChildCategoryAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstSupportChildCategoryAutoCompDto>> Handle(AutoCompleteSupportChildCategoryQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstSupportChildCategoryEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.SupportChildCategory, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstSupportChildCategory
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstSupportChildCategoryAutoCompDto
                {
                    SupportChildCategoryId = x.SupportChildCategoryId,
                    SupportChildCategory = x.SupportChildCategory
                }).ToList();
            }
        }
    }
}
