// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.Master;
// using MediatR;
// using Microsoft.EntityFrameworkCore;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Queries.GetAll;
//
// public class AllContactQuery : IRequest<PaginatedList<CrmMstContactDto>>
// {
//     public string? SearchColumn { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
// }
//
// internal class AllContactBookQueryHandler(
//     ICrMDbContext applicationDbContext,
//     IMapper mapper,
//     ICacheService cacheService)
//     : IRequestHandler<AllContactQuery, PaginatedList<CrmMstContactDto>>
// {
//     private readonly IMapper _mapper = mapper;
//     private long _count = 0;
//              CrmMstOrganizationUtility _crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//              CrmMstDesignationUtility _crmMstDesignationUtility = new CrmMstDesignationUtility();
//              CrmMstDepartmentUtility _crmMstDepartmentUtility = new CrmMstDepartmentUtility();
//     public async Task<PaginatedList<CrmMstContactDto>> Handle(AllContactQuery request, CancellationToken cancellationToken)
//     {
//         // var contactBooks = cacheService.Get<List<CrmMstContactBookDto>>("contactBook") ?? await FetchDataFromDb(request, cancellationToken);
//         var contact = await FetchDataFromDb(request, cancellationToken);
//         return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
//     }
//     // private ProjectionDefinition<CrmMstContactEntity> CreateProjection() => Builders<CrmMstContactEntity>.Projection
//     //     .Include(x => x.ContactId)
//     //     .Include(x => x.FirstName)
//     //     .Include(x => x.ProfessionId)
//     //     .Include(x => x.PrimaryMobileNo)
//     //     .Include(x => x.OrganizationId)
//     //     .Include(x => x.Location)
//     //     .Include(x => x.PinCode)
//     //     .Include(x => x.DepartmentId)
//     //     .Include(x => x.PrimaryEmailId)
//     //     .Include(x => x.IsActive)
//     //     .Include(x => x.DesignationId);
//     private async Task<List<CrmMstContactDto>> FetchDataFromDb(AllContactQuery request, CancellationToken cancellationToken)
//     {
//         // var filter = Builders<CrmMstContactEntity>.Filter.Ne(x => x.ContactId, null);
//         // var projection = CreateProjection();
//         // // Get the total count of documents
//         // _count = await applicationDbContext.CrmMstContact.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
//         // // Fetch the paginated data
//         // var contactEntities = await applicationDbContext.CrmMstContact
//         //     .Find(filter)
//         //     .Project<CrmMstContactEntity>(projection)
//         //     .Skip((request.PageNumber - 1) * request.PageSize)
//         //     .Limit(request.PageSize)
//         //     .ToListAsync(cancellationToken);
//         // var contactBooks = ConvertEntitiesToDto(contactEntities);
//         // //cacheService.Set("contactBook", contactBooks, TimeSpan.FromMinutes(10));
//         // return contactBooks;
//         var contacts = await applicationDbContext.CrmMstContact
//             .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//
//         var organizations = await applicationDbContext.CrmMstOrganization
//             .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//         var designations = await applicationDbContext.CrmMstDesignation
//             .Find(Builders<CrmMstDesignationEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//         var departments = await applicationDbContext.CrmMstDepartment
//             .Find(Builders<CrmMstDepartmentEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//
//         var query = from contact in contacts
//             join organization in organizations on contact.OrganizationId equals organization.OrganizationId into orgGroup
//             from org in orgGroup.DefaultIfEmpty()
//             join designation in designations on contact.DesignationId equals designation.DesignationId into designationGroup
//             from designation in designationGroup.DefaultIfEmpty()
//             join department in departments on contact.DepartmentId equals department.DepartmentId into departmentGroup
//             from department in departmentGroup.DefaultIfEmpty()
//             select new CrmMstContactDto
//             {
//                 ContactId = contact.ContactId,
//                 PrimaryMobileNo = contact.PrimaryMobileNo,
//                 FirstName = contact.FirstName,
//                 OrganizationName = org != null ? org.OrganizationName : "No organization found",
//                 Designation = designation != null ? designation.Designation : "No organization found",
//                 Department =  department != null ? department.Department : "No organization found",
//                 Location = contact.Location,
//                 PinCode = contact.PinCode,
//                 PrimaryEmailId = contact.PrimaryEmailId,
//                 IsActive =contact.IsActive == 1 ? "Active" : "Deactive"
//             };
//
//         // Apply pagination and get total count
//         _count = query.Count();
//         var contactBooks = query
//             .Skip((request.PageNumber - 1) * request.PageSize)
//             .Take(request.PageSize)
//             .ToList();
//
//         return contactBooks;
//     }
//     // private List<CrmMstContactDto> ConvertEntitiesToDto(List<CrmMstContactEntity> contactEntities) => contactEntities.Select(x => new CrmMstContactDto
//     // {
//     //                  ContactId = x.ContactId,
//     //                  PrimaryMobileNo = x.PrimaryMobileNo,
//     //                  FirstName = x.FirstName,
//     //                  OrganizationName = !string.IsNullOrEmpty(x.OrganizationId) ? _crmMstOrganizationUtility.GetOrganizationName(x.OrganizationId, applicationDbContext) : "No organization found",
//     //                  Designation = !string.IsNullOrEmpty(x.DesignationId) ? _crmMstDesignationUtility.GetDesignationName(x.DesignationId, applicationDbContext) : "No designation found",
//     //                  Department = !string.IsNullOrEmpty(x.DepartmentId) ? _crmMstDepartmentUtility.GetDepartmentName(x.DepartmentId, applicationDbContext) : "No department found",
//     //                  Location = x.Location,
//     //                  PinCode = x.PinCode,
//     //                  PrimaryEmailId = x.PrimaryEmailId,
//     //                  IsActive = ""
//     //
//     // }).ToList();
//     private async Task<PaginatedList<CrmMstContactDto>> PaginateData(List<CrmMstContactDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
//     {
//         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//     }
// }
//
//
//
// //
// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
// // using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
// // using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// // using AvinyeCrm.Support.Application.Shared.Extensions;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Shared.Models;
// // using AvinyeCrm.Support.Domain.Dto;
// // using MediatR;
// // using Microsoft.Extensions.Caching.Memory;
// // using MongoDB.Driver;
// //
// // namespace AvinyeCrm.Support.Application.Features.Contact.Queries.GetAll;
// //
// // public class AllContactQuery : IRequest<PaginatedList<CrmMstContactDto>>
// // {
// //     public string? SearchColoum { get; init; }
// //     public string? SearchValue { get; init; }
// //     public string? SortColumn { get; init; }
// //     public string? SortOrder { get; init; }
// //     public string? Fields { get; init; }
// //     public int PageNumber { get; init; } = 1;
// //     public int PageSize { get; init; } = 10;
// //     internal class AllQuickContactQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,IMemoryCache cache)
// //         : IRequestHandler<AllContactQuery, PaginatedList<CrmMstContactDto>>
// //     {
// //         private readonly IMapper _mapper = mapper;
// //         private readonly IMemoryCache _cache = cache;
// //         public async Task<PaginatedList<CrmMstContactDto>> Handle(AllContactQuery request, CancellationToken cancellationToken)
// //         {
// //             CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
// //             CrmMstDesignationUtility crmMstDesignationUtility = new CrmMstDesignationUtility();
// //             CrmMstDepartmentUtility crmMstDepartmentUtility = new CrmMstDepartmentUtility();
// //             var crmMstContacts= new List<CrmMstContactDto>();
// //             if (!cache.TryGetValue("contact", out List<CrmMstContactDto>? crmMstContact))
// //             {
// //                 var cacheEntryOption = new MemoryCacheEntryOptions
// //                 {
// //                     AbsoluteExpiration = DateTime.Now.AddSeconds(30),
// //                     SlidingExpiration = TimeSpan.FromSeconds(30),
// //                     Size = 1024
// //                 };
// //                 crmMstContact = applicationDbContext.CrmMstContact.AsQueryable().Select(x => new CrmMstContactDto
// //                 {
// //                   ContactId  = x.ContactId,
// //                   FirstName = x.FirstName,
// //                   Profession = x.ProfessionId,
// //                   PrimaryMobileNo = x.PrimaryMobileNo,
// //                   OrganizationName = x.OrganizationId,
// //                   Location = x.Location,
// //                   PinCode = x.PinCode,
// //                   IsActive = x.IsActive == 1 ? "Active" : "Deactive",
// //                   PrimaryEmailId = x.PrimaryEmailId,
// //                   Department = x.DepartmentId,
// //                   Designation = x.DesignationId
// //                 }).Where(_=>true).ToList();
// //                 _cache.Set("contact", crmMstContact,cacheEntryOption);
// //             }
// //             if (crmMstContact != null)
// //                 foreach (var crmMstContactCollection in crmMstContact)
// //                 {
// //                     CrmMstContactDto crmMstContactDto = new CrmMstContactDto();
// //                     crmMstContactDto.ContactId = crmMstContactCollection.ContactId;
// //                     crmMstContactDto.PrimaryMobileNo = crmMstContactCollection.PrimaryMobileNo;
// //                     crmMstContactDto.FirstName = crmMstContactCollection.FirstName;
// //                     crmMstContactDto.OrganizationName = !string.IsNullOrEmpty(crmMstContactCollection.OrganizationName) ? crmMstOrganizationUtility.GetOrganizationName(crmMstContactCollection.OrganizationName, applicationDbContext) : "No organization found";
// //                     crmMstContactDto.Designation = !string.IsNullOrEmpty(crmMstContactCollection.Designation) ? crmMstDesignationUtility.GetDesignationName(crmMstContactCollection.Designation, applicationDbContext) : "No designation found";
// //                     crmMstContactDto.Department = !string.IsNullOrEmpty(crmMstContactCollection.Department) ? crmMstDepartmentUtility.GetDepartmentName(crmMstContactCollection.Department, applicationDbContext) : "No department found";
// //                     crmMstContactDto.Location = crmMstContactCollection.Location;
// //                     crmMstContactDto.PinCode = crmMstContactCollection.PinCode;
// //                     crmMstContactDto.PrimaryEmailId = crmMstContactCollection.PrimaryEmailId;
// //                     crmMstContactDto.IsActive = crmMstContactCollection.IsActive;
// //                     crmMstContacts.Add(crmMstContactDto);
// //                 }
// //
// //
// //
// //
// //
// //             if (request.SearchValue != null)
// //             {
// //                 if (request.SearchColoum?.ToLower() == "all")
// //                 {
// //                    // crmMstContact = crmMstContact.Where(x => x.contactGlobalId != null && x.contactFirstName != null && x.masterOrganizationSource.organizationName != null && x.masterOrganizationSource != null && x.primaryEmailId != null && x.contactFirstName != null && x.primaryMobileNo != null && (x.primaryMobileNo.Contains(request.searchValue) || x.contactFirstName.Contains(request.searchValue) || x.primaryEmailId.Contains(request.searchValue) || x.masterOrganizationSource.organizationName.Contains(request.searchValue) || x.masterBusinessTradeSource.businessTrade.Contains(request.searchValue)));
// //                 }
// //                 //else if (request.searchColoum.ToLower() == "businesstrade")
// //                 //{
// //                 //    votes = votes.AsQueryable().Where(x => x.businessTrade.Contains(request.searchValue));
// //                 //}
// //                 //else if (request.searchColoum.ToLower() == "masterbusinesstrade")
// //                 //{
// //                 //    votes = votes.AsQueryable().Where(x => x.masterBusinessTradeSource.businessTrade.Contains(request.searchValue));
// //                 //}
// //                 // Microsoft.Data.SqlClient.SqlException (0x80131904): Invalid column name 'int'.
// //                 //     Invalid column name 'masterOrganizationSourceorganizationGlobalId'.
// //                 //     Invalid column name 'organizationBranchCode'.
// //                 //     at Microsoft.Data.SqlClient.SqlConnection.OnError(SqlExcept…
// //             }
// //             var result = await crmMstContacts.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize,0, cancellationToken);
// //             return result;
// //         }
// //     }
// // }






