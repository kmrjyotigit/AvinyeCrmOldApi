using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using MongoDB.Driver;
using AvinyeCrm.Support.Domain.Entity.Master;
using MongoDB.Bson;

namespace AvinyeCrm.Support.Application.Features.Master.Profession.Queries.AutoComplete
{
    public class AutoCompleteProfessionQuery : IRequest<List<CrmMstProfessionAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteProfessionQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteProfessionQuery, List<CrmMstProfessionAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstProfessionAutoCompDto>> Handle(AutoCompleteProfessionQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstProfessionEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.Profession, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var professions = await applicationDbContext.CrmMstProfession
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return professions.Select(x => new CrmMstProfessionAutoCompDto
                {
                    ProfessionId = x.ProfessionId,
                    Profession = x.Profession
                }).ToList();
            }
        }
    }
}
