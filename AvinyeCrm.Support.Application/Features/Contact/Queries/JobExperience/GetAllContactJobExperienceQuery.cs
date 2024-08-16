// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.Contact;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.Master;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Queries.JobExperience;
// public class AllContactJobExperienceQuery : IRequest<PaginatedList<CrmContactJobExperienceDetailDto>>
// {
//     public string?FilterReference { get; set; }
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
//     : IRequestHandler<AllContactJobExperienceQuery, PaginatedList<CrmContactJobExperienceDetailDto>>
// {
//     private readonly IMapper _mapper = mapper;
//     private long _count = 0;
//     public async Task<PaginatedList<CrmContactJobExperienceDetailDto>> Handle(AllContactJobExperienceQuery request, CancellationToken cancellationToken)
//     {
//         var contact = await FetchDataFromDb(request, cancellationToken);
//         return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
//     }
//     private async Task<List<CrmContactJobExperienceDetailDto>> FetchDataFromDb(AllContactJobExperienceQuery request, CancellationToken cancellationToken)
//     {
//         var jobExperiences = await applicationDbContext.CrmContactJobExperience
//             .Find(Builders<CrmContactJobExperienceEntity>.Filter.Eq(x=>x.ContactPersonId==request.FilterReference))
//             .ToListAsync(cancellationToken);
//         var organizations = await applicationDbContext.CrmMstOrganization
//             .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//         var designations = await applicationDbContext.CrmMstDesignation
//             .Find(Builders<CrmMstDesignationEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//         var departments = await applicationDbContext.CrmMstDepartment
//             .Find(Builders<CrmMstDepartmentEntity>.Filter.Empty)
//             .ToListAsync(cancellationToken);
//         var query = from jobExperience in jobExperiences
//             join organization in organizations on jobExperience.OrganizationId equals organization.OrganizationId into orgGroup
//             from org in orgGroup.DefaultIfEmpty()
//             join designation in designations on jobExperience.DesignationId equals designation.DesignationId into designationGroup
//             from designation in designationGroup.DefaultIfEmpty()
//             join department in departments on jobExperience.DepartmentId equals department.DepartmentId into departmentGroup
//             from department in departmentGroup.DefaultIfEmpty()
//             select new CrmContactJobExperienceDetailDto
//             {
//                 OrganizationName = org != null ? org.OrganizationName : "No organization found",
//                 DesignationName = designation != null ? designation.Designation : "No organization found",
//                 DepartmentName =  department != null ? department.Department : "No organization found",
//                 JobStartDate = jobExperience.JobStartDate,
//                 JobEndDate = jobExperience.JobEndDate,
//                 IsPrimary=jobExperience.IsPrimary,
//                 IsCurrent=jobExperience.IsCurrent,
//                 IsActive =jobExperience.IsActive == 1 ? "Active" : "Deactive"
//             };
//         _count = query.Count();
//         var contactBooks = query
//             .Skip((request.PageNumber - 1) * request.PageSize)
//             .Take(request.PageSize)
//             .ToList();
//         return contactBooks;
//     }
//     private async Task<PaginatedList<CrmContactJobExperienceDetailDto>> PaginateData(List<CrmContactJobExperienceDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
//     {
//         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//     }
// }
//
// using System.Text.RegularExpressions;
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.CommunicationType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Profession;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.Contact;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Queries.JobExperience;
//
//  public class AllContactJobExperienceQuery : IRequest<PaginatedList<CrmContactJobExperienceDetailDto>>
//     {
//         public string?FilterReference { get; set; }
//         public string? SearchColoum { get; init; }
//         public string? SearchValue { get; init; }
//         public string? SortColumn { get; init; }
//         public string? SortOrder { get; init; }
//         public string? Fields { get; init; }
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 10;
//         internal class AllContactJobExperienceQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
//             : IRequestHandler<AllContactJobExperienceQuery, PaginatedList<CrmContactJobExperienceDetailDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//             public async Task<PaginatedList<CrmContactJobExperienceDetailDto>> Handle(AllContactJobExperienceQuery request, CancellationToken cancellationToken)
//             {
//                  var crmMstCommunications= new List<CrmContactJobExperienceDetailDto>();
//                 CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                 CrmMstDepartmentUtility crmMstDepartmentUtility = new CrmMstDepartmentUtility();
//                 CrmMstDesignationUtility crmMstDesignationUtility = new CrmMstDesignationUtility();
//                 CrmMstProfessionUtility crmMstProfessionUtility = new CrmMstProfessionUtility();
//                 if (!cache.TryGetValue("CrmContactJobExperienceDetail", out IMongoQueryable<CrmContactJobExperienceDetailDto>? crmContactJobExperienceDetail))
//                 {
//                     var cacheEntryOption = new MemoryCacheEntryOptions
//                     {
//                         AbsoluteExpiration = DateTime.Now.AddSeconds(30),
//                         SlidingExpiration = TimeSpan.FromSeconds(30),
//                         Size = 1024
//                     };
//
//                     crmContactJobExperienceDetail = applicationDbContext.CrmContactJobExperience.AsQueryable().Where(x=>x.ContactPersonId==request.FilterReference).Select(x =>
//                         new CrmContactJobExperienceDetailDto
//                         {
//
//                             OrganizationId=x.OrganizationId,
//                             DesignationId = x.DesignationId,
//                             DepartmentId = x.DepartmentId,
//                             ProfessionId = x.ProfessionId,
//                             JobStartDate = x.JobStartDate,
//                             JobEndDate = x.JobEndDate,
//                             IsPrimary = x.IsPrimary,
//                             IsCurrent = x.IsCurrent
//                         });
//                         // }).Where(x=>x.ContactPersonId==request.FilterReference);
//                     ;
//                     _cache.Set("crmContactCommunication", crmContactJobExperienceDetail, cacheEntryOption);
//                 }
//                 if (crmContactJobExperienceDetail != null)
//                     foreach (var communicationCollection in crmContactJobExperienceDetail)
//                     {
//                         CrmContactJobExperienceDetailDto crmContactJobExperienceDetailDto = new CrmContactJobExperienceDetailDto
//                             {
//                                 OrganizationId = communicationCollection.OrganizationId,
//                                 OrganizationName = crmMstOrganizationUtility.GetOrganizationName(communicationCollection.OrganizationId,applicationDbContext),
//                                 DepartmentId = communicationCollection.DepartmentId,
//                                 DepartmentName = crmMstDepartmentUtility.GetDepartmentName(communicationCollection.DepartmentId,applicationDbContext),
//                                 DesignationId = communicationCollection.DesignationId,
//                                 DesignationName = crmMstDesignationUtility.GetDesignationName(communicationCollection.DesignationId,applicationDbContext),
//                                 ProfessionId = communicationCollection.ProfessionId,
//                                 ProfessionName = crmMstProfessionUtility.GetProfessionName(communicationCollection.ProfessionId,applicationDbContext),
//                                 JobStartDate = communicationCollection.JobStartDate,
//                                 JobEndDate = communicationCollection.JobEndDate,
//                                 IsPrimary = communicationCollection.IsPrimary,
//                                 IsCurrent = communicationCollection.IsCurrent,
//                             };
//                         crmMstCommunications.Add(crmContactJobExperienceDetailDto);
//                     }
//
//                 // if (request.SearchColoum != null)
//                 // {
//                 //     var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 //     if (searchParam != null)
//                 //         foreach (var param in searchParam)
//                 //         {
//                 //             if (param.matchColoum?.ToLower() == "Global".ToLower())
//                 //             {
//                 //                 crmMstCommunications =
//                 //                 [
//                 //                     ..crmMstCommunications.AsQueryable().Where(x =>
//                 //                         x.CommunicationType != null && param.matchValue != null && x.CommunicationDetail != null && (x.CommunicationDetail.Contains(param.matchValue) ||
//                 //                             x.CommunicationType.Contains(param.matchValue)))
//                 //                 ];
//                 //             }
//                 //             else if (param.matchColoum?.ToLower() == "profession".ToLower())
//                 //             {
//                 //                 crmMstCommunications =
//                 //                 [
//                 //                     ..crmMstCommunications.AsQueryable()
//                 //                         .Where(x => param.matchValue != null && x.CommunicationType != null && Regex.IsMatch(x.CommunicationType,param.matchValue,RegexOptions.IgnoreCase))
//                 //                 ];
//                 //             }
//                 //             else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
//                 //             {
//                 //                 crmMstCommunications =
//                 //                 [
//                 //                     ..crmMstCommunications.AsQueryable().Where(x =>
//                 //                         x.CommunicationDetail != null && param.matchValue != null && x.CommunicationDetail != null &&
//                 //                         x.CommunicationDetail.Contains(param.matchValue))
//                 //                 ];
//                 //             }
//                 //         }
//                 // }
//                 var result =await crmMstCommunications.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
//                  return  result;
//
//             }
//         }
//     }


