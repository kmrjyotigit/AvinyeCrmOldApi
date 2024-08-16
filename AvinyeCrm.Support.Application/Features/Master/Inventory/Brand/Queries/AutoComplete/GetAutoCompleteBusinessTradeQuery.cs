using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Queries.AutoComplete
{
    public class AutoCompleteBusinessTradeQuery : IRequest<List<CrmMstBusinessTradeAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteBusinessTradeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteBusinessTradeQuery, List<CrmMstBusinessTradeAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstBusinessTradeAutoCompDto>> Handle(AutoCompleteBusinessTradeQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstBusinessTradeEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.BusinessTrade, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstBusinessTrade
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstBusinessTradeAutoCompDto
                {
                     BusinessTradeId = x.BusinessTradeId,
                    BusinessTrade = x.BusinessTrade
                }).ToList();
            }
        }
    }
}
