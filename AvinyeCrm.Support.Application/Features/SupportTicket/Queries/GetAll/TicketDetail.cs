// using System.Text.Json;
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
//
//     public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         public string? SearchColoum { get; init; }
//         public string? SearchValue { get; init; }
//         public string? SortColumn { get; init; }
//         public string? SortOrder { get; init; }
//         public string? Fields { get; init; }
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 10;
//
//         internal class
//             AllSupportTicketQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache,ICacheService _cacheService)
//             : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             private readonly IMemoryCache _cache = cache;
//
//             public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 var crmSupportTicketDetails= new List<CrmSupportTicketDetailDto>();
//                 CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility( _cacheService);
//                 CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//                 ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
//                 CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                 CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                 var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//                 var filters = new List<FilterDefinition<CrmSupportTicketEntity>>();
//                 if (request.SearchColoum != null)
//                 {
//                     var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                     var columnToPropertyMap = new Dictionary<string, string>
//                     {
//                         {"global", "contact_no"},
//                         {"contactno", "contact_no"},
//                         {"userticketcode", "user_ticket_code"},
//                         {"ticketcreatedate", "ticket_create_date"}
//                     };
//
//                     if (searchParam != null)
//                     {
//                         foreach (var param in searchParam)
//                         {
//                             if (param.matchColoum != null && columnToPropertyMap.TryGetValue(param.matchColoum.ToLower(), out var propertyName))
//                             {
//                                 if (!string.IsNullOrEmpty(param.matchValue))
//                                 {
//                                     var filter = filterBuilder.Regex(propertyName, new BsonRegularExpression("^" + param.matchValue, "i"));
//                                     filters.Add(filter);
//
//                                     if (propertyName == "contact_no" && param.matchColoum.Equals("global", StringComparison.OrdinalIgnoreCase))
//                                     {
//                                         filter = filterBuilder.Regex("user_ticket_code", new BsonRegularExpression("^" + param.matchValue, "i"));
//                                         filters.Add(filter);
//                                     }
//                                 }
//                             }
//                         }
//                     }
//                 }
//                 List<CrmSupportTicketDetailDto> crmSupportTicketDetail = null;
//                 if (filters.Count != 0)
//                 {
//                     var pipeline = new BsonDocument[]
//                     {
//                         new BsonDocument("$lookup",
//                             new BsonDocument
//                             {
//                                 { "from", "CrmMstContactBook" },
//                                 { "localField", "contact_book_id" },
//                                 { "foreignField", "contact_book_id" },
//                                 { "as", "orgInfo" }
//                             }),
//                             new BsonDocument("$addFields", new BsonDocument
//                             {
//                                 { "orgInfoFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$orgInfo", 0 }) }
//                             }),
//                             // new BsonDocument("$addFields", new BsonDocument
//                             // {
//                             //     { "contactPersonName", "$orgInfoFirst.contact_person_name" },
//                             //     { "organizationName", "$orgInfoFirst.organization_name" },
//                             //     { "organizationId", "$orgInfoFirst.organization_id" }
//                             // }),
//                             new BsonDocument("$project", new BsonDocument
//                             {
//                                 { "TicketId", "$ticket_id" }, // Assuming _id is mapped to TicketId
//                                 { "UserTicketCode", "$user_ticket_code" },
//                                 { "TicketLastActivityBy", "$last_activity_by_id" },
//                                 { "ContactNo", "$contact_no" },
//                                 { "OrganizationName", "$orgInfoFirst.organization_name" },
//                                 { "ContactPersonName", "$orgInfoFirst.contact_person_name" },
//                                 { "OrganizationId", "$orgInfoFirst.organization_id" },
//                                 { "ContactBookId", "$contact_book_id" },
//                                 { "ContactPersonId", "$orgInfoFirst.contact_person_id" },
//                                 { "TicketLastActivityReference", "$last_activity_reference_id" },
//                                 { "TicketLastActivityType", "$last_activity_type_id" },
//                                 { "TicketCreateDate", "$ticket_create_date" },
//                                 { "TicketLastActivityDate", "$last_activity_date_time" },
//                                 { "TicketLastActivityStatus", "$last_activity_status_id" },
//                                 { "TicketCurrentWorkingStatus", "$ticket_current_working_status" },
//                                 { "ProblemCount", "$problem_count" }
//                             }),
//                             new BsonDocument("$skip", (request.PageNumber - 1) * request.PageSize),
//                             new BsonDocument("$limit", request.PageSize)
//                     };
//                     var results = await applicationDbContext.CrmSupportTicket.Aggregate<BsonDocument>(pipeline).ToListAsync(cancellationToken: cancellationToken);
//                     results.ForEach(doc => Console.WriteLine(doc.ToJson()));
//                     crmSupportTicketDetail = results.Select(x => new CrmSupportTicketDetailDto
//                     {
//                         TicketId =GetStringOrDefault(x, "TicketId"),
//                         UserTicketCode = GetStringOrDefault(x, "UserTicketCode"),
//                         TicketLastActivityBy = GetStringOrDefault(x, "TicketLastActivityBy"),
//                         ContactNo = GetStringOrDefault(x, "ContactNo"),
//                         OrganizationName =GetStringOrDefault(x, "OrganizationName"),
//                         ContactPersonName =GetStringOrDefault(x, "ContactPersonName"),
//                         // OrganizationId = GetStringOrDefault(x,"OrganizationId"),
//                         ContactBookId = GetStringOrDefault(x,"ContactBookId"),
//                         // ContactPersonId = GetStringOrDefault(x,"ContactPersonId"),
//                         // TicketLastActivityReference = GetStringOrDefault(x,"TicketLastActivityReference"),
//                         // TicketLastActivityType = GetStringOrDefault(x,"TicketLastActivityType").ToString(),
//                         // // TicketCreateDate = GetStringOrDefault(x,"TicketCreateDate").ToString(),
//                         // // TicketLastActivityDate = GetStringOrDefault(x,"TicketLastActivityDate").ToUniversalTime(),
//                         // TicketLastActivityStatus = GetStringOrDefault(x,"TicketLastActivityStatus").ToString(),
//                         // TicketCurrentWorkingStatus =GetStringOrDefault(x,"TicketCurrentWorkingStatus").ToString(),
//                         // ProblemCount = GetStringOrDefault(x,"ProblemCount")
//                     }).ToList();
//                 }
//                 // else
//                 // {
//                 //     crmSupportTicketDetail = await applicationDbContext.CrmSupportTicket.AsQueryable()
//                 //     .Select(x => new CrmSupportTicketDetailDto
//                 //     {
//                 //         TicketId = x.TicketId,
//                 //         UserTicketCode = x.UserTicketCode,
//                 //         TicketLastActivityBy = x.LastActivityById,
//                 //         ContactNo = x.ContactNo,
//                 //         OrganizationName = x.OrganizationName,
//                 //         ContactPersonName = x.ContactPersonName,
//                 //         OrganizationId = x.OrganizationId,
//                 //         ContactBookId = x.ContactBookId,
//                 //         ContactPersonId = x.ContactPersonId,
//                 //         TicketLastActivityReference = x.LastActivityReferenceId,
//                 //         TicketLastActivityType = x.LastActivityTypeId,
//                 //         TicketCreateDate = x.TicketCreateDate,
//                 //         TicketLastActivityDate = x.LastActivityDateTime,
//                 //         TicketLastActivityStatus = x.LastActivityStatusId,
//                 //         TicketCurrentWorkingStatus = x.TicketCurrentWorkingStatus,
//                 //         ProblemCount = x.ProblemCount
//                 //     }).ToListAsync(cancellationToken: cancellationToken);
//                 // }
//             // Caching
//             var cacheEntryOption = new MemoryCacheEntryOptions
//             {
//                 AbsoluteExpiration = DateTime.Now.AddSeconds(30),
//                 SlidingExpiration = TimeSpan.FromSeconds(30),
//                 Size = 1024
//             };
//
//         //    _cache.Set("supportTicket", crmSupportTicketDetail, cacheEntryOption);
//
//                     // if (crmSupportTicketDetail != null)
//                     //     foreach (var crmMstTicketCollection in crmSupportTicketDetail)
//                     //     {
//                     //         CrmSupportTicketDetailDto crmSupportTicketDetailDto = new CrmSupportTicketDetailDto();
//                     //         crmSupportTicketDetailDto.TicketId = crmMstTicketCollection.TicketId;
//                     //         crmSupportTicketDetailDto.UserTicketCode = crmMstTicketCollection.UserTicketCode;
//                     //         crmSupportTicketDetailDto.TicketLastActivityType =
//                     //             crmLastActivityTypeUtility.GetLastActivityType(
//                     //                 crmMstTicketCollection.TicketLastActivityType, applicationDbContext);
//                     //         crmSupportTicketDetailDto.TicketLastActivityStatus =
//                     //             crmLastActivityStatusUtility.GetLastActivityStatus(
//                     //                 crmMstTicketCollection.TicketLastActivityStatus, applicationDbContext);
//                     //         crmSupportTicketDetailDto.TicketLastActivityBy =
//                     //             managementSystemUserUtility.GetSystemUserName(crmMstTicketCollection.TicketLastActivityBy,
//                     //                 applicationDbContext);
//                     //         crmSupportTicketDetailDto.ContactNo = crmMstTicketCollection.ContactNo;
//                     //         crmSupportTicketDetailDto.OrganizationId = crmMstTicketCollection.OrganizationId;
//                     //         if (!string.IsNullOrEmpty(crmMstTicketCollection.OrganizationId))
//                     //         {
//                     //             crmSupportTicketDetailDto.OrganizationName =
//                     //                 crmMstOrganizationUtility.GetOrganizationName(crmMstTicketCollection.OrganizationId,
//                     //                     applicationDbContext);
//                     //         }
//                     //         else
//                     //         {
//                     //             crmSupportTicketDetailDto.OrganizationName = crmMstTicketCollection.OrganizationName;
//                     //         }
//                     //         crmSupportTicketDetailDto.ContactPersonId = crmMstTicketCollection.ContactPersonId;
//                     //         if (!string.IsNullOrEmpty(crmMstTicketCollection.ContactPersonId))
//                     //         {
//                     //             crmSupportTicketDetailDto.ContactPersonName =
//                     //                 crmMstContactPersonUtility.GetContactPerson(crmMstTicketCollection.ContactPersonId,
//                     //                     applicationDbContext);
//                     //         }
//                     //         else
//                     //         {
//                     //             crmSupportTicketDetailDto.ContactPersonName = crmMstTicketCollection.ContactPersonName;
//                     //         }
//                     //         crmSupportTicketDetailDto.TicketCreateDate = crmMstTicketCollection.TicketCreateDate;
//                     //         crmSupportTicketDetailDto.TicketLastActivityDate = crmMstTicketCollection.TicketLastActivityDate;
//                     //         if (crmMstTicketCollection.TicketCurrentWorkingStatus == "WORKING")
//                     //         {
//                     //             crmSupportTicketDetailDto.TicketCurrentWorkingStatuss = false;
//                     //         }
//                     //         else
//                     //         {
//                     //             crmSupportTicketDetailDto.TicketCurrentWorkingStatuss = true;
//                     //         }
//                     //         crmSupportTicketDetailDto.TicketCurrentWorkingStatus = crmMstTicketCollection.TicketCurrentWorkingStatus;
//                     //         crmSupportTicketDetailDto.ProblemCount = crmMstTicketCollection.ProblemCount;
//                     //         crmSupportTicketDetails.Add(crmSupportTicketDetailDto);
//                     //     }
//                     // if (request.SearchColoum != null)
//                     // {
//                     //     searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                     //     if (searchParam != null)
//                     //         foreach (var param in searchParam)
//                     //         {
//                     //             // if (param.matchColoum?.ToLower() == "Global".ToLower())
//                     //             // {
//                     //             //     crmSupportTicketDetails =
//                     //             //     [
//                     //             //         ..crmSupportTicketDetails.AsQueryable().Where(x =>
//                     //             //             x.UserTicketCode != null && param.matchValue != null && x.ContactNo != null && (x.ContactNo.Contains(param.matchValue) ||
//                     //             //                 x.UserTicketCode.Contains(param.matchValue)))
//                     //             //     ];
//                     //             // }
//                     //             // else if (param.matchColoum?.ToLower() == "ContactNo".ToLower())
//                     //             // {
//                     //             //     crmSupportTicketDetails =
//                     //             //     [
//                     //             //         ..crmSupportTicketDetails.AsQueryable().Where(x =>
//                     //             //              x.ContactNo != null && (x.ContactNo.Contains(param.matchColoum)))
//                     //             //     ];
//                     //             // }
//                     //             // else if (param.matchColoum?.ToLower() == "UserTicketCode".ToLower())
//                     //             // {
//                     //             //     crmSupportTicketDetails =
//                     //             //     [
//                     //             //         ..crmSupportTicketDetails.AsQueryable().Where(x =>
//                     //             //             x.UserTicketCode != null && (x.UserTicketCode.StartsWith(param.matchColoum)))
//                     //             //     ];
//                     //             // }
//                     //             // else if (param.matchColoum?.ToLower() == "profession".ToLower())
//                     //             // {
//                     //             //     crmSupportTicketDetails =
//                     //             //     [
//                     //             //         ..crmSupportTicketDetails.AsQueryable()
//                     //             //             .Where(x => param.matchValue != null && x.BusinessType != null && Regex.IsMatch(x.BusinessType,param.matchValue,RegexOptions.IgnoreCase))
//                     //             //     ];
//                     //             // }
//                     //             // else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
//                     //             // {
//                     //             //     crmSupportTicketDetails =
//                     //             //     [
//                     //             //         ..crmSupportTicketDetails.AsQueryable().Where(x =>
//                     //             //             x.BusinessType != null && param.matchValue != null && x.MasterBusinessType != null &&
//                     //             //             x.BusinessType.Contains(param.matchValue))
//                     //             //     ];
//                     //             // }
//                     //         }
//                     //
//                     //     if (request.SortOrder.ToLower() == "contactNo".ToLower())
//                     //     {
//                     //         crmSupportTicketDetails=  crmSupportTicketDetails.AsQueryable().OrderByDescending(x => x.ContactNo).ToList();
//                     //     }
//                     //     if (request.SortColumn.ToLower() == "TicketCreateDate".ToLower())
//                     //     {
//                     //         if (request.SortOrder.ToLower() == "ASC".ToLower())
//                     //         {
//                     //             crmSupportTicketDetails=  crmSupportTicketDetails.AsQueryable().OrderByDescending(x => x.TicketCreateDate).ToList();
//                     //         }
//                     //         else
//                     //         {
//                     //             crmSupportTicketDetails = crmSupportTicketDetails.AsQueryable()
//                     //                 .OrderBy(x => x.TicketCreateDate).ToList();
//                     //         }
//                     //
//                     //     }
//                     // }
//
//
//
//                 var result =await crmSupportTicketDetail.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
//                 return  result;
//             }
//         }
//
//         static string GetStringOrDefault(BsonDocument document, string key)
//         {
//             var value = document.GetValue(key);
//             if (value != BsonNull.Value)
//             {
//                 return value.AsString;
//             }
//             else
//             {
//                 return null;
//             }
//
//         }
//     }

