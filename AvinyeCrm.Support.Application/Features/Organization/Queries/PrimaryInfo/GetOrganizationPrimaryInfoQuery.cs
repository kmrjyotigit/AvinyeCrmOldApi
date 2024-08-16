using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.Organization;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Queries.PrimaryInfo
{
    public class GetOrganizationPrimaryInfoQuery : IRequest<CrmOrganizationPrimaryInfoDto>
    {
        public required string OrganizationId { get; init; }
        internal class GetOrganizationPrimaryInfoQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<GetOrganizationPrimaryInfoQuery, CrmOrganizationPrimaryInfoDto>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<CrmOrganizationPrimaryInfoDto> Handle(GetOrganizationPrimaryInfoQuery request, CancellationToken cancellationToken)
            {
                var crmOrganizationPrimaryInfo = applicationDbContext.CrmMstOrganization.AsQueryable()
                    .Where(x => x.OrganizationId == request.OrganizationId).Select(x => new CrmOrganizationPrimaryInfoDto
                    {
                        OrganizationName = x.OrganizationName,
                        OwnerName = x.OwnerName,
                        PrimaryMobileNo = x.PrimaryMobileNo,
                        PrimaryPhoneNo = x.PrimaryPhoneNo,
                        PrimaryEmailId = x.PrimaryEmailId,
                        PrimarySkypeId = x.PrimarySkypeId,
                        PrimaryWhatsappNo = x.PrimaryWhatsappNo,
                        PrimaryWebsite = x.PrimaryWebsite
                    }).FirstOrDefault();
            return crmOrganizationPrimaryInfo;


            }
        }
    }
}
