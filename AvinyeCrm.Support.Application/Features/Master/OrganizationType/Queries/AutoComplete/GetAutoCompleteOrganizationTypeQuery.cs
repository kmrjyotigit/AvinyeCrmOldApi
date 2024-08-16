using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationType.Queries.AutoComplete
{
    public class AutoCompleteOrganizationTypeQuery : IRequest<List<CrmMstOrganizationTypeAutoCompDto>>
    {
        public string? searchParam { get; init; } = "";
        internal class AutoCompleteOrganizationTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteOrganizationTypeQuery, List<CrmMstOrganizationTypeAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstOrganizationTypeAutoCompDto>> Handle(AutoCompleteOrganizationTypeQuery request, CancellationToken cancellationToken)
            {
                var organizationType = applicationDbContext.CrmMstOrganizationType.AsQueryable().AsNoTracking().Select(x => new { x.organizationTypeId,x.OrganizationType,x.IsDeleted}).Where(x => x.IsDeleted == 0);
                if (request.searchParam != null)
                {
                    organizationType = organizationType.AsQueryable()
                        .Where(x => x.OrganizationType.Contains(request.searchParam)).Take(10);
                }
                var result = organizationType.AsQueryable().Select(x => new CrmMstOrganizationTypeAutoCompDto
                {
                    OrganizationTypeId = x.organizationTypeId,
                    OrganizationType = x.OrganizationType
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
