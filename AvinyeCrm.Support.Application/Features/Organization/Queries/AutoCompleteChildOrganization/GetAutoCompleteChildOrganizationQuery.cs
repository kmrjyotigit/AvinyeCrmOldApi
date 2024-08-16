using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Queries.AutoCompleteChildOrganization
{
    public class AutoCompleteChildOrganizationQuery : IRequest<List<CrmMstOrganizationAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        public string? MasterOrganizationId { get; set; }
        internal class AutoCompleteChildOrganizationQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteChildOrganizationQuery, List<CrmMstOrganizationAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstOrganizationAutoCompDto>> Handle(AutoCompleteChildOrganizationQuery request, CancellationToken cancellationToken)
            {
                var organization = applicationDbContext.CrmMstOrganization.AsQueryable().AsNoTracking().Select(x => new { x.OrganizationId,x.OrganizationName,x.PrimaryMobileNo,x.IsDeleted,x.MasterOrganizationId}).Where(x => x.IsDeleted == 0 && x.MasterOrganizationId==request.MasterOrganizationId);
                if (request.SearchParam != null)
                {
                    organization = organization.AsQueryable().Where(x => x.OrganizationName!.Contains(request.SearchParam) || x.PrimaryMobileNo!.Contains(request.SearchParam)).Take(10);
                }
                var result = organization.AsQueryable().Select(x => new CrmMstOrganizationAutoCompDto()
                {
                    OrganizationId = x.OrganizationId,
                    OrganizationName = x.OrganizationName
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