// using System.Text.Json;
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
// public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllSupportTicketQueryHandler : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//         private readonly IMemoryCache _cache;
//         private readonly ICacheService _cacheService;
//
//         public AllSupportTicketQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache, ICacheService cacheService)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//             _cache = cache;
//             _cacheService = cacheService;
//         }
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
//         {
//             var crmSupportTicketDetails = new List<CrmSupportTicketDetailDtos>();
//             CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
//             CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//             ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
//             CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//             CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//             var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//             var filters = new List<FilterDefinition<CrmSupportTicketEntity>>();
//
//             if (request.SearchColoum != null)
//             {
//                 var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 var columnToPropertyMap = new Dictionary<string, string>
//                 {
//                     {"global", "contact_no"},
//                     {"contactno", "contact_no"},
//                     {"userticketcode", "user_ticket_code"},
//                     {"ticketcreatedate", "ticket_create_date"}
//                 };
//
//                 if (searchParam != null)
//                 {
//                     foreach (var param in searchParam)
//                     {
//                         if (param.matchColoum != null && columnToPropertyMap.TryGetValue(param.matchColoum.ToLower(), out var propertyName))
//                         {
//                             if (!string.IsNullOrEmpty(param.matchValue))
//                             {
//                                 var filter = filterBuilder.Regex(propertyName, new BsonRegularExpression("^" + param.matchValue, "i"));
//                                 filters.Add(filter);
//
//                                 if (propertyName == "contact_no" && param.matchColoum.Equals("global", StringComparison.OrdinalIgnoreCase))
//                                 {
//                                     filter = filterBuilder.Regex("user_ticket_code", new BsonRegularExpression("^" + param.matchValue, "i"));
//                                     filters.Add(filter);
//                                 }
//                             }
//                         }
//                     }
//                 }
//             }
//
//             List<CrmSupportTicketDetailDto> crmSupportTicketDetail = null;
//             if (filters.Count != 0)
//             {
//                 var pipeline = new BsonDocument[]
//                 {
//                     new BsonDocument("$lookup",
//                         new BsonDocument
//                         {
//                             { "from", "CrmMstContactBook" },
//                             { "localField", "contact_book_id" },
//                             { "foreignField", "contact_book_id" },
//                             { "as", "orgInfo" }
//                         }),
//                     new BsonDocument("$addFields", new BsonDocument
//                     {
//                         { "orgInfoFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$orgInfo", 0 }) }
//                     }),
//                     new BsonDocument("$lookup",
//                         new BsonDocument
//                         {
//                             { "from", "MstSystemUserEntity" },
//                             { "localField", "last_activity_by_id" },
//                             { "foreignField", "user_id" },
//                             { "as", "userInfo" }
//                         }),
//                     new BsonDocument("$addFields", new BsonDocument
//                     {
//                         { "userDetailFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$userInfo", 0 }) }
//                     }),
//                     new BsonDocument("$project", new BsonDocument
//                     {
//                         { "TicketId", "$ticket_id" }, // Assuming _id is mapped to TicketId
//                         { "UserTicketCode", "$user_ticket_code" },
//                         { "TicketLastActivityBy", "$last_activity_by_id" },
//                         { "ContactNo", "$contact_no" },
//                         { "OrganizationName", "$orgInfoFirst.organization_name" },
//                         { "ContactPersonName", new BsonDocument("$ifNull", new BsonArray { "$orgInfoFirst.contact_person_name", "" }) },
//                         { "OrganizationId", "$orgInfoFirst.organization_id" },
//                         { "ContactBookId", "$contact_book_id" },
//                         { "ContactPersonId", "$orgInfoFirst.contact_person_id" },
//                         { "TicketLastActivityReference", "$last_activity_reference_id" },
//                         { "TicketLastActivityType", "$userDetailFirst." },
//                         { "TicketCreateDate", "$ticket_create_date" },
//                         { "TicketLastActivityDate", "$last_activity_date_time" },
//                         { "TicketLastActivityStatus", "$last_activity_status_id" },
//                         { "TicketCurrentWorkingStatus", "$ticket_current_working_status" },
//                         { "ProblemCount", "$problem_count" },
//                         { "LastActivityBy", "$userDetailFirst.first_name" }
//                     }),
//                     new BsonDocument("$skip", (request.PageNumber - 1) * request.PageSize),
//                     new BsonDocument("$limit", request.PageSize)
//                 };
//                 var results = await _applicationDbContext.CrmSupportTicket.Aggregate<BsonDocument>(pipeline).ToListAsync(cancellationToken: cancellationToken);
//                // results.ForEach(doc => Console.WriteLine(doc.ToJson()));
//                 crmSupportTicketDetail = results.Select(x => new CrmSupportTicketDetailDto
//                 {
//                     TicketId = GetStringOrDefault(x, "TicketId"),
//                     UserTicketCode = GetStringOrDefault(x, "UserTicketCode"),
//                     TicketLastActivityType = GetStringOrDefault(x, "TicketLastActivityType"),
//                     TicketLastActivityBy = GetStringOrDefault(x, "TicketLastActivityBy"),
//                     ContactNo = GetStringOrDefault(x, "ContactNo"),
//                     OrganizationName = GetStringOrDefault(x, "OrganizationName"),
//                     ContactPersonName = GetStringOrDefault(x, "ContactPersonName"),
//                     ContactBookId = GetStringOrDefault(x, "ContactBookId"),
//                     TicketCreateDate = GetStringOrDefault(x, "TicketCreateDate"),
//                 }).ToList();
//             }
//
//             var result = await crmSupportTicketDetail.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 1000, cancellationToken);
//             return result;
//         }
//
//         public dynamic GetStringOrDefault(BsonDocument document, string fieldName)
//         {
//             if (document.Contains(fieldName))
//             {
//                 var value = document[fieldName];
//                 if (value.BsonType == BsonType.String)
//                 {
//                     return value.AsString;
//                 }
//                 if (value.BsonType == BsonType.DateTime)
//                 {
//                     return value.ToUniversalTime();
//                 }
//                 else
//                 {
//                     // Log unexpected BsonType for debugging
//                     Console.WriteLine($"Unexpected BsonType: {value.BsonType} for field: {fieldName}");
//                 }
//             }
//             return "ContactPersonName is null";
//         }
//     }
// }
//
// using System.Text.Json;
// using AutoMapper;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Driver;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
// public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllSupportTicketQueryHandler : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//         private readonly IMemoryCache _cache;
//         private readonly ICacheService _cacheService;
//
//         public AllSupportTicketQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache, ICacheService cacheService)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//             _cache = cache;
//             _cacheService = cacheService;
//         }
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
//         {
//             var crmSupportTicketDetails = new List<CrmSupportTicketDetailDto>();
//             var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//             var filters = BuildFilters(request, filterBuilder);
//
//             if (filters.Count > 0)
//             {
//                 var pipeline = BuildPipeline(request, filters);
//                 var results = await _applicationDbContext.CrmSupportTicket.Aggregate<BsonDocument>(pipeline).ToListAsync(cancellationToken);
//
//                 crmSupportTicketDetails = results.Select(x => new CrmSupportTicketDetailDto
//                 {
//                     TicketId = GetStringOrDefault(x, "TicketId"),
//                     UserTicketCode = GetStringOrDefault(x, "UserTicketCode"),
//                     TicketLastActivityType = GetStringOrDefault(x, "TicketLastActivityType"),
//                     TicketLastActivityBy = GetStringOrDefault(x, "LastActivityBy"),
//                     ContactNo = GetStringOrDefault(x, "ContactNo"),
//                     OrganizationName = GetStringOrDefault(x, "OrganizationName"),
//                     ContactPersonName = GetStringOrDefault(x, "ContactPersonName"),
//                     ContactBookId = GetStringOrDefault(x, "ContactBookId"),
//                     TicketCreateDate = GetStringOrDefault(x, "TicketCreateDate"),
//                 }).ToList();
//             }
//
//             return await crmSupportTicketDetails.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 1000, cancellationToken);
//         }
//
//         private List<FilterDefinition<CrmSupportTicketEntity>> BuildFilters(AllSupportTicketQuery request, FilterDefinitionBuilder<CrmSupportTicketEntity> filterBuilder)
//         {
//             var filters = new List<FilterDefinition<CrmSupportTicketEntity>>();
//
//             if (!string.IsNullOrEmpty(request.SearchColoum))
//             {
//                 var searchParams = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 var columnToPropertyMap = new Dictionary<string, string>
//                 {
//                     {"global", "contact_no"},
//                     {"contactno", "contact_no"},
//                     {"userticketcode", "user_ticket_code"},
//                     {"ticketcreatedate", "ticket_create_date"}
//                 };
//
//                 foreach (var param in searchParams ?? new List<TableSearchColoum>())
//                 {
//                     if (param.matchColoum != null && columnToPropertyMap.TryGetValue(param.matchColoum.ToLower(), out var propertyName))
//                     {
//                         if (!string.IsNullOrEmpty(param.matchValue))
//                         {
//                             filters.Add(filterBuilder.Regex(propertyName, new BsonRegularExpression("^" + param.matchValue, "i")));
//
//                             /*if (propertyName == "contact_no" && param.matchColoum.Equals("global", StringComparison.OrdinalIgnoreCase))
//                             {
//                                 filters.Add(filterBuilder.Regex("user_ticket_code", new BsonRegularExpression("^" + param.matchValue, "i")));
//                             }*/
//                         }
//                     }
//                 }
//             }
//
//             return filters;
//         }
//
//         private BsonDocument[] BuildPipeline(AllSupportTicketQuery request, List<FilterDefinition<CrmSupportTicketEntity>> filters)
//         {
//             var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//             return new BsonDocument[]
//             {
//                 new BsonDocument("$match", filterBuilder.Or(filters)),
//                 new BsonDocument("$lookup", new BsonDocument
//                 {
//                     { "from", "CrmMstContactBook" },
//                     { "localField", "contact_book_id" },
//                     { "foreignField", "contact_book_id" },
//                     { "as", "orgInfo" }
//                 }),
//                 new BsonDocument("$addFields", new BsonDocument("orgInfoFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$orgInfo", 0 }))),
//                 new BsonDocument("$lookup", new BsonDocument
//                 {
//                     { "from", "MstSystemUsers" },
//                     { "localField", "last_activity_by_id" },
//                     { "foreignField", "user_id" },
//                     { "as", "userInfo" }
//                 }),
//                 new BsonDocument("$addFields", new BsonDocument("userDetailFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$userInfo", 0 }))),
//                 new BsonDocument("$project", new BsonDocument
//                 {
//                     { "TicketId", "$ticket_id" },
//                     { "UserTicketCode", "$user_ticket_code" },
//                     { "TicketLastActivityBy", "$last_activity_by_id" },
//                     { "ContactNo", "$contact_no" },
//                     { "OrganizationName", "$orgInfoFirst.organization_name" },
//                     { "ContactPersonName", new BsonDocument("$ifNull", new BsonArray { "$orgInfoFirst.contact_person_name", "" }) },
//                     { "OrganizationId", "$orgInfoFirst.organization_id" },
//                     { "ContactBookId", "$contact_book_id" },
//                     { "ContactPersonId", "$orgInfoFirst.contact_person_id" },
//                     { "TicketLastActivityReference", "$last_activity_reference_id" },
//                     { "TicketLastActivityType", new BsonDocument("$ifNull", new BsonArray { "$userDetailFirst.ticket_last_activity_type", "" }) },
//                     { "TicketCreateDate", "$ticket_create_date" },
//                     { "TicketLastActivityDate", "$last_activity_date_time" },
//                     { "TicketLastActivityStatus", "$last_activity_status_id" },
//                     { "TicketCurrentWorkingStatus", "$ticket_current_working_status" },
//                     { "ProblemCount", "$problem_count" },
//                     { "LastActivityBy", new BsonDocument("$ifNull", new BsonArray { "$userDetailFirst.first_name", "" }) }
//                 }),
//                 new BsonDocument("$skip", (request.PageNumber - 1) * request.PageSize),
//                 new BsonDocument("$limit", request.PageSize)
//             };
//         }
//
//         public dynamic GetStringOrDefault(BsonDocument document, string fieldName)
//         {
//             if (document.Contains(fieldName))
//             {
//                 var value = document[fieldName];
//                 return value.BsonType switch
//                 {
//                     BsonType.String => value.AsString,
//                     BsonType.DateTime => value.ToUniversalTime(),
//                     _ => LogUnexpectedBsonType(value.BsonType, fieldName)
//                 };
//             }
//             return "Field is null or not present";
//         }
//
//         private dynamic LogUnexpectedBsonType(BsonType bsonType, string fieldName)
//         {
//             Console.WriteLine($"Unexpected BsonType: {bsonType} for field: {fieldName}");
//             return null;
//         }
//     }
// }
// using System.Text.Json;
// using AutoMapper;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Bson.Serialization;
// using MongoDB.Driver;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
// public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllSupportTicketQueryHandler : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//         private readonly IMemoryCache _cache;
//         private readonly ICacheService _cacheService;
//
//         public AllSupportTicketQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache, ICacheService cacheService)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//             _cache = cache;
//             _cacheService = cacheService;
//         }
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
//         {
//             var crmSupportTicketDetails = new List<CrmSupportTicketDetailDto>();
//
//             var matchConditions = BuildMatchConditions(request);
//
//             // Get the total record count before applying pagination
//             var totalRecords = await GetTotalRecordCount(matchConditions, cancellationToken);
//
//             // Build the pipeline with pagination stages
//             var pipeline = BuildPipeline(request, matchConditions);
//             var results = await _applicationDbContext.CrmSupportTicket.Aggregate<BsonDocument>(pipeline).ToListAsync(cancellationToken);
//
//             crmSupportTicketDetails = results.Select(x => new CrmSupportTicketDetailDto
//             {
//                 TicketId = GetStringOrDefault(x, "TicketId"),
//                 UserTicketCode = GetStringOrDefault(x, "UserTicketCode"),
//                 TicketLastActivityType = GetStringOrDefault(x, "TicketLastActivityType")?.ToString().Replace("_", " "),
//                 TicketLastActivityBy = GetStringOrDefault(x, "TicketLastActivityBy"),
//                 ContactNo = GetStringOrDefault(x, "ContactNo"),
//                 OrganizationName = GetStringOrDefault(x, "OrganizationName"),
//                 ContactPersonName = GetStringOrDefault(x, "ContactPersonName"),
//                 ContactBookId = GetStringOrDefault(x, "ContactBookId"),
//                 TicketCreateDate = GetStringOrDefault(x, "TicketCreateDate"),
//                 TicketLastActivityStatus = GetStringOrDefault(x, "TicketLastActivityStatus")?.ToString().Replace("_", " "),
//                 TicketLastActivityDate = GetStringOrDefault(x, "TicketLastActivityDate"),
//             }).ToList();
//
//             return await crmSupportTicketDetails.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, totalRecords, cancellationToken);
//         }
//
//         private async Task<long> GetTotalRecordCount(BsonDocument matchConditions, CancellationToken cancellationToken)
//         {
//             var countPipeline = new BsonDocument[]
//             {
//                 new BsonDocument("$match", matchConditions),
//                 new BsonDocument("$count", "total")
//             };
//
//             var countResult = await _applicationDbContext.CrmSupportTicket
//                 .Aggregate<BsonDocument>(countPipeline)
//                 .FirstOrDefaultAsync(cancellationToken);
//
//             if (countResult != null && countResult.Contains("total"))
//             {
//                 var totalValue = countResult["total"];
//                 return totalValue.BsonType switch
//                 {
//                     BsonType.Int32 => totalValue.AsInt32,
//                     BsonType.Int64 => totalValue.AsInt64,
//                     _ => 0L
//                 };
//             }
//
//             return 0;
//         }
//
//         private BsonDocument BuildMatchConditions(AllSupportTicketQuery request)
//         {
//             var matchConditions = new BsonDocument();
//
//             if (!string.IsNullOrEmpty(request.SearchColoum))
//             {
//                 var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 var columnToPropertyMap = new Dictionary<string, string>
//                 {
//                     {"global", "contact_no"},
//                     {"contactno", "contact_no"},
//                     {"userticketcode", "user_ticket_code"},
//                     {"ticketcreatedate", "ticket_create_date"}
//                 };
//                 var conditions = new List<BsonDocument>();
//                 if (searchParam != null)
//                 {
//                     foreach (var param in searchParam)
//                     {
//                         if (param.matchColoum != null && columnToPropertyMap.TryGetValue(param.matchColoum.ToLower(), out var propertyName))
//                         {
//                             if (!string.IsNullOrEmpty(param.matchValue))
//                             {
//                                 conditions.Add(new BsonDocument(propertyName, new BsonRegularExpression("^" + param.matchValue, "i")));
//                                 if (propertyName == "contact_no" && param.matchColoum.Equals("global", StringComparison.OrdinalIgnoreCase))
//                                 {
//                                     conditions.Add(new BsonDocument("user_ticket_code", new BsonRegularExpression("^" + param.matchValue, "i")));
//                                 }
//                             }
//                         }
//                     }
//                 }
//                 if (conditions.Count > 0)
//                 {
//                     matchConditions.Add("$or", new BsonArray(conditions));
//                 }
//             }
//
//             return matchConditions;
//         }
//
//      private BsonDocument[] BuildPipeline(AllSupportTicketQuery request,BsonDocument matchConditions)
// {
//     // var matchConditions = new BsonDocument();
//
//     // if (!string.IsNullOrEmpty(request.SearchColoum))
//     // {
//     //     var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//     //     var columnToPropertyMap = new Dictionary<string, string>
//     //     {
//     //         {"global", "contact_no"},
//     //         {"contactno", "contact_no"},
//     //         {"userticketcode", "user_ticket_code"},
//     //         {"ticketcreatedate", "ticket_create_date"}
//     //     };
//     //     var conditions = new List<BsonDocument>();
//     //     if (searchParam != null)
//     //     {
//     //         foreach (var param in searchParam)
//     //         {
//     //             if (param.matchColoum != null && columnToPropertyMap.TryGetValue(param.matchColoum.ToLower(), out var propertyName))
//     //             {
//     //                 if (!string.IsNullOrEmpty(param.matchValue))
//     //                 {
//     //                     conditions.Add(new BsonDocument(propertyName, new BsonRegularExpression("^" + param.matchValue, "i")));
//     //                     if (propertyName == "contact_no" && param.matchColoum.Equals("global", StringComparison.OrdinalIgnoreCase))
//     //                     {
//     //                         conditions.Add(new BsonDocument("user_ticket_code", new BsonRegularExpression("^" + param.matchValue, "i")));
//     //                     }
//     //                 }
//     //             }
//     //         }
//     //     }
//     //     if (conditions.Count > 0)
//     //     {
//     //         matchConditions.Add("$or", new BsonArray(conditions));
//     //     }
//     // }
//
//     // return new BsonDocument[]
//     // {
//     var pipeline = new List<BsonDocument>
//     {
//         new BsonDocument("$match", matchConditions),
//         new BsonDocument("$lookup", new BsonDocument
//         {
//             { "from", "CrmMstContactBook" },
//             { "localField", "contact_book_id" },
//             { "foreignField", "contact_book_id" },
//             { "as", "orgInfo" }
//         }),
//         new BsonDocument("$addFields", new BsonDocument("orgInfoFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$orgInfo", 0 }))),
//         new BsonDocument("$lookup", new BsonDocument
//         {
//             { "from", "MstSystemUsers" },
//             { "localField", "last_activity_by_id" },
//             { "foreignField", "user_id" },
//             { "as", "userInfo" }
//         }),
//         new BsonDocument("$addFields", new BsonDocument("userDetailFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$userInfo", 0 }))),
//         new BsonDocument("$project", new BsonDocument
//         {
//             //{ "TotalRecord", "$count" },
//             { "TicketId", "$ticket_id" }, // Assuming _id is mapped to TicketId
//             { "UserTicketCode", "$user_ticket_code" },
//             { "TicketLastActivityBy", "$userDetailFirst.first_name" },
//             { "ContactNo", "$contact_no" },
//             { "OrganizationName", "$orgInfoFirst.organization_name" },
//             { "ContactPersonName", new BsonDocument("$ifNull", new BsonArray { "$orgInfoFirst.contact_person_name", "" }) },
//             { "OrganizationId", "$orgInfoFirst.organization_id" },
//             { "ContactBookId", "$contact_book_id" },
//             { "ContactPersonId", "$orgInfoFirst.contact_person_id" },
//             { "TicketLastActivityReference", "$last_activity_reference_id" },
//             { "TicketLastActivityType", "$last_activity_type_id" }, // Adjust as needed
//             { "TicketCreateDate", "$ticket_create_date" },
//             { "TicketLastActivityDate", "$last_activity_datetime"} ,
//             { "TicketLastActivityStatus", "$last_activity_status_id" },
//             { "TicketCurrentWorkingStatus", "$ticket_current_working_status" },
//             { "ProblemCount", "$problem_count" },
//             /*{ "LastActivityBy", "$userDetailFirst.first_name" }*/
//         }),
//         new BsonDocument("$skip", (request.PageNumber - 1) * 1),
//         new BsonDocument("$limit", request.PageSize)
//     };
//     if (!string.IsNullOrEmpty(request.SortColumn))
//     {
//         var sortOrder = request.SortOrder?.ToLower() == "desc" ? -1 : 1;
//         pipeline.Insert(pipeline.Count - 2, new BsonDocument("$sort", new BsonDocument(request.SortColumn, sortOrder)));
//     }
//
//     return pipeline.ToArray();
// }
//
//
//         public dynamic GetStringOrDefault(BsonDocument document, string fieldName)
//         {
//             if (document.Contains(fieldName))
//             {
//                 var value = document[fieldName];
//                 return value.BsonType switch
//                 {
//                     BsonType.String => value.AsString,
//                     BsonType.DateTime => value.ToUniversalTime(),
//                    // BsonType.Int32 => value.AsInt32,
//                     _ => LogUnexpectedBsonType(value.BsonType, fieldName)
//                 };
//             }
//             return "Field is null or not present";
//         }
//
//         private dynamic LogUnexpectedBsonType(BsonType bsonType, string fieldName)
//         {
//             Console.WriteLine($"Unexpected BsonType: {bsonType} for field: {fieldName}");
//             return null;
//         }
//     }
// }
// using System.Text.Json;
// using AutoMapper;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Bson.Serialization;
// using MongoDB.Driver;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
// public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllSupportTicketQueryHandler(
//         ICrMDbContext applicationDbContext,
//         IMapper mapper,
//         IMemoryCache cache,
//         ICacheService cacheService)
//         : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly IMapper _mapper = mapper;
//         private readonly IMemoryCache _cache = cache;
//         private readonly ICacheService _cacheService = cacheService;
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
//         {
//             var crmSupportTicketDetails = new List<CrmSupportTicketDetailDto>();
//             var matchConditions = BuildMatchConditions(request);
//             // Get the total record count before applying pagination
//             var totalRecords = await GetTotalRecordCount(matchConditions, cancellationToken);
//             // Build the pipeline with pagination stages
//             var pipeline = BuildPipeline(request, matchConditions);
//             var results = await applicationDbContext.CrmSupportTicket.Aggregate<BsonDocument>(pipeline).ToListAsync(cancellationToken);
//
//             crmSupportTicketDetails = results.Select(x => new CrmSupportTicketDetailDto
//             {
//                 TicketId = GetStringOrDefault(x, "TicketId"),
//                 UserTicketCode = GetStringOrDefault(x, "UserTicketCode"),
//                 TicketLastActivityType = GetStringOrDefault(x, "TicketLastActivityType")?.ToString().Replace("_", " "),
//                 TicketLastActivityBy = GetStringOrDefault(x, "TicketLastActivityBy"),
//                 ContactNo = GetStringOrDefault(x, "ContactNo"),
//                 OrganizationName = GetStringOrDefault(x, "OrganizationName"),
//                 ContactPersonName = GetStringOrDefault(x, "ContactPersonName"),
//                 ContactBookId = GetStringOrDefault(x, "ContactBookId"),
//                 TicketCreateDate = GetStringOrDefault(x, "TicketCreateDate"),
//                 TicketLastActivityStatus = GetStringOrDefault(x, "TicketLastActivityStatus")?.ToString().Replace("_", " "),
//                 TicketLastActivityDate = GetStringOrDefault(x, "TicketLastActivityDate"),
//                 TicketCurrentWorkingStatus = GetStringOrDefault(x, "TicketCurrentWorkingStatus"),
//             }).ToList();
//             return await crmSupportTicketDetails.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, totalRecords, cancellationToken);
//         }
//         private async Task<long> GetTotalRecordCount(BsonDocument matchConditions, CancellationToken cancellationToken)
//         {
//             var countPipeline = new BsonDocument[]
//             {
//                 new BsonDocument("$match", matchConditions),
//                 new BsonDocument("$count", "total")
//             };
//             var countResult = await applicationDbContext.CrmSupportTicket
//                 .Aggregate<BsonDocument>(countPipeline)
//                 .FirstOrDefaultAsync(cancellationToken);
//             if (countResult != null && countResult.Contains("total"))
//             {
//                 var totalValue = countResult["total"];
//                 return totalValue.BsonType switch
//                 {
//                     BsonType.Int32 => totalValue.AsInt32,
//                     BsonType.Int64 => totalValue.AsInt64,
//                     _ => 0L
//                 };
//             }
//             return 0;
//         }
//         private BsonDocument BuildMatchConditions(AllSupportTicketQuery request)
//         {
//             var matchConditions = new BsonDocument();
//             if (!string.IsNullOrEmpty(request.SearchColoum))
//             {
//                 var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 var columnToPropertyMap = new Dictionary<string, string>
//                 {
//                     {"global", "contact_no"},
//                     {"contactno", "contact_no"},
//                     {"userticketcode", "user_ticket_code"},
//                     {"ticketcreatedate", "ticket_create_date"}
//                 };
//                 var conditions = new List<BsonDocument>();
//                 if (searchParam != null)
//                 {
//                     foreach (var param in searchParam)
//                     {
//                         if (param.matchColoum != null && columnToPropertyMap.TryGetValue(param.matchColoum.ToLower(), out var propertyName))
//                         {
//                             if (!string.IsNullOrEmpty(param.matchValue))
//                             {
//                                 conditions.Add(new BsonDocument(propertyName, new BsonRegularExpression("^" + param.matchValue, "i")));
//                                 if (propertyName == "contact_no" && param.matchColoum.Equals("global", StringComparison.OrdinalIgnoreCase))
//                                 {
//                                     conditions.Add(new BsonDocument("user_ticket_code", new BsonRegularExpression("^" + param.matchValue, "i")));
//                                 }
//                             }
//                         }
//                     }
//                 }
//                 if (conditions.Count > 0)
//                 {
//                     matchConditions.Add("$or", new BsonArray(conditions));
//                 }
//             }
//             return matchConditions;
//         }
//         private BsonDocument[] BuildPipeline(AllSupportTicketQuery request, BsonDocument matchConditions)
// {
//     var pipeline = new List<BsonDocument>
//     {
//         new BsonDocument("$match", matchConditions),
//         new BsonDocument("$lookup", new BsonDocument
//         {
//             { "from", "CrmMstContactBook" },
//             { "localField", "contact_book_id" },
//             { "foreignField", "contact_book_id" },
//             { "as", "orgInfo" }
//         }),
//         new BsonDocument("$addFields", new BsonDocument("orgInfoFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$orgInfo", 0 }))),
//         new BsonDocument("$lookup", new BsonDocument
//         {
//             { "from", "MstSystemUsers" },
//             { "localField", "last_activity_by_id" },
//             { "foreignField", "user_id" },
//             { "as", "userInfo" }
//         }),
//         new BsonDocument("$addFields", new BsonDocument("userDetailFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$userInfo", 0 }))),
//         new BsonDocument("$project", new BsonDocument
//         {
//             { "TicketId", "$ticket_id" },
//             { "UserTicketCode", "$user_ticket_code" },
//             { "TicketLastActivityBy", "$userDetailFirst.first_name" },
//             { "ContactNo", "$contact_no" },
//             { "OrganizationName", "$orgInfoFirst.organization_name" },
//             { "ContactPersonName", new BsonDocument("$ifNull", new BsonArray { "$orgInfoFirst.contact_person_name", "" }) },
//             { "OrganizationId", "$orgInfoFirst.organization_id" },
//             { "ContactBookId", "$contact_book_id" },
//             { "ContactPersonId", "$orgInfoFirst.contact_person_id" },
//             { "TicketLastActivityReference", "$last_activity_reference_id" },
//             { "TicketLastActivityType", "$last_activity_type_id" },
//             { "TicketCreateDate", new BsonDocument("$toDate", "$ticket_create_date") },  // Ensure this is a date
//             { "TicketLastActivityDate", new BsonDocument("$toDate", "$last_activity_datetime") },  // Ensure this is a date
//             { "TicketLastActivityStatus", "$last_activity_status_id" },
//             { "TicketCurrentWorkingStatus", "$ticket_current_working_status" },
//             { "ProblemCount", "$problem_count" }
//         }),
//     };
//
//     if (!string.IsNullOrEmpty(request.SortColumn))
//     {
//         var sortOrder = request.SortOrder?.ToLower() == "desc" ? -1 : 1;
//         var sortField = request.SortColumn.ToLower() switch
//         {
//             "ticketid" => "ticket_id",
//             "userticketcode" => "user_ticket_code",
//             "ticketlastactivityby" => "userDetailFirst.first_name",
//             "contactno" => "contact_no",
//             "organizationname" => "orgInfoFirst.organization_name",
//             "contactpersonname" => "orgInfoFirst.contact_person_name",
//             "organizationid" => "orgInfoFirst.organization_id",
//             "contactbookid" => "contact_book_id",
//             "contactpersonid" => "orgInfoFirst.contact_person_id",
//             "ticketlastactivityreference" => "last_activity_reference_id",
//             "ticketlastactivitytype" => "last_activity_type_id",
//             "ticketcreatedate" => "ticket_create_date",
//             "ticketlastactivitydate" => "last_activity_datetime",
//             "ticketlastactivitystatus" => "last_activity_status_id",
//             "ticketcurrentworkingstatus" => "ticket_current_working_status",
//             _ => "ticket_create_date"
//         };
//
//         var sortDocument = new BsonDocument(sortField, sortOrder);
//         pipeline.Add(new BsonDocument("$sort", sortDocument));
//     }
//
//     pipeline.Add(new BsonDocument("$skip", (request.PageNumber - 1) * request.PageSize));
//     pipeline.Add(new BsonDocument("$limit", request.PageSize));
//
//     return pipeline.ToArray();
// }
//
// // private BsonDocument[] BuildPipeline(AllSupportTicketQuery request, BsonDocument matchConditions)
// // {
// //     var pipeline = new List<BsonDocument>
// //     {
// //         new BsonDocument("$match", matchConditions),
// //         new BsonDocument("$lookup", new BsonDocument
// //         {
// //             { "from", "CrmMstContactBook" },
// //             { "localField", "contact_book_id" },
// //             { "foreignField", "contact_book_id" },
// //             { "as", "orgInfo" }
// //         }),
// //         new BsonDocument("$addFields", new BsonDocument("orgInfoFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$orgInfo", 0 }))),
// //         new BsonDocument("$lookup", new BsonDocument
// //         {
// //             { "from", "MstSystemUsers" },
// //             { "localField", "last_activity_by_id" },
// //             { "foreignField", "user_id" },
// //             { "as", "userInfo" }
// //         }),
// //         new BsonDocument("$addFields", new BsonDocument("userDetailFirst", new BsonDocument("$arrayElemAt", new BsonArray { "$userInfo", 0 }))),
// //         new BsonDocument("$project", new BsonDocument
// //         {
// //             { "TicketId", "$ticket_id" },
// //             { "UserTicketCode", "$user_ticket_code" },
// //             { "TicketLastActivityBy", "$userDetailFirst.first_name" },
// //             { "ContactNo", "$contact_no" },
// //             { "OrganizationName", "$orgInfoFirst.organization_name" },
// //             { "ContactPersonName", new BsonDocument("$ifNull", new BsonArray { "$orgInfoFirst.contact_person_name", "" }) },
// //             { "OrganizationId", "$orgInfoFirst.organization_id" },
// //             { "ContactBookId", "$contact_book_id" },
// //             { "ContactPersonId", "$orgInfoFirst.contact_person_id" },
// //             { "TicketLastActivityReference", "$last_activity_reference_id" },
// //             { "TicketLastActivityType", "$last_activity_type_id" },
// //             { "TicketCreateDate", "$ticket_create_date" },
// //             { "TicketLastActivityDate", "$last_activity_datetime" },
// //             { "TicketLastActivityStatus", "$last_activity_status_id" },
// //             { "TicketCurrentWorkingStatus", "$ticket_current_working_status" },
// //             { "ProblemCount", "$problem_count" }
// //         }),
// //
// //     };
// //     if (!string.IsNullOrEmpty(request.SortColumn))
// //     {
// //         var sortOrder = request.SortOrder?.ToLower() == "desc" ? -1 : 1;
// //
// //         // Mapping SortColumn to actual field names (ensure correct case and field name)
// //         var sortField = request.SortColumn.ToLower() switch
// //         {
// //             "ticketid" => "ticket_id",
// //             "userticketcode" => "user_ticket_code",
// //             "ticketlastactivityby" => "userDetailFirst.first_name",
// //             "contactno" => "contact_no",
// //             "organizationname" => "orgInfoFirst.organization_name",
// //             "contactpersonname" => "orgInfoFirst.contact_person_name",
// //             "organizationid" => "orgInfoFirst.organization_id",
// //             "contactbookid" => "contact_book_id",
// //             "contactpersonid" => "orgInfoFirst.contact_person_id",
// //             "ticketlastactivityreference" => "last_activity_reference_id",
// //             "ticketlastactivitytype" => "last_activity_type_id",
// //             "ticketcreatedate" => "ticket_create_date",
// //             "ticketlastactivitydate" => "last_activity_datetime",
// //             "ticketlastactivitystatus" => "last_activity_status_id",
// //             "ticketcurrentworkingstatus" => "ticket_current_working_status",
// //             _ => "ticket_create_date" // Default to the provided SortColumn if not mapped
// //         };
// //
// //         var sortDocument = new BsonDocument(sortField, sortOrder);
// //
// //         // Add the $sort stage before $skip and $limit
// //        // pipeline.Add(new BsonDocument("$sort", sortDocument));
// //     }
// //
// //     pipeline.Add(new BsonDocument("$skip", (request.PageNumber - 1) * request.PageSize));
// //     pipeline.Add(new BsonDocument("$limit", request.PageSize));
// //
// //     return pipeline.ToArray();
// // }
//         public dynamic GetStringOrDefault(BsonDocument document, string fieldName)
//         {
//             if (document.Contains(fieldName))
//             {
//                 var value = document[fieldName];
//                 return value.BsonType switch
//                 {
//                     BsonType.String => value.AsString,
//                     BsonType.DateTime => value.ToUniversalTime(),
//                    // BsonType.Int32 => value.AsInt32,
//                     _ => LogUnexpectedBsonType(value.BsonType, fieldName)
//                 };
//             }
//             return "Field is null or not present";
//         }
//
//         private dynamic LogUnexpectedBsonType(BsonType bsonType, string fieldName)
//         {
//             Console.WriteLine($"Unexpected BsonType: {bsonType} for field: {fieldName}");
//             return null;
//         }
//     }
// }

