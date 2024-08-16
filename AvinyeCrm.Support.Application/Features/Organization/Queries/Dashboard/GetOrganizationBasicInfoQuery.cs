using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Organization.Queries.Dashboard
{
    public class OrganizationBasicInfoQuery : IRequest<CrmMstOrganizationBasicInfoDto>
    {
        public required string? OrganizationId { get; init; }
        internal class AllOrganizationBasicInfoQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<OrganizationBasicInfoQuery, CrmMstOrganizationBasicInfoDto>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<CrmMstOrganizationBasicInfoDto> Handle(OrganizationBasicInfoQuery request, CancellationToken cancellationToken)
            {

                var organizationBasicInfo =  applicationDbContext.CrmMstOrganization.AsQueryable().Select(x=>new CrmMstOrganizationBasicInfoDto
                {
                    OrganizationId = x.OrganizationId,
                    OwnerName =!string.IsNullOrEmpty(x.OwnerName) ? x.OwnerName : "No Owner Name Found",
                    OrganizationName = x.OrganizationName,
                    // businessType = x.businessType!=""? x.businessType:"Update",
                    BusinessType =!string.IsNullOrEmpty(x.BusinessTypeId) ? x.BusinessTypeId : "No Business Type found",
                    BusinessTrade = !string.IsNullOrEmpty(x.BusinessTradeId) ? x.BusinessTradeId : "No Business Trade found",
                    OrganizationType = x.OrganizationTypeId ??"No Organization Type found",
                    PrimaryMobileNo = x.PrimaryMobileNo??"No primary mobile found",
                    PrimaryEmailId = x.PrimaryEmailId??"No primary email found",
                    Location =!string.IsNullOrEmpty(x.Location) ? x.Location : "No location found",
                    PinCode = !string.IsNullOrEmpty(x.PinCode) ? x.PinCode : "No pincode found",

                }).FirstOrDefault(x => x.OrganizationId==request.OrganizationId);
                return organizationBasicInfo;
                // var votes =await applicationDbContext.CrmMstOrganization.AsQueryable().Select(  x => new CrmMstOrganizationDto
                // {
                //
                //     organizationGlobalId = x.organizationGlobalId,
                //     organizationName = x.organizationName,
                //     businessTrade = x.businessTradeSource != null ? x.businessTradeSource.businessTrade : "NA",
                //     businessType = x.businessTypeSource != null ? x.businessTypeSource.businessType : "NA",
                //     location = x.location,
                //     pinCode = x.pinCode,
                //     organizationPrimaryContactPerson = x.organizationPrimaryContactPerson!=null? x.organizationPrimaryContactPerson:"NA",
                //     organizationPrimaryEmailId = x.organizationPrimaryEmailId,
                //     organizationPrimaryMobileNo = x.organizationPrimaryMobileNo,
                //     iSActive = x.iSActive == 1 ? "Active" : "Deactive",
                //
                // }).Where(x => x.organizationGlobalId == request.organizationGlobalId).FirstOrDefaultAsync(cancellationToken: cancellationToken);
                // return Task.FromResult<CrmMstOrganizationBasicInfoDto>(organizationBasicInfo);
            }
        }
    }
}
