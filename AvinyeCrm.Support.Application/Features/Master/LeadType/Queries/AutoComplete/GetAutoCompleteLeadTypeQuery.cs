using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.LeadType.Queries.AutoComplete
{
    public class AutoCompleteLeadTypeQuery : IRequest<List<CrmMstLeadTypeAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteLeadTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteLeadTypeQuery, List<CrmMstLeadTypeAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstLeadTypeAutoCompDto>> Handle(AutoCompleteLeadTypeQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstLeadTypeEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.LeadType, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var leadType = await applicationDbContext.CrmMstLeadType
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return leadType.Select(x => new CrmMstLeadTypeAutoCompDto
                {
                    LeadTypeId = x.LeadTypeId,
                    LeadType = x.LeadType
                }).ToList();
            }
        }
    }
}
