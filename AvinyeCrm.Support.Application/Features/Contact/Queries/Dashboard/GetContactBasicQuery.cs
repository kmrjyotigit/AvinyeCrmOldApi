// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Profession;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Dto.Contact;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Queries.Dashboard
// {
//     public class GetContactBasicQuery : IRequest<CrmContactDashboardInfoDto>
//     {
//         public required string ContactId { get; init; }
//         internal class GetContactBasicQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<GetContactBasicQuery, CrmContactDashboardInfoDto>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<CrmContactDashboardInfoDto> Handle(GetContactBasicQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                 CrmMstDepartmentUtility crmMstDepartmentUtility = new CrmMstDepartmentUtility();
//                 CrmMstDesignationUtility crmMstDesignationUtility = new CrmMstDesignationUtility();
//                 CrmMstProfessionUtility crmMstProfessionUtility = new CrmMstProfessionUtility();
//                 var crmContactPrimaryInfo = applicationDbContext.CrmMstContact.AsQueryable()
//                     .Where(x => x.ContactId == request.ContactId).Select(x => new CrmContactPrimaryInfoDto
//                     {
//                         FirstName = x.FirstName,
//                         PrimaryMobileNo = x.PrimaryMobileNo,
//                         PrimaryPhoneNo = x.PrimaryPhoneNo,
//                         PrimaryEmailId = x.PrimaryEmailId,
//                         PrimarySkypeId = x.PrimarySkypeId,
//                         ContactId = x.ContactId
//                     }).FirstOrDefault();
//                 var jobExperience = applicationDbContext.CrmContactJobExperience.AsQueryable()
//                     .Where(x => x.ContactPersonId == request.ContactId).Select(x => new CrmContactJobExperienceDetailDto()
//                     {
//                         OrganizationName = crmMstOrganizationUtility.GetOrganizationName(x.OrganizationId,applicationDbContext),
//                         DepartmentName = crmMstDepartmentUtility.GetDepartmentName(x.DepartmentId,applicationDbContext),
//                         DesignationName = crmMstDesignationUtility.GetDesignationName(x.DesignationId,applicationDbContext),
//                         ProfessionName = crmMstProfessionUtility.GetProfessionName(x.ProfessionId,applicationDbContext),
//                         JobStartDate = x.JobStartDate,
//                         JobEndDate = x.JobEndDate,
//                         IsPrimary = x.IsPrimary,
//                         IsCurrent = x.IsCurrent,
//                     }).FirstOrDefault();
//                 var contactAddress = applicationDbContext.CrmAddressDetail.AsQueryable()
//                     .Where(x => x.Co == request.ContactId).Select(x => new CrmContactJobExperienceDetailDto()
//                     {
//                         OrganizationName = crmMstOrganizationUtility.GetOrganizationName(x.OrganizationId,applicationDbContext),
//                         DepartmentName = crmMstDepartmentUtility.GetDepartmentName(x.DepartmentId,applicationDbContext),
//                         DesignationName = crmMstDesignationUtility.GetDesignationName(x.DesignationId,applicationDbContext),
//                         ProfessionName = crmMstProfessionUtility.GetProfessionName(x.ProfessionId,applicationDbContext),
//                         JobStartDate = x.JobStartDate,
//                         JobEndDate = x.JobEndDate,
//                         IsPrimary = x.IsPrimary,
//                         IsCurrent = x.IsCurrent,
//                     }).FirstOrDefault();
//             }
//
//             // public async Task<CrmContactDashboardInfoDto> Handle(ContactBasicInfoQuery request, CancellationToken cancellationToken)
//             // {
//             //      var crmMstContactCollection = applicationDbContext.CrmMstContact.AsQueryable().Select(x => new
//             // {
//             //     x.ContactId, x.FirstName, x.BusinessTypeId, x.ProfessionId, x.PrimaryMobileNo,x.OrganizationId,
//             //     x.Location, x.PinCode, x.IsActive,x.PrimaryEmailId,x.ContactTypeId
//             // }).Where(x=>x.ContactId==request.ContactId);
//             //
//             // //var totalRecord = crmMstContactCollection.ToList().Count;
//             // // if (request.searchValue != null)
//             // // {
//             // //     if (request.searchColoum?.ToLower() == "all")
//             // //     {
//             // //        // crmMstContact = crmMstContact.Where(x => x.contactGlobalId != null && x.contactFirstName != null && x.masterOrganizationSource.organizationName != null && x.masterOrganizationSource != null && x.primaryEmailId != null && x.contactFirstName != null && x.primaryMobileNo != null && (x.primaryMobileNo.Contains(request.searchValue) || x.contactFirstName.Contains(request.searchValue) || x.primaryEmailId.Contains(request.searchValue) || x.masterOrganizationSource.organizationName.Contains(request.searchValue) || x.masterBusinessTradeSource.businessTrade.Contains(request.searchValue)));
//             // //     }
//             // //     //else if (request.searchColoum.ToLower() == "businesstrade")
//             // //     //{
//             // //     //    votes = votes.AsQueryable().Where(x => x.businessTrade.Contains(request.searchValue));
//             // //     //}
//             // //     //else if (request.searchColoum.ToLower() == "masterbusinesstrade")
//             // //     //{
//             // //     //    votes = votes.AsQueryable().Where(x => x.masterBusinessTradeSource.businessTrade.Contains(request.searchValue));
//             // //     //}
//             // //     // Microsoft.Data.SqlClient.SqlException (0x80131904): Invalid column name 'int'.
//             // //     //     Invalid column name 'masterOrganizationSourceorganizationGlobalId'.
//             // //     //     Invalid column name 'organizationBranchCode'.
//             // //     //     at Microsoft.Data.SqlClient.SqlConnection.OnError(SqlExcept…
//             // // }
//             //
//             // var contactBasicInfo =  crmMstContactCollection.Select(x => new CrmMstContactBasicInfoDto
//             // {
//             //      FirstName = x.FirstName,
//             //      OrganizationName = !string.IsNullOrEmpty(x.OrganizationId) ? x.OrganizationId : "Update",
//             //      PrimaryMobileNo = x.PrimaryMobileNo,
//             //      Profession = !string.IsNullOrEmpty(x.ProfessionId) ? x.ProfessionId : "Update",
//             //      ContactType= !string.IsNullOrEmpty(x.ContactTypeId) ? x.ContactTypeId : "Update",
//             //      Location = !string.IsNullOrEmpty(x.Location) ? x.Location : "Update",
//             //      PinCode =!string.IsNullOrEmpty(x.PinCode) ? x.PinCode : "Update",
//             // }).First();
//             // return contactBasicInfo;
//
//
//             }
//         }
//     }
// }

