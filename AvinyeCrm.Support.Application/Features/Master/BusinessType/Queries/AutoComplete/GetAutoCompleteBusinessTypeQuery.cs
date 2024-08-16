using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Queries.AutoComplete
{
    public class AutoCompleteBusinessTypeQuery : IRequest<List<CrmMstBusinessTypeAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteContactTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteBusinessTypeQuery, List<CrmMstBusinessTypeAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstBusinessTypeAutoCompDto>> Handle(AutoCompleteBusinessTypeQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstBusinessTypeEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.BusinessType, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstBusinessType
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstBusinessTypeAutoCompDto
                {
                    BusinessTypeId = x.BusinessTypeId,
                    BusinessType = x.BusinessType
                }).ToList();
            }
        }
    }
}
