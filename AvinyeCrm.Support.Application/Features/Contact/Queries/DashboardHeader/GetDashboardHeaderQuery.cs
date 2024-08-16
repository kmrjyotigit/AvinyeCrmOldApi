using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Profession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.DashboardHeader
{
    public class DashboardHeaderQuery : IRequest<CrmMstContactDashboardHeaderDto>
    {
        public required string ContactId { get; init; }
        internal class DashboardHeaderQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DashboardHeaderQuery, CrmMstContactDashboardHeaderDto>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<CrmMstContactDashboardHeaderDto> Handle(DashboardHeaderQuery request, CancellationToken cancellationToken)
            {
                CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                CrmMstDesignationUtility crmMstDesignationUtility = new CrmMstDesignationUtility();
                CrmMstDepartmentUtility crmMstDepartmentUtility = new CrmMstDepartmentUtility();
                CrmMstProfessionUtility crmMstProfessionUtility = new CrmMstProfessionUtility();
                CrmMstContactTypeUtility crmMstContactTypeUtility = new CrmMstContactTypeUtility();
                 var crmMstContactCollection = applicationDbContext.CrmMstContact.AsQueryable().Select(x=>new
                 {
                     x.ContactId, x.FirstName, x.PrimaryMobileNo,x.PrimaryEmailId,x.PrimaryWhatsappNo,x.PrimaryPhoneNo,x.PrimaryPhoneNoExt,x.ProfessionId,
                     x.DesignationId,x.DepartmentId, x.OrganizationId,
                     x.Location, x.PinCode, x.IsActive,x.ContactTypeId,
                 }).FirstOrDefault(x => x.ContactId==request.ContactId);

                 CrmMstContactDashboardHeaderDto crmMstContactDashboardHeaderDto =
                     new CrmMstContactDashboardHeaderDto();
                 crmMstContactDashboardHeaderDto.FirstName = crmMstContactCollection?.FirstName;
                 crmMstContactDashboardHeaderDto.PrimaryMobileNo =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PrimaryMobileNo)
                         ? crmMstContactCollection?.PrimaryMobileNo
                         : "Update";
                 crmMstContactDashboardHeaderDto.PrimaryWhatsappNo =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PrimaryWhatsappNo)
                         ? crmMstContactCollection?.PrimaryWhatsappNo
                         : "Update";
                 crmMstContactDashboardHeaderDto.PrimaryEmailId =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PrimaryEmailId)
                         ? crmMstContactCollection?.PrimaryEmailId
                         : "Update";
                 crmMstContactDashboardHeaderDto.PrimaryPhoneNo =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PrimaryPhoneNo)
                         ? crmMstContactCollection?.PrimaryPhoneNo
                         : "Update";
                 crmMstContactDashboardHeaderDto.PrimaryPhoneNoExt =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PrimaryPhoneNoExt)
                         ? crmMstContactCollection?.PrimaryPhoneNoExt
                         : "Update";
                 crmMstContactDashboardHeaderDto.PrimaryPhoneNoExt =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PrimaryPhoneNoExt)
                         ? crmMstContactCollection?.PrimaryPhoneNoExt
                         : "Update";
                 crmMstContactDashboardHeaderDto.Location =
                     !string.IsNullOrEmpty(crmMstContactCollection?.Location)
                         ? crmMstContactCollection?.Location
                         : "Update";
                 crmMstContactDashboardHeaderDto.PinCode =
                     !string.IsNullOrEmpty(crmMstContactCollection?.PinCode)
                         ? crmMstContactCollection?.PinCode
                         : "Update";
                 crmMstContactDashboardHeaderDto.OrganizationName = !string.IsNullOrEmpty(crmMstContactCollection?.OrganizationId) ? crmMstOrganizationUtility.GetOrganizationName(crmMstContactCollection.OrganizationId, applicationDbContext) : "No organization name found";
                 crmMstContactDashboardHeaderDto.Profession = !string.IsNullOrEmpty(crmMstContactCollection?.ProfessionId) ? crmMstProfessionUtility.GetProfessionName(crmMstContactCollection.ProfessionId, applicationDbContext) : "No profession found";
                 crmMstContactDashboardHeaderDto.Designation = !string.IsNullOrEmpty(crmMstContactCollection?.DesignationId) ? crmMstDesignationUtility.GetDesignationName(crmMstContactCollection.DesignationId, applicationDbContext) : "No designation found";
                 crmMstContactDashboardHeaderDto.Department = !string.IsNullOrEmpty(crmMstContactCollection?.DepartmentId) ? crmMstDepartmentUtility.GetDepartmentName(crmMstContactCollection.DepartmentId, applicationDbContext) : "No department found";
                 crmMstContactDashboardHeaderDto.ContactType = !string.IsNullOrEmpty(crmMstContactCollection?.ContactTypeId) ? crmMstContactTypeUtility.GetContactTypeName(crmMstContactCollection.ContactTypeId, applicationDbContext) : "No contact type found";

            return crmMstContactDashboardHeaderDto;


            }
        }
    }
}