using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.Contact;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.Dashboard
{
    public class ContactDashboardBasicQuery : IRequest<CrmContactDashboardInfoDto>
    {
        public required string ContactId { get; init; }
        internal class ContactPrimaryInfoQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<ContactDashboardBasicQuery, CrmContactDashboardInfoDto>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<CrmContactDashboardInfoDto> Handle(ContactDashboardBasicQuery request, CancellationToken cancellationToken)
            {
                var crmContactPrimaryInfo = applicationDbContext.CrmMstContact.AsQueryable()
                    .Where(x => x.ContactId == request.ContactId).Select(x => new CrmContactPrimaryInfoDto
                    {
                        FirstName = x.FirstName,
                        PrimaryMobileNo = x.PrimaryMobileNo,
                        PrimaryPhoneNo = x.PrimaryPhoneNo,
                        PrimaryEmailId = x.PrimaryEmailId,
                        PrimarySkypeId = x.PrimarySkypeId,
                        ContactId = x.ContactId
                    }).FirstOrDefault();
                var jobExperiences = await applicationDbContext.CrmContactJobExperience
                    .Find(x => x.ContactPersonId == request.ContactId && x.IsCurrent==true)
                    .ToListAsync(cancellationToken);
                var organizations = await applicationDbContext.CrmMstOrganization
                    .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var designations = await applicationDbContext.CrmMstDesignation
                    .Find(Builders<CrmMstDesignationEntity>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var departments = await applicationDbContext.CrmMstDepartment
                    .Find(Builders<CrmMstDepartmentEntity>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var professions = await applicationDbContext.CrmMstProfession
                    .Find(Builders<CrmMstProfessionEntity>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var queryJobExperience = from jobExperience in jobExperiences
                    join organization in organizations on jobExperience.OrganizationId equals organization.OrganizationId into orgGroup
                    from org in orgGroup.DefaultIfEmpty()
                    join designation in designations on jobExperience.DesignationId equals designation.DesignationId into designationGroup
                    from designationG in designationGroup.DefaultIfEmpty()
                    join department in departments on jobExperience.DepartmentId equals department.DepartmentId into departmentGroup
                    from departmentG in departmentGroup.DefaultIfEmpty()
                    join profession in professions on jobExperience.ProfessionId equals profession.ProfessionId into professionGroup
                    from professionG in professionGroup.DefaultIfEmpty()
                    select new CrmContactJobExperienceDetailDto
                    {
                        OrganizationName = org?.OrganizationName ?? "No organization found",
                        DesignationName = designationG?.Designation ?? "No designation found",
                        DepartmentName = departmentG?.Department ?? "No department found",
                        ProfessionName = professionG?.Profession ?? "No department found",
                        JobStartDate = jobExperience.JobStartDate,
                    };
                var contactAddresses = await applicationDbContext.CrmAddressDetail
                    .Find(x => x.ContactPersonId == request.ContactId)
                    .ToListAsync(cancellationToken);
                var addressTypes = await applicationDbContext.CrmSystemAddressType
                    .Find(Builders<CrmSystemAddressType>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var visitTimeSlots = await applicationDbContext.CrmSystemVisitTimeSlot
                    .Find(Builders<CrmSystemVisitTimeSlot>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var queryAddress = from contactAddress in contactAddresses
                    join addressType in addressTypes on contactAddress.AddressTypeId equals addressType.AddressTypeId into addressTypeGroup
                    from addressTypeG in addressTypeGroup.DefaultIfEmpty()
                    join visitTimeSlot in visitTimeSlots on contactAddress.VisitTimeSlotId equals visitTimeSlot.VisitTimeSlotId into visitTimeSlotGroup
                    from visitTimeSlotG in visitTimeSlotGroup.DefaultIfEmpty()
                    select new CrmContactAddressDetailDto
                    {
                        AddressType = addressTypeG?.AddressType ?? "No organization found",
                        VisitTimeSlot = visitTimeSlotG?.VisitTimeSlot ?? "No designation found",
                        PinCode = contactAddress.PinCode,
                        Location = contactAddress.Location,
                        NearestLandMark = contactAddress.NearestLandMark,
                        Address = contactAddress.Address,
                    };
                CrmContactDashboardInfoDto crmContactDashboardInfoDto = new CrmContactDashboardInfoDto();
                crmContactDashboardInfoDto.FirstName = crmContactPrimaryInfo.FirstName;
                crmContactDashboardInfoDto.PrimaryMobileNo = crmContactPrimaryInfo.PrimaryMobileNo;
                crmContactDashboardInfoDto.PrimaryPhoneNo = crmContactPrimaryInfo.PrimaryPhoneNo;
                crmContactDashboardInfoDto.PrimaryEmailId = crmContactPrimaryInfo.PrimaryEmailId;
                crmContactDashboardInfoDto.PrimarySkypeId = crmContactPrimaryInfo.PrimarySkypeId;
                crmContactDashboardInfoDto.OrganizationName = queryJobExperience.FirstOrDefault()?.OrganizationName;
                crmContactDashboardInfoDto.DesignationName = queryJobExperience.FirstOrDefault()?.DesignationName;
                crmContactDashboardInfoDto.DepartmentName = queryJobExperience.FirstOrDefault()?.DepartmentName;
                crmContactDashboardInfoDto.ProfessionName = queryJobExperience.FirstOrDefault()?.ProfessionName;
                crmContactDashboardInfoDto.JobStartDate = queryJobExperience.FirstOrDefault()?.JobStartDate;
                crmContactDashboardInfoDto.AddressType = queryAddress.FirstOrDefault()?.AddressType;
                crmContactDashboardInfoDto.VisitTimeSlot = queryAddress.FirstOrDefault()?.VisitTimeSlot;
                crmContactDashboardInfoDto.PinCode = queryAddress.FirstOrDefault()?.PinCode;
                crmContactDashboardInfoDto.Location = queryAddress.FirstOrDefault()?.Location;
                crmContactDashboardInfoDto.NearestLandMark = queryAddress.FirstOrDefault()?.NearestLandMark;
            return crmContactDashboardInfoDto;


            }
        }
    }
}
