// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
// public class GetSupportWorkLogQuery : IRequest<PaginatedList<WorkLogDto>>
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
// internal class GetSupportLiveTicketQueryHandler(
//     ICrMDbContext applicationDbContext,
//     IMapper mapper,
//     ICacheService cacheService)
//     : IRequestHandler<GetSupportWorkLogQuery, PaginatedList<WorkLogDto>>
// {
//     private readonly IMapper _mapper = mapper;
//     private long _count = 0;
//     public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportWorkLogQuery request, CancellationToken cancellationToken)
//     {
//         var contact = await FetchDataFromDb(request, cancellationToken);
//         return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
//     }
//     private async Task<List<WorkLogDto>> FetchDataFromDb(GetSupportWorkLogQuery request, CancellationToken cancellationToken)
//     {
//
//         var supportActivityProjection = Builders<CrmActivityEntity>.Projection.Expression(c => new
//         {
//             c.TicketId,
//             c.CreatedBy,
//             c.ContactBookId,
//             c.LastActivityTypeId,
//             c.ActivityRemarks,
//             c.ActivityId,
//             c.SessionId,
//             c.ActivitySourceId,
//             c.CreatedOn,
//         });
//         var supportTicketsProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
//         {
//             c.TicketId,
//             c.UserTicketCode,
//             c.ContactNo,
//             c.ContactBookId,
//             c.ContactPersonId,
//             c.OrganizationId
//         });
//         var workLogsProjection = Builders<UserWorkLogEntity>.Projection.Expression(c => new
//         {
//             c.ActivityStartTime,
//             c.ActivityEndTme,
//             c.TicketId,
//             c.SessionId,
//             c.CreatedBy,
//             c.ActivityType,
//             c.EndTicketActivityTypeId
//         });
//         var userProjection = Builders<MstSystemUserEntity>.Projection.Expression(c => new
//         {
//             c.FirstName,
//             c.UserId,
//         });
//         var contactBooksProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
//         {
//             c.ContactBookId,
//             c.OrganizationName,
//             c.ContactPersonName
//         });
//
//         var supportActivityes = await applicationDbContext.CrmActivity
//             .Find(Builders<CrmActivityEntity>.Filter.Eq(x=>x.ActivitySourceId, "WEB_APP"))
//             .Project(supportActivityProjection)
//            .ToListAsync(cancellationToken);
//         var supportTickets = await applicationDbContext.CrmSupportTicket
//             .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x=>x.TicketId, null))
//             .Project(supportTicketsProjection)
//             .ToListAsync(cancellationToken);
//         var workLogs = await applicationDbContext.UserWorkLog
//             .Find(Builders<UserWorkLogEntity>.Filter.Ne(x=>x.TicketId, null))
//             .Project(workLogsProjection)
//             .ToListAsync(cancellationToken);
//         var mstUsers = await applicationDbContext.MstSystemUser
//             .Find(Builders<MstSystemUserEntity>.Filter.Empty)
//             .Project(userProjection)
//             .ToListAsync(cancellationToken);
//         var contactBooks = await applicationDbContext.CrmMstContactBook
//             .Find(Builders<CrmMstContactBookEntity>.Filter.Empty)
//             .Project(contactBooksProjection)
//             .ToListAsync(cancellationToken);
//         var contacts = await applicationDbContext.CrmMstContact
//             .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//             //.Project(contactBooksProjection)
//             .ToListAsync(cancellationToken);
//         var organizations = await applicationDbContext.CrmMstOrganization
//             .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//             //.Project(contactBooksProjection)
//             .ToListAsync(cancellationToken);
//
// // Perform the join operation between tickets and users
//         // var query = from supportActivity in supportActivityes
//         //     join workLog in workLogs
//         //         on new { supportActivity.TicketId, supportActivity.SessionId,supportActivity.CreatedBy}
//         //         equals new { workLog.TicketId, workLog.SessionId ,workLog.CreatedBy,} into workLogDetail
//         //     //join workLog in workLogs on supportActivity.TicketId equals workLog.TicketId  into workLogDetail
//         //     from _workLog in workLogDetail.DefaultIfEmpty() // Left join
//         //     join mstUser in mstUsers on supportActivity.CreatedBy equals mstUser.UserId into SysUsersDetail
//         //     from SysUser in SysUsersDetail.DefaultIfEmpty()
//         //     join supportTicket in supportTickets on supportActivity.TicketId equals supportTicket.TicketId into
//         //         supportTicketDetail
//         //     from _supportTicket in supportTicketDetail.DefaultIfEmpty()
//         //     join contactBook in contactBooks on supportActivity.ContactBookId equals contactBook.ContactBookId into
//         //         contactBookDetail
//         //     from _contactBooks in contactBookDetail.DefaultIfEmpty()
//         var query = from workLog in workLogs
//             join mstUser in mstUsers on workLog.CreatedBy equals mstUser.UserId into SysUsersDetail
//             from SysUser in SysUsersDetail.DefaultIfEmpty()
//             join supportTicket in supportTickets on workLog.TicketId equals supportTicket.TicketId into
//             supportTicketDetail
//             from _supportTicket in supportTicketDetail.DefaultIfEmpty()
//             join contact in contacts on _supportTicket != null && _supportTicket.ContactPersonId!=""
//                 ? _supportTicket.ContactPersonId
//                 : (string?)null equals contact.ContactId into contactDetail
//             from _contact in contactDetail.DefaultIfEmpty()
//             join organization in organizations on _supportTicket != null && _supportTicket.OrganizationId!=""
//                 ? _supportTicket.ContactPersonId
//                 : (string?)null equals organization.OrganizationId into OrganizationDetail
//             from _organization in OrganizationDetail.DefaultIfEmpty()
//             join supportActivitye in supportActivityes on new{  workLog.TicketId,workLog.SessionId} equals new { supportActivitye.TicketId,supportActivitye.SessionId}
//               into  supportActiviteDetail
//               from supportActivity in supportActiviteDetail.DefaultIfEmpty()
//             select new WorkLogDto
//             {
//                 TicketId = workLog?.TicketId ?? string.Empty,
//                 TicketNo = _supportTicket?.UserTicketCode ?? string.Empty,
//                 ActivityType = workLog != null && workLog.EndTicketActivityTypeId!=""
//                     ? workLog.EndTicketActivityTypeId
//                     : null,
//                 OrganizationName = _organization != null && _organization.OrganizationName != "" ? _organization.OrganizationName : null,
//                ContactPerson = _contact != null && _contact.FirstName != "" ? _contact.FirstName : null,
//                UserName = SysUser?.FirstName ?? string.Empty,
//                 ActivityStartDate = workLog != null && workLog.ActivityStartTime.HasValue
//                     ? TimeZoneInfo.ConvertTimeFromUtc(workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
//                     : null,
//                 ActivityStartTime = workLog != null && workLog.ActivityStartTime.HasValue
//                     ? TimeZoneInfo.ConvertTimeFromUtc(workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
//                     //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
//                     : null,
//                 ActivityEndDate = supportActivity != null && supportActivity.CreatedOn.HasValue
//                     ? TimeZoneInfo.ConvertTimeFromUtc(supportActivity.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
//                     : null,
//                 ActivityEndTime = supportActivity != null && supportActivity.CreatedOn.HasValue
//                     ? TimeZoneInfo.ConvertTimeFromUtc(supportActivity.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
//                     //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
//                     : null,
//                 // ActivityEndDate = workLog != null && workLog.ActivityEndTme.HasValue
//                 //     ? workLog.ActivityEndTme.Value.ToString(@"dd\-MM\-yyyy")
//                 //     : null,
//                 // ActivityEndTime = workLog != null && workLog.ActivityEndTme.HasValue
//                 //     ? workLog.ActivityEndTme.Value.ToString(@"hh\:mm\:ss tt")
//                 //     : null,
//                 CallerNo = _supportTicket != null && _supportTicket.ContactNo != "" ? _supportTicket.ContactNo : null,
//                  Remarks = supportActivity != null && supportActivity.ActivityRemarks != ""
//                     ? supportActivity.ActivityRemarks
//                      : null,
//                  ActivityId = supportActivity?.ActivityId ?? string.Empty,
// // TimeDifference = _workLog != null && _workLog.ActivityStartTime.HasValue && _workLog.ActivityEndTme.HasValue
// //     ? (_workLog.ActivityEndTme.Value - _workLog.ActivityStartTime.Value)
// //     : (TimeSpan?)null,
// //             };
//                 TimeDifference = workLog != null && workLog.ActivityStartTime.HasValue &&
//                                  workLog.ActivityEndTme.HasValue
//                     ? (workLog.ActivityEndTme.Value - workLog.ActivityStartTime.Value).ToString(@"hh\:mm\:ss")
//                     : null, // Calcula
//             };
// // Get the total count of results
//         _count = query.Count();
//
// // Implement pagination
//         var WorkLogDto = query
//             .DistinctBy(x=>x.ActivityId)
//             .Skip((request.PageNumber - 1) * request.PageSize)
//             .Take(request.PageSize)
//             .ToList();
//
// // Return the paginated list
//         return WorkLogDto;
//     }
//     private async Task<PaginatedList<WorkLogDto>> PaginateData(List<WorkLogDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
//     {
//         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//     }
// }
//
//
// using System.Linq.Expressions;
// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using MongoDB.Bson;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
//
// // Request object
// public class GetSupportWorkLogQuery : IRequest<PaginatedList<WorkLogDto>>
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
// // Handler class
// internal class GetSupportWorkLogQueryHandler(
//     ICrMDbContext applicationDbContext,
//     IMapper mapper,
//     ICacheService cacheService)
//     : IRequestHandler<GetSupportWorkLogQuery, PaginatedList<WorkLogDto>>
// {
//     private readonly IMapper _mapper = mapper;
//     private long _count = 0;
//
//     public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportWorkLogQuery request, CancellationToken cancellationToken)
//     {
//         // 1. Check cache for existing data (optional)
//         // var cacheKey = $"GetSupportWorkLogQuery-{request.SearchColumn}-{request.SearchValue}-{request.SortColumn}-{request.SortOrder}-{request.PageNumber}-{request.PageSize}";
//         // var cachedData = await cacheService.GetCacheAsync<List<WorkLogDto>>(cacheKey);
//         //
//         // if (cachedData != null)
//         // {
//         //     return await cachedData.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
//         // }
//
//         // 2. Use aggregation pipeline for efficient data fetching
//         var aggregation = await applicationDbContext.UserWorkLog
//             .Aggregate()
//             .Lookup("CrmActivity", "SessionId", "SessionId", "CrmActivities")
//             .Unwind("CrmActivities")
//             .Lookup("CrmSupportTicket", "CrmActivities.TicketId", "TicketId", "CrmSupportTickets")
//             .Unwind("CrmSupportTickets")
//             .Lookup("MstSystemUser", "CrmActivities.CreatedBy", "UserId", "MstUsers")
//             .Unwind("MstUsers")
//             .Lookup("CrmMstContactBook", "CrmActivities.ContactBookId", "ContactBookId", "ContactBooks")
//             .Unwind("ContactBooks")
//             .Match(BuildMatchFilter(request)) // Use the FilterDefinition here
//             .Project(BuildProjection(request))
//             .ToListAsync(cancellationToken);
//
//         // 3. Prepare WorkLogDto objects
//         var WorkLogDto = aggregation.Select(workLog => new WorkLogDto
//         {
//             TicketId = workLog["TicketId"].AsString,
//             TicketNo = workLog["CrmSupportTickets"]["TicketCode"].AsString,
//             ActivityType = workLog["CrmActivities"]["LastActivityTypeId"].AsString.Replace("_", ""),
//             OrganizationName = workLog["ContactBooks"]?["OrganizationName"]?.AsString ?? string.Empty,
//             ContactPerson = workLog["ContactBooks"]?["ContactPersonName"]?.AsString ?? string.Empty,
//         }).ToList();
//
//         // 4. Store data in cache (optional)
//         // await cacheService.SetCacheAsync(cacheKey, WorkLogDto, TimeSpan.FromMinutes(30));
//
//         // 5. Calculate total count and return paginated result
//         _count = WorkLogDto.Count();
//         return await WorkLogDto.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
//     }
//
//     // Helper method for building the match filter
//     private FilterDefinition<BsonDocument> BuildMatchFilter(GetSupportWorkLogQuery request)
//     {
//         var filterBuilder = Builders<BsonDocument>.Filter;
//         var filter = filterBuilder.Empty;
//
//         if (!string.IsNullOrEmpty(request.SearchColumn) && !string.IsNullOrEmpty(request.SearchValue))
//         {
//             switch (request.SearchColumn)
//             {
//                 case "TicketNo":
//                     filter = filter & filterBuilder.Regex("CrmSupportTickets.TicketCode", new BsonRegularExpression(request.SearchValue, "i"));
//                     break;
//                 // Add other search conditions based on your columns
//             }
//         }
//
//         return filter;
//     }
//
//     // Helper method for building the projection
//     private ProjectionDefinition<BsonDocument> BuildProjection(GetSupportWorkLogQuery request)
//     {
//         var projectionBuilder = Builders<BsonDocument>.Projection;
//         var projection = projectionBuilder.Exclude("_id");
//
//         if (!string.IsNullOrEmpty(request.Fields))
//         {
//             var fields = request.Fields.Split(',');
//             foreach (var field in fields)
//             {
//                 projection = projection.Include(field);
//             }
//         }
//
//         return projection;
//     }
// }



