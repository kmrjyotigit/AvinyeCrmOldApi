using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Queries.AutoComplete
{
    public class AutoCompleteIndustryTradeQuery : IRequest<List<CrmMstIndustryAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteIndustryTradeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteIndustryTradeQuery, List<CrmMstIndustryAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstIndustryAutoCompDto>> Handle(AutoCompleteIndustryTradeQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstIndustryEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.Industry, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstIndustry
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstIndustryAutoCompDto
                {
                     IndustryId = x.IndustryId,
                    Industry = x.Industry
                }).ToList();
            }
        }
    }
}
