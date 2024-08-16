using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Queries.AutoComplete
{
    public class AutoCompleteDesignationQuery : IRequest<List<CrmMstDesignationAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteDesignationQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteDesignationQuery, List<CrmMstDesignationAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstDesignationAutoCompDto>> Handle(AutoCompleteDesignationQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstDesignationEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.Designation, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstDesignation
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstDesignationAutoCompDto
                {
                    DesignationId = x.DesignationId,
                    Designation = x.Designation
                }).ToList();
            }
        }
    }
}
