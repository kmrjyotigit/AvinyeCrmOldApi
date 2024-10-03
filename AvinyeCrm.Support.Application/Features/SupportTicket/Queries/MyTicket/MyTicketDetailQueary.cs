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
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyTicket;
//
//
//     public class AllMyTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         public string? FilterReference { get; set; }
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
//             : IRequestHandler<AllMyTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//         {
//              private readonly IMapper _mapper = mapper;
//     private long _count = 0;
//     public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllMyTicketQuery request, CancellationToken cancellationToken)
//     {
//         var contact = await FetchDataFromDb(request, cancellationToken);
//         return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
//     }
//     private async Task<List<CrmSupportTicketDetailDto>> FetchDataFromDb(AllMyTicketQuery request, CancellationToken cancellationToken)
//     {
//          var myTickets = await applicationDbContext.CrmSupportTicketUserMapping
//                 .Find(x => x.TicketExecutiveId == request.FilterReference && x.TicketRowStatus != "DEL")
//                 .ToListAsync(cancellationToken);
//             var tickets = await applicationDbContext.CrmSupportTicket
//                 .Find(Builders<CrmSupportTicketEntity>.Filter.Empty)
//                 .ToListAsync(cancellationToken);
//             var contacts = await applicationDbContext.CrmMstContact
//                 .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//                 .ToListAsync(cancellationToken);
//             var organizations = await applicationDbContext.CrmMstOrganization
//                 .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//                 .ToListAsync(cancellationToken);
//             var query = from myTicket in myTickets
//                 join ticket in tickets on myTicket.TicketId equals ticket.TicketId
//                 join contact in contacts on ticket.ContactPersonId equals contact.ContactId into contactGroup
//                 from contactG in contactGroup.DefaultIfEmpty()
//                 join organization in organizations on ticket.OrganizationId equals organization.OrganizationId into
//                     orgGroup
//                 from orgG in orgGroup.DefaultIfEmpty()
//                 select new CrmSupportTicketDetailDto
//                 {
//                     TicketId = ticket.TicketId,
//                     UserTicketCode = ticket.UserTicketCode,
//                     // //TicketLastActivityBy = x.LastActivityById,
//                      ContactNo = ticket.ContactNo,
//                      OrganizationName =!string.IsNullOrEmpty(orgG.OrganizationName)?orgG.OrganizationName:"",
//                      //ContactPersonName = contactG.FirstName??"",
//                     // OrganizationId = ticket.OrganizationId,
//                     // ContactBookId = ticket.ContactBookId,
//                     // ContactPersonId = ticket.ContactPersonId,
//                     // //TicketLastActivityReference = "",
//                     // TicketLastActivityType = myTicket.TicketCurrentActivity,
//                     // TicketCreateDate = ticket.TicketCreateDate,
//                     // TicketLastActivityDate = myTicket.TicketTransferDatetime,
//                     // TicketLastActivityStatus = myTicket.TicketCurrentStatus
//                 };
//             _count = query.Count();
//             var contactBooks = query
//                 .Skip((request.PageNumber - 1) * request.PageSize)
//                 .Take(request.PageSize)
//                 .ToList();
//         return contactBooks;
//     }
//     private async Task<PaginatedList<CrmSupportTicketDetailDto>> PaginateData(List<CrmSupportTicketDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
//     {
//         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//     }
//         }
//     }