using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.Contact;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.JobExperience
{
    public class AllContactJobExperienceQuery : IRequest<PaginatedList<CrmContactJobExperienceDetailDto>>
    {
        public string? FilterReference { get; set; }
        public string? SearchColumn { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    internal class AllContactBookQueryHandler : IRequestHandler<AllContactJobExperienceQuery, PaginatedList<CrmContactJobExperienceDetailDto>>
    {
        private readonly ICrMDbContext _applicationDbContext;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;

        public AllContactBookQueryHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            ICacheService cacheService)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
            _cacheService = cacheService;
        }

        public async Task<PaginatedList<CrmContactJobExperienceDetailDto>> Handle(AllContactJobExperienceQuery request, CancellationToken cancellationToken)
        {
            var contact = await FetchDataFromDb(request, cancellationToken);
            return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
        }

        private async Task<List<CrmContactJobExperienceDetailDto>> FetchDataFromDb(AllContactJobExperienceQuery request, CancellationToken cancellationToken)
        {
            var jobExperiences = await _applicationDbContext.CrmContactJobExperience
                .Find(x => x.ContactPersonId == request.FilterReference)
                .ToListAsync(cancellationToken);

            var organizations = await _applicationDbContext.CrmMstOrganization
                .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);

            var designations = await _applicationDbContext.CrmMstDesignation
                .Find(Builders<CrmMstDesignationEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);

            var departments = await _applicationDbContext.CrmMstDepartment
                .Find(Builders<CrmMstDepartmentEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);
            var professions = await _applicationDbContext.CrmMstProfession
                .Find(Builders<CrmMstProfessionEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);

            var query = from jobExperience in jobExperiences
                        join organization in organizations on jobExperience.OrganizationId equals organization.OrganizationId into orgGroup
                        from org in orgGroup.DefaultIfEmpty()
                        join designation in designations on jobExperience.DesignationId equals designation.DesignationId into designationGroup
                        from designationG in designationGroup.DefaultIfEmpty()
                        join department in departments on jobExperience.DepartmentId equals department.DepartmentId into departmentGroup
                        from departmentG in departmentGroup.DefaultIfEmpty()
                        join profession in professions on jobExperience.ProfessionId equals profession.ProfessionId into professionGroup
                        from prefessionG in professionGroup.DefaultIfEmpty()
                        select new CrmContactJobExperienceDetailDto
                        {
                            OrganizationName = org?.OrganizationName ?? "No organization found",
                            DesignationName = designationG?.Designation ?? "No designation found",
                            DepartmentName = departmentG?.Department ?? "No department found",
                            ProfessionName = prefessionG?.Profession ?? "No department found",
                            JobStartDate = jobExperience.JobStartDate,
                            JobEndDate = jobExperience.JobEndDate,
                            IsPrimary = jobExperience.IsPrimary,
                            IsCurrent = jobExperience.IsCurrent,
                            IsActive = jobExperience.IsActive == 1 ? "Active" : "Deactive"
                        };

            var contactBooks = query.ToList();
            return contactBooks;
        }

        private async Task<PaginatedList<CrmContactJobExperienceDetailDto>> PaginateData(List<CrmContactJobExperienceDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var paginatedList = await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, contactBooks.Count, cancellationToken);
            return paginatedList;
        }
    }
}
