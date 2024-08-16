using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.ContactType.Queries.AutoComplete
{
    public class AutoCompleteContactTypeQuery : IRequest<List<CrmMstContactTypeAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteContactTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteContactTypeQuery, List<CrmMstContactTypeAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstContactTypeAutoCompDto>> Handle(AutoCompleteContactTypeQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstContactTypeEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.ContactType, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstContactType
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstContactTypeAutoCompDto
                {
                    ContactTypeId = x.ContactTypeId,
                    ContactType = x.ContactType
                }).ToList();
            }
        }
    }
}