//
// using System.Text.Json;
// using AutoMapper;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Bson.Serialization;
// using MongoDB.Driver;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using Microsoft.EntityFrameworkCore;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
// public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllSupportTicketQueryHandler(
//         ICrMDbContext applicationDbContext,
//         IMapper mapper,
//         IMemoryCache cache,
//         ICacheService cacheService)
//         : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly IMapper _mapper = mapper;
//         private readonly IMemoryCache _cache = cache;
//         private readonly ICacheService _cacheService = cacheService;
//         private long _count = 0;
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request,
//             CancellationToken cancellationToken)
//         {
//             var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//             var filters = filterBuilder.Empty; // Start with an empty filter
//
//             if (request.SearchColoum != null)
//             {
//                 var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 if (searchParam != null)
//                 {
//                     foreach (var param in searchParam)
//                     {
//                         if (!string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue))
//                         {
//                             var searchColumn = param.matchColoum.ToLower();
//                             var searchValue = param.matchValue;
//
//                             if (searchColumn.Equals("global", StringComparison.CurrentCultureIgnoreCase))
//                             {
//                                 // Combine multiple conditions with 'Or'
//                                 filters = filterBuilder.Or(
//                                     filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//                                     filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                                     filterBuilder.Regex("ContactPersonName", new BsonRegularExpression(searchValue, "i")),
//                                     filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                                     filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//                                     filterBuilder.Regex("LastActivityStatusId", new BsonRegularExpression(searchValue, "i"))
//                                 );
//                             }
//                             else if (searchColumn.Equals("contactNo", StringComparison.CurrentCultureIgnoreCase))
//                             {
//                                 filters = filterBuilder.And(
//                                     filters,
//                                     filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i"))
//                                 );
//                             }
//                             else if (searchColumn.Equals("organizationName", StringComparison.CurrentCultureIgnoreCase))
//                             {
//                                 filters = filterBuilder.And(
//                                     filters,
//                                     filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i"))
//                                 );
//                             }
//                             else if (searchColumn.Equals("userTicketCode", StringComparison.CurrentCultureIgnoreCase))
//                             {
//                                 filters = filterBuilder.And(
//                                     filters,
//                                     filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i"))
//                                 );
//                             }
//                             else if (searchColumn.Equals("ticketLastActivityType", StringComparison.CurrentCultureIgnoreCase))
//                             {
//                                 filters = filterBuilder.And(
//                                     filters,
//                                     filterBuilder.Regex("LastActivityStatusId", new BsonRegularExpression(searchValue, "i"))
//                                 );
//                             }
//                             // Add more conditions as needed
//                         }
//                     }
//                 }
//             }
//
//             // Query for tickets
//             var myTickets = await applicationDbContext.CrmSupportTicket
//                 .Find(filters)
//                 .ToListAsync(cancellationToken);
//
// // Query for contact books
//             var contactBook = await applicationDbContext.CrmMstContactBook
//                 .Find(FilterDefinition<CrmMstContactBookEntity>.Empty)
//                 .ToListAsync(cancellationToken);
//
// // Query for system users
//             var mySystemUser = await applicationDbContext.MstSystemUser
//                 .Find(FilterDefinition<MstSystemUserEntity>.Empty)
//                 .ToListAsync(cancellationToken);
//             var query = from myTicket in myTickets
//                 join contactB in contactBook on myTicket.ContactBookId equals contactB.ContactBookId into contactBooks
//                 from contactG in contactBooks.DefaultIfEmpty()
//                 join mySystemU in mySystemUser on myTicket.LastActivityById equals mySystemU.UserId into mySystemUs
//                 from mySys in mySystemUs.DefaultIfEmpty()
//                 select new CrmSupportTicketDetailDto
//                 {
//                     TicketId = myTicket.TicketId,
//                     UserTicketCode = myTicket.UserTicketCode,
//                     TicketLastActivityType = myTicket.LastActivityTypeId?.ToString().Replace("_", " "),
//                     TicketLastActivityBy = mySys.FirstName,
//                     ContactNo = myTicket.ContactNo,
//                     OrganizationName = contactG != null ? contactG.OrganizationName : "",
//                     ContactPersonName = contactG != null ? contactG.ContactPersonName : "",
//                     // ContactBookId = contactG.ContactBookId,
//                     TicketCreateDate = myTicket.TicketCreateDate,
//                     TicketLastActivityStatus = myTicket.LastActivityStatusId?.ToString().Replace("_", " "),
//                     TicketLastActivityDate = myTicket.LastActivityDateTime,
//                 };
//             // if (request.SearchColoum != null)
//             // {
//             //     var searchParam = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//             //     if (searchParam != null)
//             //     {
//             //         foreach (var param in searchParam)
//             //         {
//             //             if (!string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue))
//             //             {
//             //                 var searchColumn = param.matchColoum.ToLower();
//             //                 var searchValue = param.matchValue;
//             //
//             //                 if (searchColumn.Equals("global", StringComparison.CurrentCultureIgnoreCase))
//             //                 {
//             //                     query = query.Where(x => EF.Functions.Like(x.ContactNo + x.UserTicketCode + x.ContactPersonName, $"%{searchValue}%"));
//             //                 }
//             //                 else if (searchColumn.Equals("contactno", StringComparison.CurrentCultureIgnoreCase))
//             //                 {
//             //                     query = query.Where(x => EF.Functions.Like(x.ContactNo, $"%{searchValue}%"));
//             //                 }
//             //                 // Add more conditions as needed
//             //             }
//             //         }
//             //     }
//             // }
//
//             _count =  query.Count();
//
//             var contact =  query
//                 .Skip((request.PageNumber - 1) * request.PageSize)
//                 .Take(request.PageSize)
//                 .ToList();
//
//             return await contact.AsQueryable()
//                 .PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
//
//
//         }
//     }

