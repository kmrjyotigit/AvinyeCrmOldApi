using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.LeadSource.Queries.AutoComplete
{
    public class AutoCompleteLeadSourceQuery : IRequest<List<CrmMstLeadSourceAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteLeadSourceQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteLeadSourceQuery, List<CrmMstLeadSourceAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstLeadSourceAutoCompDto>> Handle(AutoCompleteLeadSourceQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstLeadSourceEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.LeadSource, new BsonRegularExpression(request.SearchParam, "i"));
                }
                var leadType = await applicationDbContext.CrmMstLeadSource
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return leadType.Select(x => new CrmMstLeadSourceAutoCompDto()
                {
                    LeadSourceId = x.LeadSourceId,
                    LeadSource = x.LeadSource
                }).ToList();
            }
        }
    }
}