using System.Text.Json;
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using MongoDB.Driver;
// using AutoMapper;
//
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyTicket
// {
//     public class AllMyTicketQuery : IRequest<PaginatedList<CrmMySupportTicketDetailDto>>
//     {
//         public string? FilterReference { get; set; }
//         public string? SearchColumn { get; init; }
//         public string? SearchValue { get; init; }
//         public string? SortColumn { get; init; }
//         public string? SortOrder { get; init; }
//         public string? Fields { get; init; }
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 10;
//
//         internal class AllSupportTicketQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache,
//             ICacheService cacheService)
//             : IRequestHandler<AllMyTicketQuery, PaginatedList<CrmMySupportTicketDetailDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//             private readonly ICacheService _cacheService = cacheService;
//             private long _count = 0;
//
//             public async Task<PaginatedList<CrmMySupportTicketDetailDto>> Handle(AllMyTicketQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 var contact = await FetchDataFromDb(request, cancellationToken);
//                 return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
//             }
//
//             private async Task<List<CrmMySupportTicketDetailDto>> FetchDataFromDb(AllMyTicketQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 var myTickets = await applicationDbContext.CrmSupportTicketUserMapping
//                     .Find(x => x.TicketTransferTo == request.FilterReference && x.TicketRowStatus != "DEL")
//                     .ToListAsync(cancellationToken);
//
//                 var tickets = await applicationDbContext.CrmSupportTicket
//                     .Find(Builders<CrmSupportTicketEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//
//                 var contacts = await applicationDbContext.CrmMstContact
//                     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//
//                 var organizations = await applicationDbContext.CrmMstOrganization
//                     .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//                 var crmUsers = await applicationDbContext.MstSystemUser
//                     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//
//                 var query = from myTicket in myTickets
//                     join ticket in tickets on myTicket.TicketId equals ticket.TicketId
//                     join contact in contacts on ticket.ContactPersonId equals contact.ContactId into contactGroup
//                     from contactG in contactGroup.DefaultIfEmpty()
//                     join organization in organizations on ticket.OrganizationId equals organization.OrganizationId into
//                         orgGroup
//                     from orgG in orgGroup.DefaultIfEmpty()
//                     join crmUser in crmUsers on myTicket.TicketTransferBy equals crmUser.UserId into userGroup
//                     from userG in userGroup.DefaultIfEmpty()
//                     select new CrmMySupportTicketDetailDto
//                     {
//                         TicketId = ticket.TicketId,
//                         UserTicketCode = ticket.UserTicketCode,
//                         ContactNo = ticket.ContactNo,
//                         OrganizationName = orgG != null ? orgG.OrganizationName : "",
//                         ContactPersonName = contactG != null ? contactG.FirstName : "",
//                         OrganizationId = ticket.OrganizationId,
//                         ContactBookId = ticket.ContactBookId,
//                         ContactPersonId = ticket.ContactPersonId,
//                         TicketLastActivityType = myTicket.TicketCurrentActivity.Replace("_", " "),
//                         TicketCreateDate = ticket.TicketCreateDate,
//                         TicketLastActivityDate = myTicket.TicketTransferDatetime,
//                         TicketLastActivityStatus = myTicket.TicketCurrentStatus.Replace("_", " "),
//                         TicketTransferRemarks = myTicket.TicketTransferRemarks,
//                         TicketPriorityStatus = myTicket.TicketPriorityStatus,
//                         TicketTransferDatetime = myTicket.TicketTransferDatetime,
//                         TicketTransferBy = userG != null ? userG.FirstName : "",
//                     };
//
//                  _count = query.Count();
//                  var contactBooks = query
//                      .Skip((request.PageNumber - 1) * request.PageSize)
//                      .Take(request.PageSize)
//                      .ToList();
//
//                  return contactBooks;
//             }
//
//             private async Task<PaginatedList<CrmMySupportTicketDetailDto>> PaginateData(List<CrmMySupportTicketDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
//             {
//                 return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//             }
//         }
//     }
// }
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyTicket;
//
// public class AllMyTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
// {
//     public string?FilterReference { get; set; }
//     public string? SearchColoum { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//
//     internal class AllMyTicketQueryHandler : IRequestHandler<AllMyTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//         private readonly IMemoryCache _cache;
//         private readonly ICacheService _cacheService;
//         private long _count = 0;
//
//         public AllMyTicketQueryHandler(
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
//         public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllMyTicketQuery request, CancellationToken cancellationToken)
//         {
//             var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
//             var filters = filterBuilder.Empty;
//
//             if (!string.IsNullOrEmpty(request.SearchColoum))
//             {
//                 var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                 if (searchParamsName != null)
//                 {
//                     var solvedStatuses = request.SearchValue?.Split(',').Select(s => s.Trim()).ToArray();
//                     foreach (var searchFilter in from param in searchParamsName
//                                                  where !string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue)
//                                                  let searchColumn = param.matchColoum.ToLower()
//                                                 // let searchValue = Regex.Replace(param.matchValue.Trim(), @"[\W_]+", " ") // Trim and remove special characters
//                                                 let searchValue = param.matchValue.Trim()
//                                                  select searchColumn switch
//                                                  {
//                                                      "global" => filterBuilder.Or(
//                                                          filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//                                                          filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                                                          filterBuilder.Regex("ContactPersonName", new BsonRegularExpression(searchValue, "i")),
//                                                          filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//                                                          filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i"))
//                                                      ),
//                                                      "contactno" => filterBuilder.Regex("ContactNo", new BsonRegularExpression(searchValue, "i")),
//                                                      "organizationname" => filterBuilder.Regex("OrganizationName", new BsonRegularExpression(searchValue, "i")),
//                                                      "userticketcode" => filterBuilder.Regex("UserTicketCode", new BsonRegularExpression(searchValue, "i")),
//                                                      "ticketlastactivitytype" => filterBuilder.Regex("LastActivityTypeId", new BsonRegularExpression(searchValue, "i")),
//                                                      "ticketlastactivityby" => filterBuilder.Regex("LastActivityById", new BsonRegularExpression(searchValue, "i")),
//                                                      _ => filters
//                                                  })
//                     {
//                         filters = filterBuilder.And(filters, searchFilter);
//                     }
//
//                     if (solvedStatuses != null)
//                     {
//                         filters = filterBuilder.And(filters, filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
//                     }
//                     filters = filterBuilder.And(filters, filterBuilder.Nin("TicketOwner",request.FilterReference));
//                     //filters = filterBuilder.And(filters, filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
//                 }
//             }
//
//             var ticketProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(ticket => new
//             {
//                 ticket.TicketId,
//                 ticket.UserTicketCode,
//                 ticket.LastActivityTypeId,
//                 ticket.LastActivityById,
//                 ticket.ContactNo,
//                 ticket.ContactBookId,
//                 ticket.TicketCreateDate,
//                 ticket.LastActivityStatusId,
//                 ticket.LastActivityDateTime,
//                 ticket.TicketCurrentWorkingStatus,
//                 ticket.TicketTransferReferenceId
//             });
//
//             var contactBookProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
//             {
//                 c.ContactBookId,
//                 c.OrganizationName,
//                 c.ContactPersonName
//             });
//
//             var systemUserProjection = Builders<MstSystemUserEntity>.Projection.Expression(u => new
//             {
//                 u.UserId,
//                 u.FirstName
//             });
//             var myTicketLogProjection = Builders<CrmSupportTicketUserMappingEntity>.Projection.Expression(u => new
//             {
//                 u.TicketTransferBy,
//                 u.TicketMappingId
//             });
//
//             var myTickets = await _applicationDbContext.CrmSupportTicket
//                 .Find(filters)
//                 .Project(ticketProjection)
//                 .ToListAsync(cancellationToken);
//
//             var contactBookIds = myTickets.Select(t => t.ContactBookId).Distinct().ToList();
//             var systemUserIds = myTickets.Select(t => t.LastActivityById).Distinct().ToList();
//             var ticketLastRefrenceIds = myTickets.Select(t => t.TicketTransferReferenceId).Distinct().ToList();
//
//             var contactBookTask = _applicationDbContext.CrmMstContactBook
//                 .Find(c => contactBookIds.Contains(c.ContactBookId))
//                 .Project(contactBookProjection)
//                 .ToListAsync(cancellationToken);
//
//             var systemUserTask = _applicationDbContext.MstSystemUser
//                 .Find(u => systemUserIds.Contains(u.UserId))
//                 .Project(systemUserProjection)
//                 .ToListAsync(cancellationToken);
//
//             var myTransferLog = _applicationDbContext.CrmSupportTicketUserMapping
//                 .Find(u => ticketLastRefrenceIds.Contains(u.TicketMappingId) && u.TicketRowStatus!="DEL")
//                 .Project(myTicketLogProjection)
//                 .ToListAsync(cancellationToken);
//
//
//             await Task.WhenAll(contactBookTask, systemUserTask);
//
//             var contactBook = contactBookTask.Result;
//             var mySystemUser = systemUserTask.Result;
//
//             var query = from myTicket in myTickets
//                         join contactB in contactBook on myTicket.ContactBookId equals contactB.ContactBookId into contactBooks
//                         from contactG in contactBooks.DefaultIfEmpty()
//                         join myTransferL in myTransferLog on   myTicket.TicketTransferReferenceId equals myTransferL.TicketMappingId
//                         join mySystemU in mySystemUser on   equals mySystemU.UserId into mySystemUs
//                         from mySys in mySystemUs.DefaultIfEmpty()
//                         select new CrmSupportTicketDetailDto
//                         {
//                             TicketId = myTicket.TicketId,
//                             UserTicketCode = myTicket.UserTicketCode,
//                             TicketLastActivityType = myTicket.LastActivityTypeId?.ToString().Replace("_", " "),
//                             TicketLastActivityBy = mySys?.FirstName,
//                             ContactNo = myTicket.ContactNo,
//                             OrganizationName = contactG?.OrganizationName ?? string.Empty,
//                             ContactPersonName = contactG?.ContactPersonName ?? string.Empty,
//                             TicketCreateDate = myTicket.TicketCreateDate,
//                             TicketLastActivityStatus = myTicket.LastActivityStatusId?.ToString().Replace("_", " "),
//                             TicketLastActivityDate = myTicket.LastActivityDateTime,
//                             TicketCurrentWorkingStatus = myTicket.TicketCurrentWorkingStatus
//                         };
//
//             // Apply filtering after the join
//             if (!string.IsNullOrEmpty(request.SearchValue))
//             {
//                 if (request.SearchValue != "SOLVED,CLOSED_BY_ADMIN,TICKET_CLOSE,TICKET_SOLVED")
//                 {
//                     query = query.Where(ticket =>
//                         ticket.ContactNo.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase) ||
//                         ticket.UserTicketCode.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase) ||
//                         ticket.OrganizationName.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase) ||
//                         ticket.ContactPersonName.Contains(request.SearchValue, StringComparison.OrdinalIgnoreCase));
//                 }
//             }
//
//             // Apply Sorting
//             if (!string.IsNullOrEmpty(request.SortColumn) && !string.IsNullOrEmpty(request.SortOrder))
//             {
//                 query = request.SortColumn.ToLower() switch
//                 {
//                     "ticketcreatedate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketCreateDate) : query.OrderByDescending(q => q.TicketCreateDate),
//                     "ticketlastactivitydate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketLastActivityDate) : query.OrderByDescending(q => q.TicketLastActivityDate),
//                     _ => query
//                 };
//             }
//
//             _count = query.Count();
//
//             var pagedResult = query
//                 .Skip((request.PageNumber - 1) * request.PageSize)
//                 .Take(request.PageSize)
//                 .ToList();
//
//             return await pagedResult.AsQueryable()
//                 .PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
//         }
//     }
// }


namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyTicket;

public class AllMyTicketQuery : IRequest<PaginatedList<CrmSupportTicketDetailDto>>
{
    public string? FilterReference { get; set; }
    public string? FilterReference1 { get; set; }
    public string? SearchColoum { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    internal class AllMyTicketQueryHandler : IRequestHandler<AllMyTicketQuery, PaginatedList<CrmSupportTicketDetailDto>>
    {
        private readonly ICrMDbContext _applicationDbContext;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ICacheService _cacheService;
        private long _count = 0;

        public AllMyTicketQueryHandler(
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

        public async Task<PaginatedList<CrmSupportTicketDetailDto>> Handle(AllMyTicketQuery request, CancellationToken cancellationToken)
        {
            var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
            var filters = filterBuilder.Empty;

            // Build search filters
            if (!string.IsNullOrEmpty(request.SearchColoum))
            {
                var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                if (searchParamsName != null)
                {
                    var solvedStatuses = request.SearchValue?.Split(',').Select(s => s.Trim()).ToArray();
                    foreach (var searchFilter in searchParamsName)
                    {
                        var searchColumn = searchFilter.matchColoum.ToLower();
                        var searchValue = searchFilter.matchValue.Trim();

                        var filter = searchColumn switch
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
                            _ => null
                        };

                        if (filter != null)
                        {
                            filters = filterBuilder.And(filters, filter);
                        }
                    }

                    if (solvedStatuses != null)
                    {
                        filters = filterBuilder.And(filters, filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
                    }
                    if (request.FilterReference1 != null)
                    {
                        filters = filterBuilder.And(filters, filterBuilder.Eq("TicketTransferSystemCode", request.FilterReference1));
                    }

                    filters = filterBuilder.And(filters, filterBuilder.Eq("TicketOwner", request.FilterReference));
                }
            }

            // Projections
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
                ticket.TicketTransferReferenceId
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

            var myTicketLogProjection = Builders<CrmSupportTicketUserMappingEntity>.Projection.Expression(u => new
            {
                u.TicketTransferBy,
                u.TicketMappingId,
                u.TicketPriorityStatus
            });

            // Fetching tickets
            var myTickets = await _applicationDbContext.CrmSupportTicket
                .Find(filters)
                .Project(ticketProjection)
                .ToListAsync(cancellationToken);

            // Fetching related data concurrently
            var contactBookIds = myTickets.Select(t => t.ContactBookId).Distinct().ToList();
            var systemUserIds = myTickets.Select(t => t.LastActivityById).Distinct().ToList();
            var ticketLastRefrenceIds = myTickets.Select(t => t.TicketTransferReferenceId).Distinct().ToList();

            var contactBookTask = _applicationDbContext.CrmMstContactBook
                .Find(c => contactBookIds.Contains(c.ContactBookId))
                .Project(contactBookProjection)
                .ToListAsync(cancellationToken);

            var systemUserTask = _applicationDbContext.MstSystemUser
                .Find(u => systemUserIds.Contains(u.UserId))
                .Project(systemUserProjection)
                .ToListAsync(cancellationToken);

            var myTransferLogTask = _applicationDbContext.CrmSupportTicketUserMapping
                .Find(u => ticketLastRefrenceIds.Contains(u.TicketMappingId) && u.TicketRowStatus != "DEL")
                .Project(myTicketLogProjection)
                .ToListAsync(cancellationToken);

            await Task.WhenAll(contactBookTask, systemUserTask, myTransferLogTask);

            var contactBook = contactBookTask.Result;
            var mySystemUser = systemUserTask.Result;
            var myTransferLog = myTransferLogTask.Result;

            // Joining and constructing the DTO
            var query = from myTicket in myTickets
                        join contactB in contactBook on myTicket.ContactBookId equals contactB.ContactBookId into contactBooks
                        from contactG in contactBooks.DefaultIfEmpty()
                        join myTransferL in myTransferLog on myTicket.TicketTransferReferenceId equals myTransferL.TicketMappingId
                        join mySystemU in mySystemUser on myTransferL.TicketTransferBy equals mySystemU.UserId into mySystemUs
                        from mySys in mySystemUs.DefaultIfEmpty()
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
                            TicketLastActivityStatus =myTransferL.TicketPriorityStatus,
                            TicketLastActivityDate = myTicket.LastActivityDateTime,
                            TicketCurrentWorkingStatus = myTicket.TicketCurrentWorkingStatus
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
                    "ticketcreatedate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketCreateDate) : query.OrderByDescending(q => q.TicketCreateDate),
                    "ticketlastactivitydate" => request.SortOrder.ToLower() == "asc" ? query.OrderBy(q => q.TicketLastActivityDate) : query.OrderByDescending(q => q.TicketLastActivityDate),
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