//
// using System.Text.Json;
// using System.Text.RegularExpressions;
// using AutoMapper;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Bson.Serialization;
// using MongoDB.Driver;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using Microsoft.EntityFrameworkCore;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
//
// public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllSupportTicketQueryHandler : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//         private readonly IMemoryCache _cache;
//         private readonly ICacheService _cacheService;
//         private long _count = 0;
//
//         public AllSupportTicketQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache,
//             ICacheService cacheService)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//             _cache = cache;
//             _cacheService = cacheService;
//         }
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
// {
//     var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//     var filters = filterBuilder.Empty;
//
//     if (!string.IsNullOrEmpty(request.SearchColoum))
//     {
//         var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//         //var searchParams = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//         if (searchParamsName != null)
//         {
//             // foreach (var searchFilter in from param in searchParamsName where !string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue) let searchColumn = param.matchColoum.ToLower() let searchValue = param.matchValue select searchColumn switch
//             //          {
//             //              "global" => filterBuilder.Or(
//             //                  filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//             //                  filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//             //                  filterBuilder.Regex("ContactPersonName", new BsonRegularExpression(searchValue, "i")),
//             //                  filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//             //                  filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i"))
//             //              ),
//             //              "contactno" => filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//             //              "organizationname" => filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//             //              "userticketcode" => filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//             //              "ticketlastactivitytype" => filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i")),
//             //              "ticketLastActivityBy" => filterBuilder.Regex("LastActivityById", new BsonRegularExpression(searchValue, "i")),
//             //              _ => filters
//             //          })
//             // {
//             //     filters = filterBuilder.And(filters, searchFilter);
//             // }
//             //var solvedStatuses = new[] { request.SearchValue }; // Define the statuses to be excluded
//             var solvedStatuses = request.SearchValue?.Split(',').Select(s => s.Trim()).ToArray();
//             foreach (var searchFilter in from param in searchParamsName
//                      where !string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue)
//                      let searchColumn = param.matchColoum.ToLower()
//                      let searchValue = Regex.Replace(param.matchValue.Trim(), @"[\W_]+", " ") // Trim and remove special characters
//                      select searchColumn switch
//                      {
//                          "global" => filterBuilder.Or(
//                              filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//                              filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                              filterBuilder.Regex("ContactPersonName", new BsonRegularExpression(searchValue, "i")),
//                              filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//                              filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i"))
//                          ),
//                          "contactno" => filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//                          "organizationname" => filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//                          "userticketcode" => filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                          "ticketlastactivitytype" => filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i")),
//                          "ticketlastactivityby" => filterBuilder.Regex("LastActivityById", new BsonRegularExpression(searchValue, "i")),
//                          _ => filters
//                      })
//
// {
//     filters = filterBuilder.And(filters, searchFilter);
// }
//
// if (solvedStatuses != null)
// {
//     filters = filterBuilder.And(filters, filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
// }
// // Add the filter to exclude tickets with "SOLVED" or "CLOSED_BY_ADMIN" in ticketlastactivitytype
//
//         }
//     }
//
//     var ticketProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(ticket => new
//     {
//         ticket.TicketId,
//         ticket.UserTicketCode,
//         ticket.LastActivityTypeId,
//         ticket.LastActivityById,
//         ticket.ContactNo,
//         ticket.ContactBookId,
//         ticket.TicketCreateDate,
//         ticket.LastActivityStatusId,
//         ticket.LastActivityDateTime,
//         ticket.TicketCurrentWorkingStatus
//     });
//
//     var contactBookProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
//     {
//         c.ContactBookId,
//         c.OrganizationName,
//         c.ContactPersonName
//     });
//
//     var systemUserProjection = Builders<MstSystemUserEntity>.Projection.Expression(u => new
//     {
//         u.UserId,
//         u.FirstName
//     });
//
//     var myTickets = await _applicationDbContext.CrmSupportTicket
//         .Find(filters)
//         .Project(ticketProjection)
//         .ToListAsync(cancellationToken);
//
//     var contactBookIds = myTickets.Select(t => t.ContactBookId).Distinct().ToList();
//     var systemUserIds = myTickets.Select(t => t.LastActivityById).Distinct().ToList();
//
//     var contactBookTask = _applicationDbContext.CrmMstContactBook
//         .Find(c => contactBookIds.Contains(c.ContactBookId))
//         .Project(contactBookProjection)
//         .ToListAsync(cancellationToken);
//
//     var systemUserTask = _applicationDbContext.MstSystemUser
//         .Find(u => systemUserIds.Contains(u.UserId))
//         .Project(systemUserProjection)
//         .ToListAsync(cancellationToken);
//
//     await Task.WhenAll(contactBookTask, systemUserTask);
//
//     var contactBook = contactBookTask.Result;
//     var mySystemUser = systemUserTask.Result;
//
//     var query = from myTicket in myTickets
//                 join contactB in contactBook on myTicket.ContactBookId equals contactB.ContactBookId into contactBooks
//                 from contactG in contactBooks.DefaultIfEmpty()
//                 join mySystemU in mySystemUser on myTicket.LastActivityById equals mySystemU.UserId into mySystemUs
//                 from mySys in mySystemUs.DefaultIfEmpty()
//                 select new CrmSupportTicketDetailDto
//                 {
//                     TicketId = myTicket.TicketId,
//                     UserTicketCode = myTicket.UserTicketCode,
//                     TicketLastActivityType = myTicket.LastActivityTypeId?.ToString().Replace("_", " "),
//                     TicketLastActivityBy = mySys?.FirstName,
//                     ContactNo = myTicket.ContactNo,
//                     OrganizationName = contactG?.OrganizationName ?? string.Empty,
//                     ContactPersonName = contactG?.ContactPersonName ?? string.Empty,
//                     TicketCreateDate = myTicket.TicketCreateDate,
//                     TicketLastActivityStatus = myTicket.LastActivityStatusId?.ToString().Replace("_", " "),
//                     TicketLastActivityDate = myTicket.LastActivityDateTime,
//                     TicketCurrentWorkingStatus = myTicket.TicketCurrentWorkingStatus
//                 };
//     if (!string.IsNullOrEmpty(request.SortColumn) && !string.IsNullOrEmpty(request.SortOrder))
//     {
//         query = request.SortColumn.ToLower() switch
//         {
//             "ticketcreatedate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketCreateDate) : query.OrderByDescending(q => q.TicketCreateDate),
//             "ticketlastactivitydate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketLastActivityDate) : query.OrderByDescending(q => q.TicketLastActivityDate),
//             _ => query
//         };
//     }
//     _count = query.Count();
//
//     var pagedResult = query
//         .Skip((request.PageNumber - 1) * request.PageSize)
//         .Take(request.PageSize)
//         .ToList();
//
//     return await pagedResult.AsQueryable()
//         .PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
// }
//
// }
// }