//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Queries.GetAll;
//
// public class AllContactQuery : IRequest<PaginatedList<CrmMstContactDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//     internal class AllQuickContactQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,IMemoryCache cache)
//         : IRequestHandler<AllContactQuery, PaginatedList<CrmMstContactDto>>
//     {
//         private readonly IMapper _mapper = mapper;
//         private readonly IMemoryCache _cache = cache;
//         public async Task<PaginatedList<CrmMstContactDto>> Handle(AllContactQuery request, CancellationToken cancellationToken)
//         {
//             CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//             CrmMstDesignationUtility crmMstDesignationUtility = new CrmMstDesignationUtility();
//             CrmMstDepartmentUtility crmMstDepartmentUtility = new CrmMstDepartmentUtility();
//             var crmMstContacts= new List<CrmMstContactDto>();
//             if (!cache.TryGetValue("contact", out List<CrmMstContactDto>? crmMstContact))
//             {
//                 var cacheEntryOption = new MemoryCacheEntryOptions
//                 {
//                     AbsoluteExpiration = DateTime.Now.AddSeconds(30),
//                     SlidingExpiration = TimeSpan.FromSeconds(30),
//                     Size = 1024
//                 };
//                 crmMstContact = applicationDbContext.CrmMstContact.AsQueryable().Select(x => new CrmMstContactDto
//                 {
//                   ContactId  = x.ContactId,
//                   FirstName = x.FirstName,
//                   Profession = x.ProfessionId,
//                   PrimaryMobileNo = x.PrimaryMobileNo,
//                   OrganizationName = x.OrganizationId,
//                   Location = x.Location,
//                   PinCode = x.PinCode,
//                   IsActive = x.IsActive == 1 ? "Active" : "Deactive",
//                   PrimaryEmailId = x.PrimaryEmailId,
//                   Department = x.DepartmentId,
//                   Designation = x.DesignationId
//                 }).Where(_=>true).ToList();
//                 _cache.Set("contact", crmMstContact,cacheEntryOption);
//             }
//             if (crmMstContact != null)
//                 foreach (var crmMstContactCollection in crmMstContact)
//                 {
//                     CrmMstContactDto crmMstContactDto = new CrmMstContactDto();
//                     crmMstContactDto.ContactId = crmMstContactCollection.ContactId;
//                     crmMstContactDto.PrimaryMobileNo = crmMstContactCollection.PrimaryMobileNo;
//                     crmMstContactDto.FirstName = crmMstContactCollection.FirstName;
//                     crmMstContactDto.OrganizationName = !string.IsNullOrEmpty(crmMstContactCollection.OrganizationName) ? crmMstOrganizationUtility.GetOrganizationName(crmMstContactCollection.OrganizationName, applicationDbContext) : "No organization found";
//                     crmMstContactDto.Designation = !string.IsNullOrEmpty(crmMstContactCollection.Designation) ? crmMstDesignationUtility.GetDesignationName(crmMstContactCollection.Designation, applicationDbContext) : "No designation found";
//                     crmMstContactDto.Department = !string.IsNullOrEmpty(crmMstContactCollection.Department) ? crmMstDepartmentUtility.GetDepartmentName(crmMstContactCollection.Department, applicationDbContext) : "No department found";
//                     crmMstContactDto.Location = crmMstContactCollection.Location;
//                     crmMstContactDto.PinCode = crmMstContactCollection.PinCode;
//                     crmMstContactDto.PrimaryEmailId = crmMstContactCollection.PrimaryEmailId;
//                     crmMstContactDto.IsActive = crmMstContactCollection.IsActive;
//                     crmMstContacts.Add(crmMstContactDto);
//                 }
//
//
//
//
//
//             if (request.SearchValue != null)
//             {
//                 if (request.SearchColoum?.ToLower() == "all")
//                 {
//                    // crmMstContact = crmMstContact.Where(x => x.contactGlobalId != null && x.contactFirstName != null && x.masterOrganizationSource.organizationName != null && x.masterOrganizationSource != null && x.primaryEmailId != null && x.contactFirstName != null && x.primaryMobileNo != null && (x.primaryMobileNo.Contains(request.searchValue) || x.contactFirstName.Contains(request.searchValue) || x.primaryEmailId.Contains(request.searchValue) || x.masterOrganizationSource.organizationName.Contains(request.searchValue) || x.masterBusinessTradeSource.businessTrade.Contains(request.searchValue)));
//                 }
//                 //else if (request.searchColoum.ToLower() == "businesstrade")
//                 //{
//                 //    votes = votes.AsQueryable().Where(x => x.businessTrade.Contains(request.searchValue));
//                 //}
//                 //else if (request.searchColoum.ToLower() == "masterbusinesstrade")
//                 //{
//                 //    votes = votes.AsQueryable().Where(x => x.masterBusinessTradeSource.businessTrade.Contains(request.searchValue));
//                 //}
//                 // Microsoft.Data.SqlClient.SqlException (0x80131904): Invalid column name 'int'.
//                 //     Invalid column name 'masterOrganizationSourceorganizationGlobalId'.
//                 //     Invalid column name 'organizationBranchCode'.
//                 //     at Microsoft.Data.SqlClient.SqlConnection.OnError(SqlExcept…
//             }
//             var result = await crmMstContacts.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize,0, cancellationToken);
//             return result;
//         }
//     }
// }


