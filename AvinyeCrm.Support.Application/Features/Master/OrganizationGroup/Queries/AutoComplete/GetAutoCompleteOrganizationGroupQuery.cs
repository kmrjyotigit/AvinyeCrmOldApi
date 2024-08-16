using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Queries.AutoComplete
{
    public class AutoCompleteOrganizationGroupQuery : IRequest<List<CrmMstOrganizationGroupAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteOrganizationGroupQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteOrganizationGroupQuery, List<CrmMstOrganizationGroupAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstOrganizationGroupAutoCompDto>> Handle(AutoCompleteOrganizationGroupQuery request, CancellationToken cancellationToken)
            {
                var organizationGroup = applicationDbContext.CrmMstOrganizationGroup.AsQueryable().AsNoTracking().Select(x => new { x.OrganizationGroupId,x.OrganizationGroup,x.IsDeleted}).Where(x => x.IsDeleted == 0);
                if (request.SearchParam != null)
                {
                    organizationGroup = organizationGroup.AsQueryable()
                        .Where(x => x.OrganizationGroup.Contains(request.SearchParam)).Take(10);
                }
                var result = organizationGroup.AsQueryable().Select(x => new CrmMstOrganizationGroupAutoCompDto
                {
                    OrganizationGroupId = x.OrganizationGroupId,
                    OrganizationGroup = x.OrganizationGroup
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