using System.Text.Json;
using System.Text.RegularExpressions;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using Microsoft.EntityFrameworkCore;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;

public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
{
    public string? SearchColoum { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    internal class AllSupportTicketQueryHandler : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
    {
        private readonly ICrMDbContext _applicationDbContext;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ICacheService _cacheService;
        private long _count = 0;

        public AllSupportTicketQueryHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            IMemoryCache cache,
            ICacheService cacheService)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
            _cache = cache;
            _cacheService = cacheService;
        }

        public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
        {
            var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
            var filters = filterBuilder.Empty;

            if (!string.IsNullOrEmpty(request.SearchColoum))
            {
                var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                if (searchParamsName != null)
                {
                    var solvedStatuses = request.SearchValue?.Split(',').Select(s => s.Trim()).ToArray();
                    foreach (var searchFilter in from param in searchParamsName
                                                 where !string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue)
                                                 let searchColumn = param.matchColoum.ToLower()
                                                // let searchValue = Regex.Replace(param.matchValue.Trim(), @"[\W_]+", " ") // Trim and remove special characters
                                                let searchValue = param.matchValue.Trim()
                                                 select searchColumn switch
                                                 {
                                                     "global" => filterBuilder.Or(
                                                         filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
                                                         filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
                                                         filterBuilder.Regex("ContactPersonName", new BsonRegularExpression(searchValue, "i")),
                                                         filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
                                                         filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i"))
                                                     ),
                                                     "contactno" => filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
                                                     "organizationname" => filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
                                                     "userticketcode" => filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
                                                     "ticketlastactivitytype" => filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i")),
                                                     "ticketlastactivityby" => filterBuilder.Regex("LastActivityById", new BsonRegularExpression(searchValue, "i")),
                                                     _ => filters
                                                 })
                    {
                        filters = filterBuilder.And(filters, searchFilter);
                    }

                    if (solvedStatuses != null)
                    {
                        filters = filterBuilder.And(filters, filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
                    }
                }
            }

            var ticketProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(ticket => new
            {
                ticket.TicketId,
                ticket.UserTicketCode,
                ticket.LastActivityTypeId,
                ticket.LastActivityById,
                ticket.ContactNo,
                ticket.ContactBookId,
                ticket.TicketCreateDate,
                ticket.LastActivityStatusId,
                ticket.LastActivityDateTime,
                ticket.TicketCurrentWorkingStatus,
                ticket.WhatsAppMessage
            });

            var contactBookProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
            {
                c.ContactBookId,
                c.OrganizationName,
                c.ContactPersonName
            });

            var systemUserProjection = Builders<MstSystemUserEntity>.Projection.Expression(u => new
            {
                u.UserId,
                u.FirstName
            });

            var myTickets = await _applicationDbContext.CrmSupportTicket
                .Find(filters)
                .Project(ticketProjection)
                .ToListAsync(cancellationToken);

            var contactBookIds = myTickets.Select(t => t.ContactBookId).Distinct().ToList();
            var systemUserIds = myTickets.Select(t => t.LastActivityById).Distinct().ToList();

            var contactBookTask = _applicationDbContext.CrmMstContactBook
                .Find(c => contactBookIds.Contains(c.ContactBookId))
                .Project(contactBookProjection)
                .ToListAsync(cancellationToken);

            var systemUserTask = _applicationDbContext.MstSystemUser
                .Find(u => systemUserIds.Contains(u.UserId))
                .Project(systemUserProjection)
                .ToListAsync(cancellationToken);

            await Task.WhenAll(contactBookTask, systemUserTask);

            var contactBook = contactBookTask.Result;
            var mySystemUser = systemUserTask.Result;

            var query = from myTicket in myTickets
                        join contactB in contactBook on myTicket.ContactBookId equals contactB.ContactBookId into contactBooks
                        from contactG in contactBooks.DefaultIfEmpty()
                        join mySystemU in mySystemUser on myTicket.LastActivityById equals mySystemU.UserId into mySystemUs
                        from mySys in mySystemUs.DefaultIfEmpty()
                        orderby myTicket.LastActivityDateTime descending
                        select new CrmSupportTicketDetailDto
                        {
                            TicketId = myTicket.TicketId,
                            UserTicketCode = myTicket.UserTicketCode,
                            TicketLastActivityType = myTicket.LastActivityTypeId?.ToString().Replace("_", " "),
                            TicketLastActivityBy = mySys?.FirstName,
                            ContactNo = myTicket.ContactNo,
                            OrganizationName = contactG?.OrganizationName ?? string.Empty,
                            ContactPersonName = contactG?.ContactPersonName ?? string.Empty,
                            TicketCreateDate = myTicket.TicketCreateDate,
                            TicketLastActivityStatus = myTicket.LastActivityStatusId?.ToString().Replace("_", " "),
                            TicketLastActivityDate = myTicket.LastActivityDateTime,
                            TicketCurrentWorkingStatus = myTicket.TicketCurrentWorkingStatus,
                            WhatsAppMessage = myTicket?.WhatsAppMessage??""
                        };

            // Apply filtering after the join
            if (!string.IsNullOrEmpty(request.SearchValue))
            {
                if (request.SearchValue != "SOLVED,CLOSED_BY_ADMIN,TICKET_CLOSE,TICKET_SOLVED")
                {
                    query = query.Where(ticket =>
                        ticket.ContactNo.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase) ||
                        ticket.UserTicketCode.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase) ||
                        ticket.OrganizationName.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase) ||
                        ticket.ContactPersonName.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase));
                }
            }

            // Apply Sorting
            if (!string.IsNullOrEmpty(request.SortColumn) && !string.IsNullOrEmpty(request.SortOrder))
            {
                query = request.SortColumn.ToLower() switch
                {
                    // "ticketcreatedate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketCreateDate) : query.OrderByDescending(q => q.TicketCreateDate),
                    // "ticketlastactivitydate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketLastActivityDate) : query.OrderByDescending(q => q.TicketLastActivityDate),
                    "ticketcreatedate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketCreateDate) : query.OrderBy(q => q.TicketCreateDate),
                    "ticketlastactivitydate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketLastActivityDate) : query.OrderBy(q => q.TicketLastActivityDate),
                    _ => query
                };
            }

            _count = query.Count();

            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return await pagedResult.AsQueryable()
                .PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
        }
    }
}
//
// //
// using System.Text.Json;
// using System.Text.RegularExpressions;
// using AutoMapper;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Bson.Serialization;
// using MongoDB.Driver;
// using System.Linq;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll
// {
//     public class AllSupportTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         public string? SearchColoum { get; init; }
//         public string? SearchValue { get; init; }
//         public string? SortColumn { get; init; }
//         public string? SortOrder { get; init; }
//         public string? Fields { get; init; }
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 10;
//     }
//
//     internal class AllSupportTicketQueryHandler : IRequestHandler<AllSupportTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//         private readonly IMemoryCache _cache;
//         private readonly ICacheService _cacheService;
//         private long _count = 0;
//
//         public AllSupportTicketQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache,
//             ICacheService cacheService)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//             _cache = cache;
//             _cacheService = cacheService;
//         }
//
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllSupportTicketQuery request, CancellationToken cancellationToken)
// {
//     var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//     var filters = new List<FilterDefinition<CrmSupportTicketEntity>>();
//
//     // Build search filters
//     if (!string.IsNullOrEmpty(request.SearchColoum))
//     {
//         var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//         if (searchParamsName != null)
//         {
//             foreach (var param in searchParamsName)
//             {
//                 if (!string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue))
//                 {
//                     var searchColumn = param.matchColoum.ToLower();
//                     var searchValue = Regex.Replace(param.matchValue.Trim(), @"[\W_]+", " "); // Trim and remove special characters
//
//                     switch (searchColumn)
//                     {
//                         case "global":
//                             filters.Add(filterBuilder.Or(
//                                 filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//                                 filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                                 filterBuilder.Regex("ContactPersonName", new BsonRegularExpression(searchValue, "i")),
//                                 filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//                                 filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i"))
//                             ));
//                             break;
//                         case "contactno":
//                             filters.Add(filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")));
//                             break;
//                         case "organizationname":
//                             filters.Add(filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")));
//                             break;
//                         case "userticketcode":
//                             filters.Add(filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")));
//                             break;
//                         case "ticketlastactivitytype":
//                             filters.Add(filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i")));
//                             break;
//                         case "ticketlastactivityby":
//                             filters.Add(filterBuilder.Regex("LastActivityById", new BsonRegularExpression(searchValue, "i")));
//                             break;
//                     }
//                 }
//             }
//
//             var solvedStatuses = request.SearchValue?.Split(',').Select(s => s.Trim()).ToArray();
//             if (solvedStatuses != null)
//             {
//                 filters.Add(filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
//             }
//         }
//     }
//
//     var aggregationPipeline = _applicationDbContext.CrmSupportTicket.Aggregate()
//         .Match(filterBuilder.And(filters)) // Apply all the filters
//         .Lookup(
//             "CrmMstContact", // Collection name
//             "contact_id", // Local field as a string
//             "contact_person_id", // Foreign field as a string
//             "ContactDetails" // Output field
//         )
//         .Lookup(
//             "MstSystemUser", // Collection name
//             "LastActivityById", // Local field as a string
//             "UserId", // Foreign field as a string
//             "UserDetails" // Output field
//         )
//         .Unwind("ContactDetails", new AggregateUnwindOptions<CrmSupportTicketDetailDto> { PreserveNullAndEmptyArrays = true })
//         .Unwind("UserDetails", new AggregateUnwindOptions<CrmSupportTicketDetailDto> { PreserveNullAndEmptyArrays = true })
//         .Project(new BsonDocument
//         {
//             { "ticket_id", 1 },
//             { "user_ticket_code", 1 },
//             { "ticket_last_activity_type", 1 },
//             { "ContactDetails.first_name", 1 },
//             { "contact_no", 1 },
//             { "organization_name", 1 },
//             { "contact_person_name", 1 },
//             { "ticket_create_date", 1 },
//             { "TicketLastActivityStatus", 1 },
//             { "TicketLastActivityDate", 1 },
//             { "TicketCurrentWorkingStatus", 1 }
//         })
//         .As<CrmSupportTicketDetailDto>();
//
//     // Apply additional filtering if necessary
//     if (!string.IsNullOrEmpty(request.SearchValue) && request.SearchValue != "SOLVED,CLOSED_BY_ADMIN,TICKET_CLOSE,TICKET_SOLVED")
//     {
//         aggregationPipeline = aggregationPipeline.Match(new BsonDocument
//         {
//             { "$or", new BsonArray
//                 {
//                     new BsonDocument("ContactNo", new BsonRegularExpression(request.SearchValue, "i")),
//                     new BsonDocument("UserTicketCode", new BsonRegularExpression(request.SearchValue, "i")),
//                     new BsonDocument("OrganizationName", new BsonRegularExpression(request.SearchValue, "i")),
//                     new BsonDocument("ContactPersonName", new BsonRegularExpression(request.SearchValue, "i"))
//                 }
//             }
//         });
//     }
//
//     // Apply Sorting
//     if (!string.IsNullOrEmpty(request.SortColumn) && !string.IsNullOrEmpty(request.SortOrder))
//     {
//         var sortField = request.SortColumn.ToLower() switch
//         {
//             "ticketcreatedate" => "ticket_create_date",
//             "ticketlastactivitydate" => "TicketLastActivityDate",
//             _ => null
//         };
//
//         if (sortField != null)
//         {
//             var sortDefinition = request.SortOrder.ToLower() == "asc"
//                 ? Builders<CrmSupportTicketDetailDto>.Sort.Ascending(sortField)
//                 : Builders<CrmSupportTicketDetailDto>.Sort.Descending(sortField);
//
//             aggregationPipeline = aggregationPipeline.Sort(sortDefinition);
//         }
//     }
//
//     var paginatedResult = await aggregationPipeline
//         .Skip((request.PageNumber - 1) * request.PageSize)
//         .Limit(request.PageSize)
//         .ToListAsync(cancellationToken);
//
//     // foreach (var ticket in paginatedResult)
//     // {
//     //     // Accessing the first_name from ContactDetails
//     //     string first_name = ticket.ContactDetails?.first_name;
//     //
//     //     // Use the firstName as needed
//     // }
//     // Counting documents based on the filters
//     var count = await _applicationDbContext.CrmSupportTicket.CountDocumentsAsync(
//         filterBuilder.And(filters),
//         cancellationToken: cancellationToken
//     );
//
//     return await paginatedResult.AsQueryable()
//         .PaginatedListAsync(request.PageNumber, request.PageSize, count, cancellationToken);
// }
//
//     }
// }