using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.MIS.Support;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
public class GetSupportWorkLogQuery : IRequest<PaginatedList<WorkLogDto>>
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal class GetSupportLiveTicketQueryHandler(
    ICrMDbContext applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<GetSupportWorkLogQuery, PaginatedList<WorkLogDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;
    public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportWorkLogQuery request, CancellationToken cancellationToken)
    {
        var contact = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
    }
    private async Task<List<WorkLogDto>> FetchDataFromDb(GetSupportWorkLogQuery request, CancellationToken cancellationToken)
    {

        var supportActivityProjection = Builders<CrmActivityEntity>.Projection.Expression(c => new
        {
            c.TicketId,
            c.CreatedBy,
            c.ContactBookId,
            c.LastActivityTypeId,
            c.ActivityRemarks,
            c.ActivityId,
            c.SessionId,
            c.ActivitySourceId,
            c.CreatedOn,
        });
        var supportTicketsProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
        {
            c.TicketId,
            c.UserTicketCode,
            c.ContactNo,
            c.ContactBookId,
            c.ContactPersonId,
            c.OrganizationId
        });
        var workLogsProjection = Builders<UserWorkLogEntity>.Projection.Expression(c => new
        {
            c.ActivityStartTime,
            c.ActivityEndTme,
            c.TicketId,
            c.SessionId,
            c.CreatedBy,
            c.ActivityType,
            c.EndTicketActivityTypeId
        });
        var userProjection = Builders<MstSystemUserEntity>.Projection.Expression(c => new
        {
            c.FirstName,
            c.UserId,
        });
        var contactBooksProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
        {
            c.ContactBookId,
            c.OrganizationName,
            c.ContactPersonName
        });

        var supportActivityes = await applicationDbContext.CrmActivity
            .Find(Builders<CrmActivityEntity>.Filter.Eq(x=>x.ActivitySourceId, "WEB_APP"))
            .Project(supportActivityProjection)
           .ToListAsync(cancellationToken);
        var supportTickets = await applicationDbContext.CrmSupportTicket
            .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x=>x.TicketId, null))
            .Project(supportTicketsProjection)
            .ToListAsync(cancellationToken);
        var workLogs = await applicationDbContext.UserWorkLog
            .Find(Builders<UserWorkLogEntity>.Filter.Ne(x=>x.TicketId, null))
            .Project(workLogsProjection)
            .ToListAsync(cancellationToken);
        var mstUsers = await applicationDbContext.MstSystemUser
            .Find(Builders<MstSystemUserEntity>.Filter.Empty)
            .Project(userProjection)
            .ToListAsync(cancellationToken);
        var contactBooks = await applicationDbContext.CrmMstContactBook
            .Find(Builders<CrmMstContactBookEntity>.Filter.Empty)
            .Project(contactBooksProjection)
            .ToListAsync(cancellationToken);
        var contacts = await applicationDbContext.CrmMstContact
            .Find(Builders<CrmMstContactEntity>.Filter.Empty)
            //.Project(contactBooksProjection)
            .ToListAsync(cancellationToken);
        var organizations = await applicationDbContext.CrmMstOrganization
            .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
            //.Project(contactBooksProjection)
            .ToListAsync(cancellationToken);


        var query = from supportActivitye in supportActivityes
            join workLog in workLogs on new {supportActivitye.TicketId,supportActivitye.SessionId} equals  new {workLog.TicketId,workLog.SessionId} into worklogDetail
            from _workLog in worklogDetail.DefaultIfEmpty()
            join mstUser in mstUsers on _workLog.CreatedBy equals mstUser.UserId into SysUsersDetail
            from SysUser in SysUsersDetail.DefaultIfEmpty()
            join supportTicket in supportTickets on _workLog.TicketId equals supportTicket.TicketId into
            supportTicketDetail
            from _supportTicket in supportTicketDetail.DefaultIfEmpty()
            join contact in contacts on _supportTicket != null && _supportTicket.ContactPersonId!=""
                ? _supportTicket.ContactPersonId
                : (string?)null equals contact.ContactId into contactDetail
            from _contact in contactDetail.DefaultIfEmpty()
            join organization in organizations on _supportTicket != null && _supportTicket.OrganizationId!=""
                ? _supportTicket.ContactPersonId
                : (string?)null equals organization.OrganizationId into OrganizationDetail
            from _organization in OrganizationDetail.DefaultIfEmpty()
            // join supportActivitye in supportActivityes on new{  workLog.TicketId,workLog.SessionId} equals new { supportActivitye.TicketId,supportActivitye.SessionId}
            //   into  supportActiviteDetail
            //   from supportActivity in supportActiviteDetail.DefaultIfEmpty()
            select new WorkLogDto
            {
                TicketId = _workLog?.TicketId ?? string.Empty,
                TicketNo = _supportTicket?.UserTicketCode ?? string.Empty,
                ActivityType = supportActivitye != null && supportActivitye.LastActivityTypeId!=""
                    ? supportActivitye.LastActivityTypeId
                    : null,
                OrganizationName = _organization != null && _organization.OrganizationName != "" ? _organization.OrganizationName : null,
               ContactPerson = _contact != null && _contact.FirstName != "" ? _contact.FirstName : null,
               UserName = SysUser?.FirstName ?? string.Empty,
                ActivityStartDate = _workLog != null && _workLog.ActivityStartTime.HasValue
                    ? TimeZoneInfo.ConvertTimeFromUtc(_workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
                    : null,
                ActivityStartTime = _workLog != null && _workLog.ActivityStartTime.HasValue
                    ? TimeZoneInfo.ConvertTimeFromUtc(_workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
                    //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
                    : null,
                ActivityEndDate = supportActivitye != null && supportActivitye.CreatedOn.HasValue
                    ? TimeZoneInfo.ConvertTimeFromUtc(supportActivitye.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
                    : null,
                ActivityEndTime = supportActivitye != null && supportActivitye.CreatedOn.HasValue
                    ? TimeZoneInfo.ConvertTimeFromUtc(supportActivitye.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
                    //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
                    : null,
                // ActivityEndDate = workLog != null && workLog.ActivityEndTme.HasValue
                //     ? workLog.ActivityEndTme.Value.ToString(@"dd\-MM\-yyyy")
                //     : null,
                // ActivityEndTime = workLog != null && workLog.ActivityEndTme.HasValue
                //     ? workLog.ActivityEndTme.Value.ToString(@"hh\:mm\:ss tt")
                //     : null,
                CallerNo = _supportTicket != null && _supportTicket.ContactNo != "" ? _supportTicket.ContactNo : null,
                 Remarks = supportActivitye != null && supportActivitye.ActivityRemarks != ""
                    ? supportActivitye.ActivityRemarks
                     : null,
                 ActivityId = supportActivitye?.ActivityId ?? string.Empty,
// TimeDifference = _workLog != null && _workLog.ActivityStartTime.HasValue && _workLog.ActivityEndTme.HasValue
//     ? (_workLog.ActivityEndTme.Value - _workLog.ActivityStartTime.Value)
//     : (TimeSpan?)null,
//             };
                TimeDifference = _workLog != null && _workLog.ActivityStartTime.HasValue &&
                                 _workLog.ActivityEndTme.HasValue
                    ? (_workLog.ActivityStartTime.Value-supportActivitye.CreatedOn.Value ).ToString(@"hh\:mm\:ss")
                    : null, // Calcula
            };
// Get the total count of results
        _count = query.Count();

// Implement pagination
        var WorkLogDto = query
            .DistinctBy(x=>x.ActivityId)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

// Return the paginated list
        return WorkLogDto;
    }
    private async Task<PaginatedList<WorkLogDto>> PaginateData(List<WorkLogDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