using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;
namespace AvinyeCrm.Support.Application.Features.Contact.Queries.GetAll;
public class AllContactQuery : IRequest<PaginatedList<CrmMstContactDto>>
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal class AllContactBookQueryHandler(
    ICrMDbContext applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<AllContactQuery, PaginatedList<CrmMstContactDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;
    public async Task<PaginatedList<CrmMstContactDto>> Handle(AllContactQuery request, CancellationToken cancellationToken)
    {
        var contact = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
    }
    private async Task<List<CrmMstContactDto>> FetchDataFromDb(AllContactQuery request, CancellationToken cancellationToken)
    {
        var contacts = await applicationDbContext.CrmMstContact
            .Find(Builders<CrmMstContactEntity>.Filter.Empty)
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
        var query = from contact in contacts
            join organization in organizations on contact.OrganizationId equals organization.OrganizationId into orgGroup
            from org in orgGroup.DefaultIfEmpty()
            join designation in designations on contact.DesignationId equals designation.DesignationId into designationGroup
            from designation in designationGroup.DefaultIfEmpty()
            join department in departments on contact.DepartmentId equals department.DepartmentId into departmentGroup
            from department in departmentGroup.DefaultIfEmpty()
            select new CrmMstContactDto
            {
                ContactId = contact.ContactId,
                PrimaryMobileNo = contact.PrimaryMobileNo,
                FirstName = contact.FirstName,
                OrganizationName = org != null ? org.OrganizationName : "No organization found",
                Designation = designation != null ? designation.Designation : "No organization found",
                Department =  department != null ? department.Department : "No organization found",
                Location = contact.Location,
                PinCode = contact.PinCode,
                PrimaryEmailId = contact.PrimaryEmailId,
                IsActive =contact.IsActive == 1 ? "Active" : "Deactive"
            };
        _count = query.Count();
        var contactBooks = query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
        return contactBooks;
    }
    private async Task<PaginatedList<CrmMstContactDto>> PaginateData(List<CrmMstContactDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
