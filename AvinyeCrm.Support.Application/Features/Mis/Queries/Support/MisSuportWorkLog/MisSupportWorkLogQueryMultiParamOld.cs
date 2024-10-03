// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Shared.Extensions;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Shared.Models;
// // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // using AvinyeCrm.Support.Domain.Entity.Contact;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MediatR;
// // using MongoDB.Driver;
// //
// // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
// // public class GetSupportUserWorkLogQuery : IRequest<PaginatedList<WorkLogDto>>
// // {
// //     public string? SearchColumn { get; init; }
// //     public string? SearchValue { get; init; }
// //     public string? SortColumn { get; init; }
// //     public string? SortOrder { get; init; }
// //     public string? Fields { get; init; }
// //     public int PageNumber { get; init; } = 1;
// //     public int PageSize { get; init; } = 10;
// // }
// //
// // internal class GetSupportLiveTicketQueryHandler(
// //     ICrMDbContext applicationDbContext,
// //     IMapper mapper,
// //     ICacheService cacheService)
// //     : IRequestHandler<GetSupportUserWorkLogQuery, PaginatedList<WorkLogDto>>
// // {
// //     private readonly IMapper _mapper = mapper;
// //     private long _count = 0;
// //     public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //         var contact = await FetchDataFromDb(request, cancellationToken);
// //         return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
// //     }
// //     private async Task<List<WorkLogDto>> FetchDataFromDb(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //
// //         var supportActivityProjection = Builders<CrmActivityEntity>.Projection.Expression(c => new
// //         {
// //             c.TicketId,
// //             c.CreatedBy,
// //             c.ContactBookId,
// //             c.LastActivityTypeId,
// //             c.ActivityRemarks,
// //             c.ActivityId,
// //             c.SessionId,
// //             c.ActivitySourceId,
// //             c.CreatedOn,
// //         });
// //         var supportTicketsProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// //         {
// //             c.TicketId,
// //             c.UserTicketCode,
// //             c.ContactNo,
// //             c.ContactBookId,
// //             c.ContactPersonId,
// //             c.OrganizationId
// //         });
// //         var workLogsProjection = Builders<UserWorkLogEntity>.Projection.Expression(c => new
// //         {
// //             c.ActivityStartTime,
// //             c.ActivityEndTme,
// //             c.TicketId,
// //             c.SessionId,
// //             c.CreatedBy,
// //             c.ActivityType,
// //             c.EndTicketActivityTypeId
// //         });
// //         var userProjection = Builders<MstSystemUserEntity>.Projection.Expression(c => new
// //         {
// //             c.FirstName,
// //             c.UserId,
// //         });
// //         var contactBooksProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
// //         {
// //             c.ContactBookId,
// //             c.OrganizationName,
// //             c.ContactPersonName
// //         });
// //
// //         var supportActivityes = await applicationDbContext.CrmActivity
// //             .Find(Builders<CrmActivityEntity>.Filter.Eq(x=>x.ActivitySourceId, "WEB_APP"))
// //             .Project(supportActivityProjection)
// //            .ToListAsync(cancellationToken);
// //         var supportTickets = await applicationDbContext.CrmSupportTicket
// //             .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x=>x.TicketId, null))
// //             .Project(supportTicketsProjection)
// //             .ToListAsync(cancellationToken);
// //         var workLogs = await applicationDbContext.UserWorkLog
// //             .Find(Builders<UserWorkLogEntity>.Filter.Ne(x=>x.TicketId, null))
// //             .Project(workLogsProjection)
// //             .ToListAsync(cancellationToken);
// //         var mstUsers = await applicationDbContext.MstSystemUser
// //             .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// //             .Project(userProjection)
// //             .ToListAsync(cancellationToken);
// //         var contactBooks = await applicationDbContext.CrmMstContactBook
// //             .Find(Builders<CrmMstContactBookEntity>.Filter.Empty)
// //             .Project(contactBooksProjection)
// //             .ToListAsync(cancellationToken);
// //         var contacts = await applicationDbContext.CrmMstContact
// //             .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// //             //.Project(contactBooksProjection)
// //             .ToListAsync(cancellationToken);
// //         var organizations = await applicationDbContext.CrmMstOrganization
// //             .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// //             //.Project(contactBooksProjection)
// //             .ToListAsync(cancellationToken);
// //
// // // Perform the join operation between tickets and users
// //         // var query = from supportActivity in supportActivityes
// //         //     join workLog in workLogs
// //         //         on new { supportActivity.TicketId, supportActivity.SessionId,supportActivity.CreatedBy}
// //         //         equals new { workLog.TicketId, workLog.SessionId ,workLog.CreatedBy,} into workLogDetail
// //         //     //join workLog in workLogs on supportActivity.TicketId equals workLog.TicketId  into workLogDetail
// //         //     from _workLog in workLogDetail.DefaultIfEmpty() // Left join
// //         //     join mstUser in mstUsers on supportActivity.CreatedBy equals mstUser.UserId into SysUsersDetail
// //         //     from SysUser in SysUsersDetail.DefaultIfEmpty()
// //         //     join supportTicket in supportTickets on supportActivity.TicketId equals supportTicket.TicketId into
// //         //         supportTicketDetail
// //         //     from _supportTicket in supportTicketDetail.DefaultIfEmpty()
// //         //     join contactBook in contactBooks on supportActivity.ContactBookId equals contactBook.ContactBookId into
// //         //         contactBookDetail
// //         //     from _contactBooks in contactBookDetail.DefaultIfEmpty()
// //         var query = from workLog in workLogs
// //             join mstUser in mstUsers on workLog.CreatedBy equals mstUser.UserId into SysUsersDetail
// //             from SysUser in SysUsersDetail.DefaultIfEmpty()
// //             join supportTicket in supportTickets on workLog.TicketId equals supportTicket.TicketId into
// //             supportTicketDetail
// //             from _supportTicket in supportTicketDetail.DefaultIfEmpty()
// //             join contact in contacts on _supportTicket != null && _supportTicket.ContactPersonId!=""
// //                 ? _supportTicket.ContactPersonId
// //                 : (string?)null equals contact.ContactId into contactDetail
// //             from _contact in contactDetail.DefaultIfEmpty()
// //             join organization in organizations on _supportTicket != null && _supportTicket.OrganizationId!=""
// //                 ? _supportTicket.ContactPersonId
// //                 : (string?)null equals organization.OrganizationId into OrganizationDetail
// //             from _organization in OrganizationDetail.DefaultIfEmpty()
// //             join supportActivitye in supportActivityes on new{  workLog.TicketId,workLog.SessionId} equals new { supportActivitye.TicketId,supportActivitye.SessionId}
// //               into  supportActiviteDetail
// //               from supportActivity in supportActiviteDetail.DefaultIfEmpty()
// //             select new WorkLogDto
// //             {
// //                 TicketId = workLog?.TicketId ?? string.Empty,
// //                 TicketNo = _supportTicket?.UserTicketCode ?? string.Empty,
// //                 ActivityType = workLog != null && workLog.EndTicketActivityTypeId!=""
// //                     ? workLog.EndTicketActivityTypeId
// //                     : null,
// //                 OrganizationName = _organization != null && _organization.OrganizationName != "" ? _organization.OrganizationName : null,
// //                ContactPerson = _contact != null && _contact.FirstName != "" ? _contact.FirstName : null,
// //                UserName = SysUser?.FirstName ?? string.Empty,
// //                 ActivityStartDate = workLog != null && workLog.ActivityStartTime.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
// //                     : null,
// //                 ActivityStartTime = workLog != null && workLog.ActivityStartTime.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
// //                     //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
// //                     : null,
// //                 ActivityEndDate = supportActivity != null && supportActivity.CreatedOn.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(supportActivity.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
// //                     : null,
// //                 ActivityEndTime = supportActivity != null && supportActivity.CreatedOn.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(supportActivity.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
// //                     //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
// //                     : null,
// //                 // ActivityEndDate = workLog != null && workLog.ActivityEndTme.HasValue
// //                 //     ? workLog.ActivityEndTme.Value.ToString(@"dd\-MM\-yyyy")
// //                 //     : null,
// //                 // ActivityEndTime = workLog != null && workLog.ActivityEndTme.HasValue
// //                 //     ? workLog.ActivityEndTme.Value.ToString(@"hh\:mm\:ss tt")
// //                 //     : null,
// //                 CallerNo = _supportTicket != null && _supportTicket.ContactNo != "" ? _supportTicket.ContactNo : null,
// //                  Remarks = supportActivity != null && supportActivity.ActivityRemarks != ""
// //                     ? supportActivity.ActivityRemarks
// //                      : null,
// //                  ActivityId = supportActivity?.ActivityId ?? string.Empty,
// // // TimeDifference = _workLog != null && _workLog.ActivityStartTime.HasValue && _workLog.ActivityEndTme.HasValue
// // //     ? (_workLog.ActivityEndTme.Value - _workLog.ActivityStartTime.Value)
// // //     : (TimeSpan?)null,
// // //             };
// //                 TimeDifference = workLog != null && workLog.ActivityStartTime.HasValue &&
// //                                  workLog.ActivityEndTme.HasValue
// //                     ? (workLog.ActivityEndTme.Value - workLog.ActivityStartTime.Value).ToString(@"hh\:mm\:ss")
// //                     : null, // Calcula
// //             };
// // // Get the total count of results
// //         _count = query.Count();
// //
// // // Implement pagination
// //         var WorkLogDto = query
// //             .DistinctBy(x=>x.ActivityId)
// //             .Skip((request.PageNumber - 1) * request.PageSize)
// //             .Take(request.PageSize)
// //             .ToList();
// //
// // // Return the paginated list
// //         return WorkLogDto;
// //     }
// //     private async Task<PaginatedList<WorkLogDto>> PaginateData(List<WorkLogDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
// //     {
// //         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
// //     }
// // }
//
// //
// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Shared.Extensions;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Shared.Models;
// // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // using AvinyeCrm.Support.Domain.Entity.Contact;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MediatR;
// // using MongoDB.Driver;
// //
// // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
// // public class GetSupportUserWorkLogQuery : IRequest<PaginatedList<WorkLogDto>>
// // {
// //     public string? SearchColumn { get; init; }
// //     public string? SearchValue { get; init; }
// //     public string? SortColumn { get; init; }
// //     public string? SortOrder { get; init; }
// //     public string? Fields { get; init; }
// //     public int PageNumber { get; init; } = 1;
// //     public int PageSize { get; init; } = 10;
// // }
// // internal class GetSupportLiveTicketQueryHandler(
// //     ICrMDbContext applicationDbContext,
// //     IMapper mapper,
// //     ICacheService cacheService)
// //     : IRequestHandler<GetSupportUserWorkLogQuery, PaginatedList<WorkLogDto>>
// // {
// //     private readonly IMapper _mapper = mapper;
// //     private long _count = 0;
// //
// //     public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //         var workLogs = await FetchDataFromDb(request, cancellationToken);
// //         return await PaginateData(workLogs, request.PageNumber, request.PageSize, cancellationToken);
// //     }
// //
// //     private async Task<List<WorkLogDto>> FetchDataFromDb(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //                  var supportActivityProjection = Builders<CrmActivityEntity>.Projection.Expression(c => new
// //          {
// //              c.TicketId,
// //              c.CreatedBy,
// //              c.ContactBookId,
// //              c.LastActivityTypeId,
// //              c.ActivityRemarks,
// //              c.ActivityId,
// //              c.SessionId,
// //              c.ActivitySourceId,
// //              c.CreatedOn,
// //          });
// //          var supportTicketsProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// //          {
// //              c.TicketId,
// //              c.UserTicketCode,
// //              c.ContactNo,
// //              c.ContactBookId,
// //              c.ContactPersonId,
// //              c.OrganizationId
// //          });
// //          var workLogsProjection = Builders<UserWorkLogEntity>.Projection.Expression(c => new
// //          {
// //              c.ActivityStartTime,
// //              c.ActivityEndTme,
// //              c.TicketId,
// //              c.SessionId,
// //              c.CreatedBy,
// //              c.ActivityType,
// //              c.EndTicketActivityTypeId
// //          });
// //          var userProjection = Builders<MstSystemUserEntity>.Projection.Expression(c => new
// //          {
// //              c.FirstName,
// //              c.UserId,
// //          });
// //          var contactBooksProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
// //          {
// //              c.ContactBookId,
// //              c.OrganizationName,
// //              c.ContactPersonName
// //          });
// //          var userWorkLogsProjection = Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// //          {
// //              c.ContactBookId,
// //              c.OrganizationId,
// //              c.ContactPersonId,
// //              c.UserId,
// //              c.TicketId,
// //              c.ActivityDetail,
// //              c.WorkActivityStartDateTime,
// //              c.WorkActivityEndDateTime,
// //          });
// //         // Execute async database calls in parallel
// //         var userWorkLogsTask = applicationDbContext.UserTicketWorkLogActivity
// //             .Find(Builders<UserTicketWorkLogActivity>.Filter.Empty)
// //             .Project(userWorkLogsProjection)
// //             .ToListAsync(cancellationToken);
// //
// //         var supportActivitiesTask = applicationDbContext.CrmActivity
// //             .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// //             .Project(supportActivityProjection)
// //             .ToListAsync(cancellationToken);
// //
// //         var supportTicketsTask = applicationDbContext.CrmSupportTicket
// //             .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x => x.TicketId, null))
// //             .Project(supportTicketsProjection)
// //             .ToListAsync(cancellationToken);
// //
// //         var workLogsTask = applicationDbContext.UserWorkLog
// //             .Find(Builders<UserWorkLogEntity>.Filter.Ne(x => x.TicketId, null))
// //             .Project(workLogsProjection)
// //             .ToListAsync(cancellationToken);
// //
// //         var mstUsersTask = applicationDbContext.MstSystemUser
// //             .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// //             .Project(userProjection)
// //             .ToListAsync(cancellationToken);
// //
// //         var contactsTask = applicationDbContext.CrmMstContact
// //             .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// //             .ToListAsync(cancellationToken);
// //
// //         var organizationsTask = applicationDbContext.CrmMstOrganization
// //             .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// //             .ToListAsync(cancellationToken);
// //
// //         await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, workLogsTask, mstUsersTask, contactsTask, organizationsTask);
// //
// //         // Retrieving results
// //         var userWorkLogs = userWorkLogsTask.Result;
// //         var supportActivities = supportActivitiesTask.Result;
// //         var supportTickets = supportTicketsTask.Result;
// //         var workLogs = workLogsTask.Result;
// //         var mstUsers = mstUsersTask.Result;
// //         var contacts = contactsTask.Result;
// //         var organizations = organizationsTask.Result;
// //
// //         // Joining the data in memory
// //         var query = from userWorkLog in userWorkLogs
// //                     join sysUser in mstUsers on userWorkLog.UserId equals sysUser.UserId into SysUsersDetail
// //                     from sysUser in SysUsersDetail.DefaultIfEmpty()
// //                     join supportTicket in supportTickets on userWorkLog.TicketId equals supportTicket.TicketId into supportTicketDetail
// //                     from supportTicket in supportTicketDetail.DefaultIfEmpty()
// //                     join contact in contacts on supportTicket?.ContactPersonId equals contact.ContactId into contactDetail
// //                     from contact in contactDetail.DefaultIfEmpty()
// //                     join organization in organizations on supportTicket?.OrganizationId equals organization.OrganizationId into OrganizationDetail
// //                     from organization in OrganizationDetail.DefaultIfEmpty()
// //                     join supportActivity in supportActivities on new { userWorkLog.TicketId, userWorkLog.ActivityDetail[0].ActivityActivityId } equals new { supportActivity.TicketId, supportActivity.ActivityId } into supportActiviteDetail
// //                     from supportActivity in supportActiviteDetail.DefaultIfEmpty()
// //                     select new WorkLogDto
// //                     {
// //                         TicketId = userWorkLog?.TicketId ?? string.Empty,
// //                         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// //                         ActivityType = !string.IsNullOrEmpty(supportActivity?.LastActivityTypeId) ? supportActivity.LastActivityTypeId : null,
// //                         OrganizationName = !string.IsNullOrEmpty(organization?.OrganizationName) ? organization.OrganizationName : null,
// //                         ContactPerson = !string.IsNullOrEmpty(contact?.FirstName) ? contact.FirstName : null,
// //                         UserName = sysUser?.FirstName ?? string.Empty,
// //                         ActivityStartDate = userWorkLog?.WorkActivityStartDateTime.HasValue == true
// //                             ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("dd-MM-yyyy")
// //                             : null,
// //                         ActivityStartTime = userWorkLog?.WorkActivityStartDateTime.HasValue == true
// //                             ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("hh:mm:ss tt")
// //                             : null,
// //                         ActivityEndDate = userWorkLog?.WorkActivityEndDateTime.HasValue == true
// //                             ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("dd-MM-yyyy")
// //                             : null,
// //                         ActivityEndTime = userWorkLog?.WorkActivityEndDateTime.HasValue == true
// //                             ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString("hh:mm:ss tt")
// //                             : null,
// //                         CallerNo = !string.IsNullOrEmpty(supportTicket?.ContactNo) ? supportTicket.ContactNo : null,
// //                         Remarks = !string.IsNullOrEmpty(supportActivity?.ActivityRemarks) ? supportActivity.ActivityRemarks : null,
// //                         ActivityId = supportActivity?.ActivityId ?? string.Empty,
// //                         TimeDifference = userWorkLog?.WorkActivityStartDateTime.HasValue == true && userWorkLog?.WorkActivityEndDateTime.HasValue == true
// //                             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// //                             : null
// //                     };
// //
// //         // Get the total count of results
// //         _count = query.Count();
// //
// //         // Implement pagination
// //         var workLogDtos = query
// //             .DistinctBy(x => x.ActivityId)
// //             .Skip((request.PageNumber - 1) * request.PageSize)
// //             .Take(request.PageSize)
// //             .ToList();
// //
// //         return workLogDtos;
// //     }
// //
// //     private async Task<PaginatedList<WorkLogDto>> PaginateData(List<WorkLogDto> workLogs, int pageNumber, int pageSize, CancellationToken cancellationToken)
// //     {
// //         return await workLogs.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
// //     }
// // }
//
//
//
//
// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Shared.Extensions;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Shared.Models;
// // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // using AvinyeCrm.Support.Domain.Entity.Contact;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MediatR;
// // using MongoDB.Driver;
// // using System.Linq;
// // using System.Threading;
// // using System.Threading.Tasks;
// //
// // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog
// // {
// //     public class GetSupportUserWorkLogQuery : IRequest<UserWorkLogDetailDto>
// //     {
// //         public int PageNumber { get; init; } = 1;
// //         public int PageSize { get; init; } = 10;
// //         public string? UserId { get; set; }
// //     }
// //
// //   internal class GetSupportLiveTicketQueryHandler : IRequestHandler<GetSupportUserWorkLogQuery, UserWorkLogDetailDto>
// //  {
// //      private readonly ICrMDbContext _applicationDbContext;
// //      private readonly IMapper _mapper;
// //      private long _count = 0;
// //
// //      public GetSupportLiveTicketQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// //      {
// //          _applicationDbContext = applicationDbContext;
// //          _mapper = mapper;
// //      }
// //
// //       public async Task<UserWorkLogDetailDto> Handle(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //       {
// // // Define the Indian Standard Time (IST) timezone
// // var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //
// // // Get the current date and time in IST
// // var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
// // var currentDateIST = nowIST.Date; // Get the current date in IST
// //
// // // Define the start and end of the current day in IST
// // var startOfDayIST = new DateTime(
// //     currentDateIST.Year,
// //     currentDateIST.Month,
// //     currentDateIST.Day,
// //     0, 0, 0,
// //     DateTimeKind.Unspecified // Use Unspecified for initial creation
// // );
// // var endOfDayIST = startOfDayIST.AddDays(1);
// //
// // // Convert IST start and end of day to UTC for MongoDB queries
// // var startOfDayUTC = TimeZoneInfo.ConvertTimeToUtc(startOfDayIST, istTimeZone);
// // var endOfDayUTC = TimeZoneInfo.ConvertTimeToUtc(endOfDayIST, istTimeZone);
// //
// // // Build the filter for UserTicketWorkLogActivity
// // var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
// //              filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
// //
// // if (request.UserId != null)
// // {
// //     filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
// // }
// //
// // var userWorkLogsTask = _applicationDbContext.UserTicketWorkLogActivity
// //     .Find(filter)
// //     .Project(Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// //     {
// //         c.ContactBookId,
// //         c.OrganizationId,
// //         c.ContactPersonId,
// //         c.UserId,
// //         c.TicketId,
// //         c.ActivityDetail,
// //         c.WorkActivityStartDateTime,
// //         c.WorkActivityEndDateTime,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var supportActivitiesTask = _applicationDbContext.CrmActivity
// //     .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.LastActivityTypeId,
// //         c.ActivityRemarks,
// //         c.ActivityId,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var supportTicketsTask = _applicationDbContext.CrmSupportTicket
// //     .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x => x.TicketId, null))
// //     .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.UserTicketCode,
// //         c.ContactNo,
// //         c.ContactPersonId,
// //         c.OrganizationId,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var mstUsersTask = _applicationDbContext.MstSystemUser
// //     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// //     .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
// //     {
// //         c.UserId,
// //         c.FirstName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var contactsTask = _applicationDbContext.CrmMstContact
// //     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// //     .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
// //     {
// //         c.ContactId,
// //         c.FirstName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var organizationsTask = _applicationDbContext.CrmMstOrganization
// //     .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// //     .Project(Builders<CrmMstOrganizationEntity>.Projection.Expression(c => new
// //     {
// //         c.OrganizationId,
// //         c.OrganizationName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
// //
// // var userWorkLogs = await userWorkLogsTask;
// // var supportActivities = await supportActivitiesTask;
// // var supportTickets = await supportTicketsTask;
// // var mstUsers = await mstUsersTask;
// // var contacts = await contactsTask;
// // var organizations = await organizationsTask;
// //
// // // Set previousEndTime to 10:30 AM IST on the current date
// // var previousEndTimeIST = new DateTime(
// //     currentDateIST.Year,
// //     currentDateIST.Month,
// //     currentDateIST.Day,
// //     10,  // Hour (10 AM)
// //     30,  // Minutes (30)
// //     0,   // Seconds (0)
// //     DateTimeKind.Unspecified // Use Unspecified for conversion to UTC
// // );
// // previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(previousEndTimeIST, istTimeZone);
// //
// // // Order by WorkActivityStartDateTime
// // var orderedUserWorkLogs = userWorkLogs
// //     .OrderBy(uwl => uwl.WorkActivityStartDateTime)
// //     .ToList();
// //
// // // Calculate time gap between previousEndTime and the start time of the next activity
// // var workLogDtos = orderedUserWorkLogs.Select(userWorkLog =>
// // {
// //     // Handle possible null value for WorkActivityStartDateTime
// //     var workActivityStartDateTimeIST = userWorkLog.WorkActivityStartDateTime.HasValue
// //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, istTimeZone)
// //         : (DateTime?)null;
// //     var workActivityEndDateTimeIST = userWorkLog.WorkActivityEndDateTime.HasValue
// //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone)
// //         : (DateTime?)null;
// //
// //     // Calculate time gap if WorkActivityStartDateTime is not null
// //     var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue
// //         ? previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
// //             ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString(@"hh\:mm\:ss")
// //             : null
// //         : null;
// //
// //     // Update previousEndTime to current WorkActivityEndDateTime if available
// //     previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;
// //
// //     var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// //     var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// //     var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// //     var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// //     var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId
// //         && a.ActivityId == (userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString()));
// //
// //     return new WorkLogDto
// //     {
// //         TicketId = userWorkLog.TicketId ?? string.Empty,
// //         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// //         ActivityType = supportActivity?.LastActivityTypeId,
// //         OrganizationName = organization?.OrganizationName,
// //         ContactPerson = contact?.FirstName,
// //         UserName = sysUser?.FirstName ?? string.Empty,
// //         ActivityStartDate = workActivityStartDateTimeIST?.ToString("dd-MM-yyyy"),
// //         ActivityStartTime = workActivityStartDateTimeIST?.ToString("hh:mm:ss tt"),
// //         ActivityEndDate = workActivityEndDateTimeIST?.ToString("dd-MM-yyyy"),
// //         ActivityEndTime = workActivityEndDateTimeIST?.ToString("hh:mm:ss tt"),
// //         // ActivityEndDate = userWorkLog.WorkActivityEndDateTime.HasValue
// //         //     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone).ToString("dd-MM-yyyy")
// //         //     : null,
// //         // ActivityEndTime = userWorkLog.WorkActivityEndDateTime.HasValue
// //         //     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone).ToString("hh:mm:ss tt")
// //         //     : null,
// //         CallerNo = supportTicket?.ContactNo,
// //         Remarks = supportActivity?.ActivityRemarks,
// //         ActivityId = supportActivity?.ActivityId ?? string.Empty,
// //         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
// //             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// //             : null,
// //         TimeGapDifference = timeGap
// //     };
// // }).ToList();
// //
// // var sortedByUserActivityTypeCounts = workLogDtos
// //     .GroupBy(dto => dto.UserName) // Group by UserName
// //     .Select(userGroup => new
// //     {
// //         UserName = userGroup.Key,
// //         ActivityTypes = userGroup
// //             .GroupBy(dto => dto.ActivityType) // Group by ActivityType within each user
// //             .Select(activityGroup => new
// //             {
// //                 ActivityType = activityGroup.Key,
// //                 Count = activityGroup.Count()
// //             })
// //             .OrderByDescending(activity => activity.Count) // Order by count in descending
// //             .ToList()
// //     })
// //     .OrderByDescending(user => user.ActivityTypes.Sum(activity => activity.Count)) // Optionally, order users by total count of activities
// //     .ToList();
// //
// // // If you want to flatten the list for easier access, you can do:
// // var flattenedSortedByUserActivityTypeCounts = sortedByUserActivityTypeCounts
// //     .SelectMany(user => user.ActivityTypes.Select(activity => new UserWorkLogDetailDtoActivity
// //     {
// //         UserName = user.UserName,
// //         ActivityType = activity.ActivityType,
// //         Count = activity.Count
// //     }))
// //     .ToList();
// //
// // //      // Fetch data from MongoDB
// // // // Fetch data from MongoDB
// // //          // Get the current date in UTC
// // //          var currentDate = DateTime.UtcNow.Date; // Start of the current day in UTC
// // //          var startOfDay = currentDate;
// // //          var endOfDay = currentDate.AddDays(1); // Start of the next day in UTC
// // //
// // // // Build the filter for UserTicketWorkLogActivity
// // //          var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // //          var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDay) &
// // //                       filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDay);
// // //
// // //          if (request.UserId != null)
// // //          {
// // //              filter = filter & filterBuilder.Eq(user => user.UserId, request.UserId);
// // //          }
// // //
// // // var userWorkLogsTask = _applicationDbContext.UserTicketWorkLogActivity
// // //     .Find(filter)
// // //     .Project(Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// // //     {
// // //         c.ContactBookId,
// // //         c.OrganizationId,
// // //         c.ContactPersonId,
// // //         c.UserId,
// // //         c.TicketId,
// // //         c.ActivityDetail,
// // //         c.WorkActivityStartDateTime,
// // //         c.WorkActivityEndDateTime,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var supportActivitiesTask = _applicationDbContext.CrmActivity
// // //     .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// // //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// // //     {
// // //         c.TicketId,
// // //         c.LastActivityTypeId,
// // //         c.ActivityRemarks,
// // //         c.ActivityId,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var supportTicketsTask = _applicationDbContext.CrmSupportTicket
// // //     .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x => x.TicketId, null))
// // //     .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// // //     {
// // //         c.TicketId,
// // //         c.UserTicketCode,
// // //         c.ContactNo,
// // //         c.ContactPersonId,
// // //         c.OrganizationId,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var mstUsersTask = _applicationDbContext.MstSystemUser
// // //     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// // //     .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
// // //     {
// // //         c.UserId,
// // //         c.FirstName,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var contactsTask = _applicationDbContext.CrmMstContact
// // //     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// // //     .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
// // //     {
// // //         c.ContactId,
// // //         c.FirstName,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var organizationsTask = _applicationDbContext.CrmMstOrganization
// // //     .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// // //     .Project(Builders<CrmMstOrganizationEntity>.Projection.Expression(c => new
// // //     {
// // //         c.OrganizationId,
// // //         c.OrganizationName,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
// // //
// // // var userWorkLogs = await userWorkLogsTask;
// // // var supportActivities = await supportActivitiesTask;
// // // var supportTickets = await supportTicketsTask;
// // // var mstUsers = await mstUsersTask;
// // // var contacts = await contactsTask;
// // // var organizations = await organizationsTask;
// // //
// // // // Set previousEndTime to 10:30 AM on the current date
// // // DateTime previousEndTime = new DateTime(
// // //     currentDate.Year,
// // //     currentDate.Month,
// // //     currentDate.Day,
// // //     10,  // Hour (10 AM)
// // //     30,  // Minutes (30)
// // //     0    // Seconds
// // // );
// // //
// // // // Order by WorkActivityStartDateTime
// // // var orderedUserWorkLogs = userWorkLogs
// // //     .OrderBy(uwl => uwl.WorkActivityStartDateTime)
// // //     .ToList();
// // //
// // // // Calculate time gap between previousEndTime and the start time of the next activity
// // // var workLogDtos = orderedUserWorkLogs.Select(userWorkLog =>
// // // {
// // //     var timeGap = previousEndTime < userWorkLog.WorkActivityStartDateTime
// // //         ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTime).ToString(@"hh\:mm\:ss")
// // //         : null;
// // //
// // //     previousEndTime = userWorkLog.WorkActivityEndDateTime ?? previousEndTime;
// // //
// // //     var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// // //     var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// // //     var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// // //     var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// // //     var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId
// // //         && a.ActivityId == (userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString()));
// // //
// // //     return new WorkLogDto
// // //     {
// // //         TicketId = userWorkLog.TicketId ?? string.Empty,
// // //         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// // //         ActivityType = supportActivity?.LastActivityTypeId,
// // //         OrganizationName = organization?.OrganizationName,
// // //         ContactPerson = contact?.FirstName,
// // //         UserName = sysUser?.FirstName ?? string.Empty,
// // //         ActivityStartDate = userWorkLog.WorkActivityStartDateTime.HasValue
// // //             ? userWorkLog.WorkActivityStartDateTime.Value.ToString("dd-MM-yyyy")
// // //             : null,
// // //         ActivityStartTime = userWorkLog.WorkActivityStartDateTime.HasValue
// // //             ? userWorkLog.WorkActivityStartDateTime.Value.ToString("hh:mm:ss tt")
// // //             : null,
// // //         ActivityEndDate = userWorkLog.WorkActivityEndDateTime.HasValue
// // //             ? userWorkLog.WorkActivityEndDateTime.Value.ToString("dd-MM-yyyy")
// // //             : null,
// // //         ActivityEndTime = userWorkLog.WorkActivityEndDateTime.HasValue
// // //             ? userWorkLog.WorkActivityEndDateTime.Value.ToString("hh:mm:ss tt")
// // //             : null,
// // //         CallerNo = supportTicket?.ContactNo,
// // //         Remarks = supportActivity?.ActivityRemarks,
// // //         ActivityId = supportActivity?.ActivityId ?? string.Empty,
// // //         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
// // //             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// // //             : null,
// // //         TimeGapDifference = timeGap
// // //     };
// // // }).ToList();
// //
// //
// //          // var userWorkLogs = await userWorkLogsTask;
// //          // var supportActivities = await supportActivitiesTask;
// //          // var supportTickets = await supportTicketsTask;
// //          // var mstUsers = await mstUsersTask;
// //          // var contacts = await contactsTask;
// //          // var organizations = await organizationsTask;
// //          // var query = from userWorkLog in userWorkLogs
// //          //             join sysUser in mstUsers on userWorkLog.UserId equals sysUser.UserId into SysUsersDetail
// //          //             from sysUser in SysUsersDetail.DefaultIfEmpty()
// //          //             join supportTicket in supportTickets on userWorkLog.TicketId equals supportTicket.TicketId into supportTicketDetail
// //          //             from supportTicket in supportTicketDetail.DefaultIfEmpty()
// //          //             join contact in contacts on supportTicket?.ContactPersonId equals contact.ContactId into contactDetail
// //          //             from contact in contactDetail.DefaultIfEmpty()
// //          //             join organization in organizations on supportTicket?.OrganizationId equals organization.OrganizationId into OrganizationDetail
// //          //             from organization in OrganizationDetail.DefaultIfEmpty()
// //          //             join supportActivity in supportActivities
// //          //               on new { userWorkLog.TicketId, ActivityActivityId = userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString() }
// //          //               equals new { supportActivity.TicketId, ActivityActivityId = supportActivity.ActivityId } into supportActiviteDetail
// //          //             from supportActivity in supportActiviteDetail.DefaultIfEmpty()
// //          //             select new WorkLogDto
// //          //             {
// //          //                 TicketId = userWorkLog.TicketId ?? string.Empty,
// //          //                 TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// //          //                 ActivityType = supportActivity?.LastActivityTypeId,
// //          //                 OrganizationName = organization?.OrganizationName,
// //          //                 ContactPerson = contact?.FirstName,
// //          //                 UserName = sysUser?.FirstName ?? string.Empty,
// //          //                 ActivityStartDate = userWorkLog.WorkActivityStartDateTime.HasValue
// //          //                     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, AppTimeZone).ToString("dd-MM-yyyy")
// //          //                     : null,
// //          //                 ActivityStartTime = userWorkLog.WorkActivityStartDateTime.HasValue
// //          //                     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, AppTimeZone).ToString("hh:mm:ss tt")
// //          //                     : null,
// //          //                 ActivityEndDate = userWorkLog.WorkActivityEndDateTime.HasValue
// //          //                     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, AppTimeZone).ToString("dd-MM-yyyy")
// //          //                     : null,
// //          //                 ActivityEndTime = userWorkLog.WorkActivityEndDateTime.HasValue
// //          //                     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, AppTimeZone).ToString("hh:mm:ss tt")
// //          //                     : null,
// //          //                 CallerNo = supportTicket?.ContactNo,
// //          //                 Remarks = supportActivity?.ActivityRemarks,
// //          //                 ActivityId = supportActivity?.ActivityId ?? string.Empty,
// //          //                 TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
// //          //                     ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// //          //                     : null
// //          //             };
// //
// //          // Calculate the total count more efficiently, if possible.
// //          // _count = query.Count();
// //          //
// //          // // Ensure distinct operation
// //          // var distinctResults = query.DistinctBy(x => x.ActivityId).ToList();
// //          UserWorkLogDetailDto userWorkLogDetailDto = new UserWorkLogDetailDto();
// //          userWorkLogDetailDto.UserWorkLogActivityCount = flattenedSortedByUserActivityTypeCounts.ToList();
// //          userWorkLogDetailDto.WorkLogDto = workLogDtos;
// //          return userWorkLogDetailDto;
// //      }
// //
// //      // private async Task<PaginatedList<UserWorkLogDetailDto>> PaginateData(List<UserWorkLogDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
// //      // {
// //      //     return await contactBooks.AsQueryable()
// //      //                              .PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
// //      // }
// //
// //      private TimeZoneInfo AppTimeZone => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //  }
// // }
//
//
//
//
//
//
//
// // internal class GetSupportLiveTicketQueryHandler(
// //     ICrMDbContext applicationDbContext,
// //     IMapper mapper,
// //     ICacheService cacheService)
// //     : IRequestHandler<GetSupportUserWorkLogQuery, PaginatedList<WorkLogDto>>
// // {
// //     private readonly IMapper _mapper = mapper;
// //     private long _count = 0;
// //     public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //         var contact = await FetchDataFromDb(request, cancellationToken);
// //         return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
// //     }
// //     private async Task<List<WorkLogDto>> FetchDataFromDb(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //
// //         var supportActivityProjection = Builders<CrmActivityEntity>.Projection.Expression(c => new
// //         {
// //             c.TicketId,
// //             c.CreatedBy,
// //             c.ContactBookId,
// //             c.LastActivityTypeId,
// //             c.ActivityRemarks,
// //             c.ActivityId,
// //             c.SessionId,
// //             c.ActivitySourceId,
// //             c.CreatedOn,
// //         });
// //         var supportTicketsProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// //         {
// //             c.TicketId,
// //             c.UserTicketCode,
// //             c.ContactNo,
// //             c.ContactBookId,
// //             c.ContactPersonId,
// //             c.OrganizationId
// //         });
// //         var workLogsProjection = Builders<UserWorkLogEntity>.Projection.Expression(c => new
// //         {
// //             c.ActivityStartTime,
// //             c.ActivityEndTme,
// //             c.TicketId,
// //             c.SessionId,
// //             c.CreatedBy,
// //             c.ActivityType,
// //             c.EndTicketActivityTypeId
// //         });
// //         var userProjection = Builders<MstSystemUserEntity>.Projection.Expression(c => new
// //         {
// //             c.FirstName,
// //             c.UserId,
// //         });
// //         var contactBooksProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
// //         {
// //             c.ContactBookId,
// //             c.OrganizationName,
// //             c.ContactPersonName
// //         });
// //         var userWorkLogsProjection = Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// //         {
// //             c.ContactBookId,
// //             c.OrganizationId,
// //             c.ContactPersonId
// //         });
// //         var userWorkLogs = applicationDbContext.UserTicketWorkLogActivity
// //             .Find(Builders<UserTicketWorkLogActivity>.Filter.Empty)
// //             .Project(userWorkLogsProjection)
// //             .ToListAsync(cancellationToken);
// //         var supportActivityes = await applicationDbContext.CrmActivity
// //             .Find(Builders<CrmActivityEntity>.Filter.Eq(x=>x.ActivitySourceId, "WEB_APP"))
// //             .Project(supportActivityProjection)
// //            .ToListAsync(cancellationToken);
// //         var supportTickets = await applicationDbContext.CrmSupportTicket
// //             .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x=>x.TicketId, null))
// //             .Project(supportTicketsProjection)
// //             .ToListAsync(cancellationToken);
// //         var workLogs = await applicationDbContext.UserWorkLog
// //             .Find(Builders<UserWorkLogEntity>.Filter.Ne(x=>x.TicketId, null))
// //             .Project(workLogsProjection)
// //             .ToListAsync(cancellationToken);
// //         var mstUsers = await applicationDbContext.MstSystemUser
// //             .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// //             .Project(userProjection)
// //             .ToListAsync(cancellationToken);
// //         var contactBooks = await applicationDbContext.CrmMstContactBook
// //             .Find(Builders<CrmMstContactBookEntity>.Filter.Empty)
// //             .Project(contactBooksProjection)
// //             .ToListAsync(cancellationToken);
// //         var contacts = await applicationDbContext.CrmMstContact
// //             .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// //             //.Project(contactBooksProjection)
// //             .ToListAsync(cancellationToken);
// //         var organizations = await applicationDbContext.CrmMstOrganization
// //             .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// //             //.Project(contactBooksProjection)
// //             .ToListAsync(cancellationToken);
// //
// //
// //         var query = from userWorkLog in userWorkLogs
// //             join mstUser in mstUsers on workLog.CreatedBy equals mstUser.UserId into SysUsersDetail
// //             from SysUser in SysUsersDetail.DefaultIfEmpty()
// //             join supportTicket in supportTickets on workLog.TicketId equals supportTicket.TicketId into
// //             supportTicketDetail
// //             from _supportTicket in supportTicketDetail.DefaultIfEmpty()
// //             join contact in contacts on _supportTicket != null && _supportTicket.ContactPersonId!=""
// //                 ? _supportTicket.ContactPersonId
// //                 : (string?)null equals contact.ContactId into contactDetail
// //             from _contact in contactDetail.DefaultIfEmpty()
// //             join organization in organizations on _supportTicket != null && _supportTicket.OrganizationId!=""
// //                 ? _supportTicket.ContactPersonId
// //                 : (string?)null equals organization.OrganizationId into OrganizationDetail
// //             from _organization in OrganizationDetail.DefaultIfEmpty()
// //             join supportActivitye in supportActivityes on new{  workLog.TicketId,workLog.SessionId} equals new { supportActivitye.TicketId,supportActivitye.SessionId}
// //               into  supportActiviteDetail
// //               from supportActivity in supportActiviteDetail.DefaultIfEmpty()
// //             select new WorkLogDto
// //             {
// //                 TicketId = workLog?.TicketId ?? string.Empty,
// //                 TicketNo = _supportTicket?.UserTicketCode ?? string.Empty,
// //                 ActivityType = workLog != null && workLog.EndTicketActivityTypeId!=""
// //                     ? workLog.EndTicketActivityTypeId
// //                     : null,
// //                 OrganizationName = _organization != null && _organization.OrganizationName != "" ? _organization.OrganizationName : null,
// //                ContactPerson = _contact != null && _contact.FirstName != "" ? _contact.FirstName : null,
// //                UserName = SysUser?.FirstName ?? string.Empty,
// //                 ActivityStartDate = workLog != null && workLog.ActivityStartTime.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
// //                     : null,
// //                 ActivityStartTime = workLog != null && workLog.ActivityStartTime.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(workLog.ActivityStartTime.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
// //                     //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
// //                     : null,
// //                 ActivityEndDate = supportActivity != null && supportActivity.CreatedOn.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(supportActivity.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy")
// //                     : null,
// //                 ActivityEndTime = supportActivity != null && supportActivity.CreatedOn.HasValue
// //                     ? TimeZoneInfo.ConvertTimeFromUtc(supportActivity.CreatedOn.Value, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"hh\:mm\:ss tt")
// //                     //? workLog.ActivityStartTime.Value.ToString(@"hh\:mm\:ss tt")
// //                     : null,
// //                 // ActivityEndDate = workLog != null && workLog.ActivityEndTme.HasValue
// //                 //     ? workLog.ActivityEndTme.Value.ToString(@"dd\-MM\-yyyy")
// //                 //     : null,
// //                 // ActivityEndTime = workLog != null && workLog.ActivityEndTme.HasValue
// //                 //     ? workLog.ActivityEndTme.Value.ToString(@"hh\:mm\:ss tt")
// //                 //     : null,
// //                 CallerNo = _supportTicket != null && _supportTicket.ContactNo != "" ? _supportTicket.ContactNo : null,
// //                  Remarks = supportActivity != null && supportActivity.ActivityRemarks != ""
// //                     ? supportActivity.ActivityRemarks
// //                      : null,
// //                  ActivityId = supportActivity?.ActivityId ?? string.Empty,
// // // TimeDifference = _workLog != null && _workLog.ActivityStartTime.HasValue && _workLog.ActivityEndTme.HasValue
// // //     ? (_workLog.ActivityEndTme.Value - _workLog.ActivityStartTime.Value)
// // //     : (TimeSpan?)null,
// // //             };
// //                 TimeDifference = workLog != null && workLog.ActivityStartTime.HasValue &&
// //                                  workLog.ActivityEndTme.HasValue
// //                     ? (workLog.ActivityEndTme.Value - workLog.ActivityStartTime.Value).ToString(@"hh\:mm\:ss")
// //                     : null, // Calcula
// //             };
// // // Get the total count of results
// //         _count = query.Count();
// //
// // // Implement pagination
// //         var WorkLogDto = query
// //             .DistinctBy(x=>x.ActivityId)
// //             .Skip((request.PageNumber - 1) * request.PageSize)
// //             .Take(request.PageSize)
// //             .ToList();
// //
// // // Return the paginated list
// //         return WorkLogDto;
// //     }
// //     private async Task<PaginatedList<WorkLogDto>> PaginateData(List<WorkLogDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
// //     {
// //         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
// //     }
// // }
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
//
// //
// //
// // using System.Linq.Expressions;
// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Shared.Extensions;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Shared.Models;
// // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // using AvinyeCrm.Support.Domain.Entity.Contact;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MediatR;
// // using MongoDB.Bson;
// // using MongoDB.Driver;
// //
// // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
// //
// // // Request object
// // public class GetSupportWorkLogQuery : IRequest<PaginatedList<WorkLogDto>>
// // {
// //     public string? SearchColumn { get; init; }
// //     public string? SearchValue { get; init; }
// //     public string? SortColumn { get; init; }
// //     public string? SortOrder { get; init; }
// //     public string? Fields { get; init; }
// //     public int PageNumber { get; init; } = 1;
// //     public int PageSize { get; init; } = 10;
// // }
// //
// // // Handler class
// // internal class GetSupportWorkLogQueryHandler(
// //     ICrMDbContext applicationDbContext,
// //     IMapper mapper,
// //     ICacheService cacheService)
// //     : IRequestHandler<GetSupportWorkLogQuery, PaginatedList<WorkLogDto>>
// // {
// //     private readonly IMapper _mapper = mapper;
// //     private long _count = 0;
// //
// //     public async Task<PaginatedList<WorkLogDto>> Handle(GetSupportWorkLogQuery request, CancellationToken cancellationToken)
// //     {
// //         // 1. Check cache for existing data (optional)
// //         // var cacheKey = $"GetSupportWorkLogQuery-{request.SearchColumn}-{request.SearchValue}-{request.SortColumn}-{request.SortOrder}-{request.PageNumber}-{request.PageSize}";
// //         // var cachedData = await cacheService.GetCacheAsync<List<WorkLogDto>>(cacheKey);
// //         //
// //         // if (cachedData != null)
// //         // {
// //         //     return await cachedData.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
// //         // }
// //
// //         // 2. Use aggregation pipeline for efficient data fetching
// //         var aggregation = await applicationDbContext.UserWorkLog
// //             .Aggregate()
// //             .Lookup("CrmActivity", "SessionId", "SessionId", "CrmActivities")
// //             .Unwind("CrmActivities")
// //             .Lookup("CrmSupportTicket", "CrmActivities.TicketId", "TicketId", "CrmSupportTickets")
// //             .Unwind("CrmSupportTickets")
// //             .Lookup("MstSystemUser", "CrmActivities.CreatedBy", "UserId", "MstUsers")
// //             .Unwind("MstUsers")
// //             .Lookup("CrmMstContactBook", "CrmActivities.ContactBookId", "ContactBookId", "ContactBooks")
// //             .Unwind("ContactBooks")
// //             .Match(BuildMatchFilter(request)) // Use the FilterDefinition here
// //             .Project(BuildProjection(request))
// //             .ToListAsync(cancellationToken);
// //
// //         // 3. Prepare WorkLogDto objects
// //         var WorkLogDto = aggregation.Select(workLog => new WorkLogDto
// //         {
// //             TicketId = workLog["TicketId"].AsString,
// //             TicketNo = workLog["CrmSupportTickets"]["TicketCode"].AsString,
// //             ActivityType = workLog["CrmActivities"]["LastActivityTypeId"].AsString.Replace("_", ""),
// //             OrganizationName = workLog["ContactBooks"]?["OrganizationName"]?.AsString ?? string.Empty,
// //             ContactPerson = workLog["ContactBooks"]?["ContactPersonName"]?.AsString ?? string.Empty,
// //         }).ToList();
// //
// //         // 4. Store data in cache (optional)
// //         // await cacheService.SetCacheAsync(cacheKey, WorkLogDto, TimeSpan.FromMinutes(30));
// //
// //         // 5. Calculate total count and return paginated result
// //         _count = WorkLogDto.Count();
// //         return await WorkLogDto.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
// //     }
// //
// //     // Helper method for building the match filter
// //     private FilterDefinition<BsonDocument> BuildMatchFilter(GetSupportWorkLogQuery request)
// //     {
// //         var filterBuilder = Builders<BsonDocument>.Filter;
// //         var filter = filterBuilder.Empty;
// //
// //         if (!string.IsNullOrEmpty(request.SearchColumn) && !string.IsNullOrEmpty(request.SearchValue))
// //         {
// //             switch (request.SearchColumn)
// //             {
// //                 case "TicketNo":
// //                     filter = filter & filterBuilder.Regex("CrmSupportTickets.TicketCode", new BsonRegularExpression(request.SearchValue, "i"));
// //                     break;
// //                 // Add other search conditions based on your columns
// //             }
// //         }
// //
// //         return filter;
// //     }
// //
// //     // Helper method for building the projection
// //     private ProjectionDefinition<BsonDocument> BuildProjection(GetSupportWorkLogQuery request)
// //     {
// //         var projectionBuilder = Builders<BsonDocument>.Projection;
// //         var projection = projectionBuilder.Exclude("_id");
// //
// //         if (!string.IsNullOrEmpty(request.Fields))
// //         {
// //             var fields = request.Fields.Split(',');
// //             foreach (var field in fields)
// //             {
// //                 projection = projection.Include(field);
// //             }
// //         }
// //
// //         return projection;
// //     }
// // }
//
//
// //
// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Shared.Extensions;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Shared.Models;
// // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // using AvinyeCrm.Support.Domain.Entity.Contact;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MediatR;
// // using MongoDB.Driver;
// // using System.Linq;
// // using System.Threading;
// // using System.Threading.Tasks;
// //
// // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog
// // {
// //     public class GetSupportUserWorkLogQuery : IRequest<UserWorkLogDetailDto>
// //     {
// //         public int PageNumber { get; init; } = 1;
// //         public int PageSize { get; init; } = 10;
// //         public string? UserId { get; set; }
// //     }
// //
// //   internal class GetSupportLiveTicketQueryHandler : IRequestHandler<GetSupportUserWorkLogQuery, UserWorkLogDetailDto>
// //  {
// //      private readonly ICrMDbContext _applicationDbContext;
// //      private readonly IMapper _mapper;
// //      private long _count = 0;
// //
// //      public GetSupportLiveTicketQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// //      {
// //          _applicationDbContext = applicationDbContext;
// //          _mapper = mapper;
// //      }
// //
// //       public async Task<UserWorkLogDetailDto> Handle(GetSupportUserWorkLogQuery request, CancellationToken cancellationToken)
// //       {
// // // Define the Indian Standard Time (IST) timezone
// // var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //
// // // Get the current date and time in IST
// // var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
// // var currentDateIST = nowIST.Date; // Get the current date in IST
// //
// // // Define the start and end of the current day in IST
// // var startOfDayIST = new DateTime(
// //     currentDateIST.Year,
// //     currentDateIST.Month,
// //     currentDateIST.Day,
// //     0, 0, 0,
// //     DateTimeKind.Unspecified // Use Unspecified for initial creation
// // );
// // var endOfDayIST = startOfDayIST.AddDays(1);
// //
// // // Convert IST start and end of day to UTC for MongoDB queries
// // var startOfDayUTC = TimeZoneInfo.ConvertTimeToUtc(startOfDayIST, istTimeZone);
// // var endOfDayUTC = TimeZoneInfo.ConvertTimeToUtc(endOfDayIST, istTimeZone);
// //
// // // Build the filter for UserTicketWorkLogActivity
// // var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
// //              filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
// //
// // if (request.UserId != null)
// // {
// //     filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
// // }
// //
// // var userWorkLogsTask = _applicationDbContext.UserTicketWorkLogActivity
// //     .Find(filter)
// //     .Project(Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// //     {
// //         c.ContactBookId,
// //         c.OrganizationId,
// //         c.ContactPersonId,
// //         c.UserId,
// //         c.TicketId,
// //         c.ActivityDetail,
// //         c.WorkActivityStartDateTime,
// //         c.WorkActivityEndDateTime,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var supportActivitiesTask = _applicationDbContext.CrmActivity
// //     .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.LastActivityTypeId,
// //         c.ActivityRemarks,
// //         c.ActivityId,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var supportTicketsTask = _applicationDbContext.CrmSupportTicket
// //     .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x => x.TicketId, null))
// //     .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.UserTicketCode,
// //         c.ContactNo,
// //         c.ContactPersonId,
// //         c.OrganizationId,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var mstUsersTask = _applicationDbContext.MstSystemUser
// //     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// //     .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
// //     {
// //         c.UserId,
// //         c.FirstName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var contactsTask = _applicationDbContext.CrmMstContact
// //     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// //     .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
// //     {
// //         c.ContactId,
// //         c.FirstName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var organizationsTask = _applicationDbContext.CrmMstOrganization
// //     .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// //     .Project(Builders<CrmMstOrganizationEntity>.Projection.Expression(c => new
// //     {
// //         c.OrganizationId,
// //         c.OrganizationName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
// //
// // var userWorkLogs = await userWorkLogsTask;
// // var supportActivities = await supportActivitiesTask;
// // var supportTickets = await supportTicketsTask;
// // var mstUsers = await mstUsersTask;
// // var contacts = await contactsTask;
// // var organizations = await organizationsTask;
// //
// // // Set previousEndTime to 10:30 AM IST on the current date
// // var previousEndTimeIST = new DateTime(
// //     currentDateIST.Year,
// //     currentDateIST.Month,
// //     currentDateIST.Day,
// //     10,  // Hour (10 AM)
// //     30,  // Minutes (30)
// //     0,   // Seconds (0)
// //     DateTimeKind.Unspecified // Use Unspecified for conversion to UTC
// // );
// // previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(previousEndTimeIST, istTimeZone);
// //
// // // Order by WorkActivityStartDateTime
// // var orderedUserWorkLogs = userWorkLogs
// //     .OrderBy(uwl => uwl.WorkActivityStartDateTime)
// //     .ToList();
// //
// // // Calculate time gap between previousEndTime and the start time of the next activity
// // var workLogDtos = orderedUserWorkLogs.Select(userWorkLog =>
// // {
// //     // Handle possible null value for WorkActivityStartDateTime
// //     var workActivityStartDateTimeIST = userWorkLog.WorkActivityStartDateTime.HasValue
// //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, istTimeZone)
// //         : (DateTime?)null;
// //     var workActivityEndDateTimeIST = userWorkLog.WorkActivityEndDateTime.HasValue
// //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone)
// //         : (DateTime?)null;
// //
// //     // Calculate time gap if WorkActivityStartDateTime is not null
// //     var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue
// //         ? previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
// //             ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString(@"hh\:mm\:ss")
// //             : null
// //         : null;
// //
// //     // Update previousEndTime to current WorkActivityEndDateTime if available
// //     previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;
// //
// //     var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// //     var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// //     var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// //     var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// //     var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId
// //         && a.ActivityId == (userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString()));
// //
// //     return new WorkLogDto
// //     {
// //         TicketId = userWorkLog.TicketId ?? string.Empty,
// //         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// //         ActivityType = supportActivity?.LastActivityTypeId,
// //         OrganizationName = organization?.OrganizationName,
// //         ContactPerson = contact?.FirstName,
// //         UserName = sysUser?.FirstName ?? string.Empty,
// //         ActivityStartDate = workActivityStartDateTimeIST?.ToString("dd-MM-yyyy"),
// //         ActivityStartTime = workActivityStartDateTimeIST?.ToString("hh:mm:ss tt"),
// //         ActivityEndDate = workActivityEndDateTimeIST?.ToString("dd-MM-yyyy"),
// //         ActivityEndTime = workActivityEndDateTimeIST?.ToString("hh:mm:ss tt"),
// //         CallerNo = supportTicket?.ContactNo,
// //         Remarks = supportActivity?.ActivityRemarks,
// //         ActivityId = supportActivity?.ActivityId ?? string.Empty,
// //         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
// //             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// //             : null,
// //         TimeGapDifference = timeGap
// //     };
// // }).ToList();
// //
// // var sortedByUserActivityTypeCounts = workLogDtos
// //     .GroupBy(dto => dto.UserName) // Group by UserName
// //     .Select(userGroup => new
// //     {
// //         UserName = userGroup.Key,
// //         ActivityTypes = userGroup
// //             .GroupBy(dto => dto.ActivityType) // Group by ActivityType within each user
// //             .Select(activityGroup => new
// //             {
// //                 ActivityType = activityGroup.Key,
// //                 Count = activityGroup.Count()
// //             })
// //             .OrderByDescending(activity => activity.Count) // Order by count in descending
// //             .ToList()
// //     })
// //     .OrderByDescending(user => user.ActivityTypes.Sum(activity => activity.Count)) // Optionally, order users by total count of activities
// //     .ToList();
// //
// // var timeDifferences = workLogDtos
// //     .GroupBy(dto => dto.UserName) // Group by UserName
// //     .Select(userGroup => new UserWorkLogWorkTimeDtoActivity
// //     {
// //         UserName = userGroup.Key,
// //         TotalTimeDifference = userGroup
// //             .Select(dto => dto.TimeDifference)
// //             .Where(diff => !string.IsNullOrEmpty(diff)) // Ensure there are no null or empty values
// //             .Select(diff => TimeSpan.Parse(diff)) // Convert string to TimeSpan
// //             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)), // Sum TimeDifferences
// //         TotalTimeGapDifference = userGroup
// //             .Select(dto => dto.TimeGapDifference)
// //             .Where(gap => !string.IsNullOrEmpty(gap)) // Ensure there are no null or empty values
// //             .Select(gap => TimeSpan.Parse(gap)) // Convert string to TimeSpan
// //             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)) // Sum TimeGapDifferences
// //     })
// //     .ToList();
// //
// // // If you want to flatten the list for easier access, you can do:
// // var flattenedSortedByUserActivityTypeCounts = sortedByUserActivityTypeCounts
// //     .SelectMany(user => user.ActivityTypes.Select(activity => new UserWorkLogDetailDtoActivity
// //     {
// //         UserName = user.UserName,
// //         ActivityType = activity.ActivityType,
// //         Count = activity.Count
// //     }))
// //     .ToList();
// //
// //          UserWorkLogDetailDto userWorkLogDetailDto = new UserWorkLogDetailDto();
// //          userWorkLogDetailDto.UserWorkLogActivityCount = flattenedSortedByUserActivityTypeCounts.ToList();
// //          userWorkLogDetailDto.WorkLogDto = workLogDtos;
// //          userWorkLogDetailDto.UserWorkLogWorkTimeDtoActivity = timeDifferences;
// //          return userWorkLogDetailDto;
// //      }
// //      private TimeZoneInfo AppTimeZone => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //  }
// // }
//
//
//
//
//
//
//
// //
// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // using AvinyeCrm.Support.Domain.Entity.Contact;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MediatR;
// // using MongoDB.Driver;
// //
// // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.MisSuportWorkLog
// // {
// //     public class MisSupportWorkLogQueryMultiParam : IRequest<UserWorkLogDetailDto>
// //     {
// //         public int PageNumber { get; init; } = 1;
// //         public int PageSize { get; init; } = 100000000;
// //         public string? UserId { get; set; }
// //         public string? ActivityType { get; set; }
// //         public string? ContactPersonId { get; set; }
// //         public string? OrganizationId { get; set; }
// //         public string? ContactBookId { get; set; }
// //         public DateTime? FromDate { get; set; }
// //         public DateTime? ToDate { get; set; }
// //         public string? MobileNo { get; set; }
// //     }
// //
// //   internal class MisSupportWorkLogQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// //       : IRequestHandler<MisSupportWorkLogQueryMultiParam, UserWorkLogDetailDto>
// //   {
// //       private readonly IMapper _mapper = mapper;
// //      private long _count = 0;
// //
// //      public async Task<UserWorkLogDetailDto> Handle(MisSupportWorkLogQueryMultiParam request, CancellationToken cancellationToken)
// //       {
// // // Define the Indian Standard Time (IST) timezone
// // var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //
// // // Get the current date and time in IST
// // var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
// // var currentDateIST = nowIST.Date; // Get the current date in IST
// //
// // // Define the start and end of the current day in IST
// // // var startOfDayIST = new DateTime(
// // //     currentDateIST.Year,
// // //     currentDateIST.Month,
// // //     currentDateIST.Day,
// // //     0, 0, 0,
// // //     DateTimeKind.Unspecified // Use Unspecified for initial creation
// // // );
// // // var endOfDayIST = startOfDayIST.AddDays(1);
// //
// // // Convert IST start and end of day to UTC for MongoDB queries
// // // var startOfDayUTC = TimeZoneInfo.ConvertTimeToUtc(request.FromDate, istTimeZone);
// // // var endOfDayUTC = TimeZoneInfo.ConvertTimeToUtc(request.ToDate, istTimeZone);
// //
// //
// //
// //
// // var startOfDayUTC = request.FromDate?? currentDateIST;
// // var endOfDayUTC = request.ToDate ??currentDateIST.AddDays(1);;
// //
// // // Build the filter for UserTicketWorkLogActivity
// // var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
// //              filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
// //
// // if (request.UserId != null)
// // {
// //     filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
// // }
// // //
// // if (request.OrganizationId!=null)
// // {
// //     filter &= filterBuilder.Eq(act =>act.OrganizationId ,request.OrganizationId);
// // }
// // if (request.ContactPersonId != null)
// // {
// //     filter &= filterBuilder.Eq(act =>act.ContactPersonId ,request.ContactPersonId);
// // }
// // if (request.ContactBookId != null)
// // {
// //     filter &= filterBuilder.Eq(act =>act.ContactBookId ,request.ContactBookId);
// // }
// // if (request.MobileNo != null)
// // {
// //     var contactBookId=applicationDbContext.CrmMstContactBook.AsQueryable().Where(x=>x.CommunicationDetail==request.MobileNo).Select(x=>x.ContactBookId).FirstOrDefault();
// //     filter &= filterBuilder.Eq(act =>act.ContactBookId ,contactBookId);
// // }
// // var userWorkLogsTask = applicationDbContext.UserTicketWorkLogActivity
// //     .Find(filter)
// //     .Project(Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// //     {
// //         c.ContactBookId,
// //         c.OrganizationId,
// //         c.ContactPersonId,
// //         c.UserId,
// //         c.TicketId,
// //         c.ActivityDetail,
// //         c.WorkActivityStartDateTime,
// //         c.WorkActivityEndDateTime,
// //     }))
// //     .ToListAsync(cancellationToken);
// // var supportActivitiesTask = applicationDbContext.CrmActivity
// //     .Find(request.ActivityType != null
// //         ? Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP") &
// //           Builders<CrmActivityEntity>.Filter.Eq(x => x.LastActivityTypeId, request.ActivityType)
// //         : Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.LastActivityTypeId,
// //         c.ActivityRemarks,
// //         c.ActivityId,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // // var supportActivitiesTask = _applicationDbContext.CrmActivity
// // //     .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// // //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// // //     {
// // //         c.TicketId,
// // //         c.LastActivityTypeId,
// // //         c.ActivityRemarks,
// // //         c.ActivityId,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // var filterBuilderSupportTicket = Builders<CrmSupportTicketEntity>.Filter;
// // var filterSupportTicket = filterBuilderSupportTicket.Ne(x => x.TicketId, null);
// // var supportTicketsTask = applicationDbContext.CrmSupportTicket
// //     .Find(filterSupportTicket)
// //     .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.UserTicketCode,
// //         c.ContactNo,
// //         c.ContactPersonId,
// //         c.OrganizationId,
// //         c.LastActivityTypeId
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var mstUsersTask = applicationDbContext.MstSystemUser
// //     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// //     .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
// //     {
// //         c.UserId,
// //         c.FirstName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var contactsTask = applicationDbContext.CrmMstContact
// //     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// //     .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
// //     {
// //         c.ContactId,
// //         c.FirstName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // var organizationsTask = applicationDbContext.CrmMstOrganization
// //     .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// //     .Project(Builders<CrmMstOrganizationEntity>.Projection.Expression(c => new
// //     {
// //         c.OrganizationId,
// //         c.OrganizationName,
// //     }))
// //     .ToListAsync(cancellationToken);
// //
// // await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
// //
// // var userWorkLogs = await userWorkLogsTask;
// // var supportActivities = await supportActivitiesTask;
// // var supportTickets = await supportTicketsTask;
// // var mstUsers = await mstUsersTask;
// // var contacts = await contactsTask;
// // var organizations = await organizationsTask;
// //
// // // Set previousEndTime to 10:30 AM IST on the current date
// // var previousEndTimeIST = new DateTime(
// //     currentDateIST.Year,
// //     currentDateIST.Month,
// //     currentDateIST.Day,
// //     10,  // Hour (10 AM)
// //     30,  // Minutes (30)
// //     0,   // Seconds (0)
// //     DateTimeKind.Unspecified // Use Unspecified for conversion to UTC
// // );
// // previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(previousEndTimeIST, istTimeZone);
// //
// // // Order by WorkActivityStartDateTime
// // var orderedUserWorkLogs = userWorkLogs
// //     .OrderBy(uwl => uwl.WorkActivityStartDateTime)
// //     .ToList();
// //
// // // Calculate time gap between previousEndTime and the start time of the next activity
// // var workLogDtos = orderedUserWorkLogs.Select(userWorkLog =>
// // {
// //     // Handle possible null value for WorkActivityStartDateTime
// //     var workActivityStartDateTimeIST = userWorkLog.WorkActivityStartDateTime.HasValue
// //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, istTimeZone)
// //         : (DateTime?)null;
// //     var workActivityEndDateTimeIST = userWorkLog.WorkActivityEndDateTime.HasValue
// //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone)
// //         : (DateTime?)null;
// //
// //     // Calculate time gap if WorkActivityStartDateTime is not null
// //     var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue
// //         ? previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
// //             ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString(@"hh\:mm\:ss")
// //             : null
// //         : null;
// //
// //     // Update previousEndTime to current WorkActivityEndDateTime if available
// //     previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;
// //
// //     var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// //     var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// //     var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// //     var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// //     var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId
// //         && a.ActivityId == (userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString()));
// //
// //     return new WorkLogDto
// //     {
// //         TicketId = userWorkLog.TicketId ?? string.Empty,
// //         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// //         ActivityType = supportTicket?.LastActivityTypeId,
// //         OrganizationName = organization?.OrganizationName,
// //         ContactPerson = contact?.FirstName,
// //         UserName = sysUser?.FirstName ?? string.Empty,
// //         ActivityStartDate = workActivityStartDateTimeIST?.ToString("dd-MM-yyyy"),
// //         ActivityStartTime = workActivityStartDateTimeIST?.ToString("hh:mm:ss tt"),
// //         ActivityEndDate = workActivityEndDateTimeIST?.ToString("dd-MM-yyyy"),
// //         ActivityEndTime = workActivityEndDateTimeIST?.ToString("hh:mm:ss tt"),
// //         CallerNo = supportTicket?.ContactNo,
// //         Remarks = supportActivity?.ActivityRemarks,
// //         ActivityId = supportActivity?.ActivityId ?? string.Empty,
// //         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
// //             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// //             : null,
// //         TimeGapDifference = timeGap
// //     };
// // }).ToList();
// //
// // var sortedByUserActivityTypeCounts = workLogDtos
// //     .GroupBy(dto => dto.UserName) // Group by UserName
// //     .Select(userGroup => new
// //     {
// //         UserName = userGroup.Key,
// //         ActivityTypes = userGroup
// //             .GroupBy(dto => dto.ActivityType) // Group by ActivityType within each user
// //             .Select(activityGroup => new
// //             {
// //                 ActivityType = activityGroup.Key,
// //                 Count = activityGroup.Count()
// //             })
// //             .OrderByDescending(activity => activity.Count) // Order by count in descending
// //             .ToList()
// //     })
// //     .OrderByDescending(user => user.ActivityTypes.Sum(activity => activity.Count)) // Optionally, order users by total count of activities
// //     .ToList();
// //
// // var timeDifferences = workLogDtos
// //     .GroupBy(dto => dto.UserName) // Group by UserName
// //     .Select(userGroup => new UserWorkLogWorkTimeDtoActivity
// //     {
// //         UserName = userGroup.Key,
// //         TotalTimeDifference = userGroup
// //             .Select(dto => dto.TimeDifference)
// //             .Where(diff => !string.IsNullOrEmpty(diff)) // Ensure there are no null or empty values
// //             .Select(diff => TimeSpan.Parse(diff)) // Convert string to TimeSpan
// //             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)), // Sum TimeDifferences
// //         TotalTimeGapDifference = userGroup
// //             .Select(dto => dto.TimeGapDifference)
// //             .Where(gap => !string.IsNullOrEmpty(gap)) // Ensure there are no null or empty values
// //             .Select(gap => TimeSpan.Parse(gap)) // Convert string to TimeSpan
// //             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)) // Sum TimeGapDifferences
// //     })
// //     .ToList();
// //
// // // If you want to flatten the list for easier access, you can do:
// // var flattenedSortedByUserActivityTypeCounts = sortedByUserActivityTypeCounts
// //     .SelectMany(user => user.ActivityTypes.Select(activity => new UserWorkLogDetailDtoActivity
// //     {
// //         UserName = user.UserName,
// //         ActivityType = activity.ActivityType,
// //         Count = activity.Count
// //     }))
// //     .ToList();
// //
// //          UserWorkLogDetailDto userWorkLogDetailDto = new UserWorkLogDetailDto();
// //          userWorkLogDetailDto.UserWorkLogActivityCount = flattenedSortedByUserActivityTypeCounts.ToList();
// //          userWorkLogDetailDto.WorkLogDto = workLogDtos;
// //          userWorkLogDetailDto.UserWorkLogWorkTimeDtoActivity = timeDifferences;
// //          return userWorkLogDetailDto;
// //      }
// //      private TimeZoneInfo AppTimeZone => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //  }
// // }
//
//
//
//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.MisSuportWorkLog
// {
//     public class MisSupportWorkLogQueryMultiParamOldssss : IRequest<UserWorkLogDetailDto>
//     {
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 100000000;
//         public string? UserId { get; set; }
//         public string? ActivityType { get; set; }
//         public string? ContactPersonId { get; set; }
//         public string? OrganizationId { get; set; }
//         public string? ContactBookId { get; set; }
//         public DateTime? FromDate { get; set; }
//         public DateTime? ToDate { get; set; }
//         public string? MobileNo { get; set; }
//     }
//
//   internal class MisSupportWorkLogQueryMultiParamOldssssQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//       : IRequestHandler<MisSupportWorkLogQueryMultiParamOld, UserWorkLogDetailDto>
//   {
//       private readonly IMapper _mapper = mapper;
//      private long _count = 0;
//
//      public async Task<UserWorkLogDetailDto> Handle(MisSupportWorkLogQueryMultiParamOld request, CancellationToken cancellationToken)
//       {
// var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
// var currentDateIST = nowIST.Date;
//
// var startOfDayUTC = request.FromDate ?? currentDateIST;
// var endOfDayUTC = request.ToDate ?? currentDateIST.AddDays(1);
//
// // Define the filter for UserTicketWorkLogActivity
// var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// FilterDefinition<UserTicketWorkLogActivity> filter;
//
// // Handle multiple comma-separated mobile numbers
// if (!string.IsNullOrEmpty(request.MobileNo))
// {
//     var mobileNumbers = request.MobileNo
//         .Split(',')
//         .Select(m => m.Trim())
//         .Where(m => m.Length == 10) // Ensure only valid 10-digit mobile numbers
//         .ToList();
//
//     if (mobileNumbers.Any())
//     {
//         // Find ContactBookIds associated with the given mobile numbers
//         var contactBookIds = applicationDbContext.CrmMstContactBook
//             .AsQueryable()
//             .Where(x => mobileNumbers.Contains(x.CommunicationDetail))
//             .Select(x => x.ContactBookId)
//             .ToList();
//
//         if (contactBookIds.Any())
//         {
//             // Get TicketIds associated with the ContactBookIds
//             var ticketIds = applicationDbContext.CrmSupportTicket
//                 .AsQueryable()
//                 .Where(t => contactBookIds.Contains(t.ContactBookId))
//                 .Select(t => t.TicketId)
//                 .ToList();
//
//             // Update filter to include only logs related to these TicketIds
//             filter = filterBuilder.In(log => log.TicketId, ticketIds);
//         }
//         else
//         {
//             // If no tickets found for the provided mobile numbers, set filter to return no results
//             filter = filterBuilder.Eq(log => log.TicketId, string.Empty);
//         }
//     }
//     else
//     {
//         // If no valid mobile numbers are provided, set filter to return no results
//         filter = filterBuilder.Eq(log => log.TicketId, string.Empty);
//     }
// }
// else
// {
//     // Default filter without MobileNos
//     filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
//              filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
//
//     if (!string.IsNullOrEmpty(request.UserId))
//     {
//         filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
//     }
//
//     if (!string.IsNullOrEmpty(request.OrganizationId))
//     {
//         filter &= filterBuilder.Eq(act => act.OrganizationId, request.OrganizationId);
//     }
//
//     if (!string.IsNullOrEmpty(request.ContactPersonId))
//     {
//         filter &= filterBuilder.Eq(act => act.ContactPersonId, request.ContactPersonId);
//     }
//
//     if (!string.IsNullOrEmpty(request.ContactBookId))
//     {
//         filter &= filterBuilder.Eq(act => act.ContactBookId, request.ContactBookId);
//     }
// }
// var userWorkLogsTask = applicationDbContext.UserTicketWorkLogActivity
//     .Find(filter)
//     .Project(Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
//     {
//         c.ContactBookId,
//         c.OrganizationId,
//         c.ContactPersonId,
//         c.UserId,
//         c.TicketId,
//         c.ActivityDetail,
//         c.WorkActivityStartDateTime,
//         c.WorkActivityEndDateTime,
//         c.SessionId,
//         
//         
//     }))
//     .ToListAsync(cancellationToken);
// var supportActivitiesTask = applicationDbContext.CrmActivity
//     .Find(request.ActivityType != null
//         ? Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP") &
//           Builders<CrmActivityEntity>.Filter.Eq(x => x.LastActivityTypeId, request.ActivityType)
//         : Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
//     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
//     {
//         c.TicketId,
//         c.LastActivityTypeId,
//         c.ActivityRemarks,
//         c.ActivityId,
//         c.SessionId,
//         c.CreatedBy
//     }))
//     .ToListAsync(cancellationToken);
//
// // var supportActivitiesTask = _applicationDbContext.CrmActivity
// //     .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// //     {
// //         c.TicketId,
// //         c.LastActivityTypeId,
// //         c.ActivityRemarks,
// //         c.ActivityId,
// //     }))
// //     .ToListAsync(cancellationToken);
// var filterBuilderSupportTicket = Builders<CrmSupportTicketEntity>.Filter;
// var filterSupportTicket = filterBuilderSupportTicket.Ne(x => x.TicketId, null);
// var supportTicketsTask = applicationDbContext.CrmSupportTicket
//     .Find(filterSupportTicket)
//     .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
//     {
//         c.TicketId,
//         c.UserTicketCode,
//         c.ContactNo,
//         c.ContactPersonId,
//         c.OrganizationId,
//         c.LastActivityTypeId,
//         c.SessionId,
//         c.CreatedBy
//         
//     }))
//     .ToListAsync(cancellationToken);
//
// var mstUsersTask = applicationDbContext.MstSystemUser
//     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
//     .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
//     {
//         c.UserId,
//         c.FirstName,
//     }))
//     .ToListAsync(cancellationToken);
//
// var contactsTask = applicationDbContext.CrmMstContact
//     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//     .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
//     {
//         c.ContactId,
//         c.FirstName,
//     }))
//     .ToListAsync(cancellationToken);
//
// var organizationsTask = applicationDbContext.CrmMstOrganization
//     .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//     .Project(Builders<CrmMstOrganizationEntity>.Projection.Expression(c => new
//     {
//         c.OrganizationId,
//         c.OrganizationName,
//     }))
//     .ToListAsync(cancellationToken);
//
// await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
//
// var userWorkLogs = await userWorkLogsTask;
// var supportActivities = await supportActivitiesTask;
// var supportTickets = await supportTicketsTask;
// var mstUsers = await mstUsersTask;
// var contacts = await contactsTask;
// var organizations = await organizationsTask;
//
// // Set previousEndTime to 10:30 AM IST on the current date
// var previousEndTimeIST = new DateTime(
//     currentDateIST.Year,
//     currentDateIST.Month,
//     currentDateIST.Day,
//     10,  // Hour (10 AM)
//     30,  // Minutes (30)
//     0,   // Seconds (0)
//     DateTimeKind.Unspecified // Use Unspecified for conversion to UTC
// );
// previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(previousEndTimeIST, istTimeZone);
//
// // Order by WorkActivityStartDateTime
// var orderedUserWorkLogs = userWorkLogs
//     .OrderBy(uwl => uwl.WorkActivityStartDateTime)
//     .ToList();
//
// // Calculate time gap between previousEndTime and the start time of the next activity
// var workLogDtos = orderedUserWorkLogs.Select(userWorkLog =>
// {
//     // Handle possible null value for WorkActivityStartDateTime
//     var workActivityStartDateTimeIST = userWorkLog.WorkActivityStartDateTime.HasValue
//         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, istTimeZone)
//         : (DateTime?)null;
//     var workActivityEndDateTimeIST = userWorkLog.WorkActivityEndDateTime.HasValue
//         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone)
//         : (DateTime?)null;
//
//     // Calculate time gap if WorkActivityStartDateTime is not null
//     var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue
//         ? previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
//             ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString(@"hh\:mm\:ss")
//             : null
//         : null;
//
//     // Update previousEndTime to current WorkActivityEndDateTime if available
//     previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;
//
//     var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
//     var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
//     var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
//     var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
//      var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId
//          && a.ActivityId == (userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString()));
//    // var supportActivity = supportActivities.FirstOrDefault(a =>  a.CreatedBy == userWorkLog.UserId);
//
//     return new WorkLogDto
//     {
//         TicketId = userWorkLog.TicketId ?? string.Empty,
//         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
//         ActivityType = supportActivity?.LastActivityTypeId,
//         OrganizationName = organization?.OrganizationName,
//         ContactPerson = contact?.FirstName,
//         UserName = sysUser?.FirstName ?? string.Empty,
//         ActivityStartDate = workActivityStartDateTimeIST?.ToString("dd-MM-yyyy"),
//         ActivityStartTime = workActivityStartDateTimeIST?.ToString("hh:mm:ss tt"),
//         ActivityEndDate = workActivityEndDateTimeIST?.ToString("dd-MM-yyyy"),
//         ActivityEndTime = workActivityEndDateTimeIST?.ToString("hh:mm:ss tt"),
//         CallerNo = supportTicket?.ContactNo,
//         Remarks = supportActivity?.ActivityRemarks,
//         ActivityId = supportActivity?.ActivityId ?? string.Empty,
//         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
//             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
//             : null,
//         TimeGapDifference = timeGap
//     };
// }).ToList();
//
// var sortedByUserActivityTypeCounts = workLogDtos
//     .GroupBy(dto => dto.UserName) // Group by UserName
//     .Select(userGroup => new
//     {
//         UserName = userGroup.Key,
//         ActivityTypes = userGroup
//             .GroupBy(dto => dto.ActivityType) // Group by ActivityType within each user
//             .Select(activityGroup => new
//             {
//                 ActivityType = activityGroup.Key,
//                 Count = activityGroup.Count()
//             })
//             .OrderByDescending(activity => activity.Count) // Order by count in descending
//             .ToList()
//     })
//     .OrderByDescending(user => user.ActivityTypes.Sum(activity => activity.Count)) // Optionally, order users by total count of activities
//     .ToList();
//
// var timeDifferences = workLogDtos
//     .GroupBy(dto => dto.UserName) // Group by UserName
//     .Select(userGroup => new UserWorkLogWorkTimeDtoActivity
//     {
//         UserName = userGroup.Key,
//         TotalTimeDifference = userGroup
//             .Select(dto => dto.TimeDifference)
//             .Where(diff => !string.IsNullOrEmpty(diff)) // Ensure there are no null or empty values
//             .Select(diff => TimeSpan.Parse(diff)) // Convert string to TimeSpan
//             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)), // Sum TimeDifferences
//         TotalTimeGapDifference = userGroup
//             .Select(dto => dto.TimeGapDifference)
//             .Where(gap => !string.IsNullOrEmpty(gap)) // Ensure there are no null or empty values
//             .Select(gap => TimeSpan.Parse(gap)) // Convert string to TimeSpan
//             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)) // Sum TimeGapDifferences
//     })
//     .ToList();
//
// // If you want to flatten the list for easier access, you can do:
// var flattenedSortedByUserActivityTypeCounts = sortedByUserActivityTypeCounts
//     .SelectMany(user => user.ActivityTypes.Select(activity => new UserWorkLogDetailDtoActivity
//     {
//         UserName = user.UserName,
//         ActivityType = activity.ActivityType,
//         Count = activity.Count
//     }))
//     .ToList();
//
//          UserWorkLogDetailDto userWorkLogDetailDto = new UserWorkLogDetailDto();
//          userWorkLogDetailDto.UserWorkLogActivityCount = flattenedSortedByUserActivityTypeCounts.ToList();
//          userWorkLogDetailDto.WorkLogDto = workLogDtos;
//          userWorkLogDetailDto.UserWorkLogWorkTimeDtoActivity = timeDifferences;
//          return userWorkLogDetailDto;
//      }
//      private TimeZoneInfo AppTimeZone => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//  }
// }
// //
// //
// //
// //
// //
// //
// //
// //
// //
// //
// //
// //
// //
// // //
// // // using AutoMapper;
// // // using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
// // // using AvinyeCrm.Support.Application.Shared.Interface;
// // // using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// // // using AvinyeCrm.Support.Domain.Entity.Contact;
// // // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // // using MediatR;
// // // using MongoDB.Driver;
// // //
// // // namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.MisSuportWorkLog
// // // {
// // //     public class MisSupportWorkLogQueryMultiParam : IRequest<UserWorkLogDetailDto>
// // //     {
// // //         public int PageNumber { get; init; } = 1;
// // //         public int PageSize { get; init; } = 100000000;
// // //         public string? UserId { get; set; }
// // //         public string? ActivityType { get; set; }
// // //         public string? ContactPersonId { get; set; }
// // //         public string? OrganizationId { get; set; }
// // //         public string? ContactBookId { get; set; }
// // //         public DateTime? FromDate { get; set; }
// // //         public DateTime? ToDate { get; set; }
// // //         public string? MobileNos { get; set; } // Comma-separated mobile numbers
// // //     }
// // //
// // //     internal class MisSupportWorkLogQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// // //         : IRequestHandler<MisSupportWorkLogQueryMultiParam, UserWorkLogDetailDto>
// // //     {
// // //         private readonly IMapper _mapper = mapper;
// // //
// // //         public async Task<UserWorkLogDetailDto> Handle(MisSupportWorkLogQueryMultiParam request, CancellationToken cancellationToken)
// // //         {
// // //             var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// // //             var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
// // //             var currentDateIST = nowIST.Date;
// // //
// // //             var startOfDayUTC = request.FromDate ?? currentDateIST;
// // //             var endOfDayUTC = request.ToDate ?? currentDateIST.AddDays(1);
// // //
// // //             // Define the filter for UserTicketWorkLogActivity
// // //             var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // //             FilterDefinition<UserTicketWorkLogActivity> filter;
// // //
// // //             // Handle multiple comma-separated mobile numbers
// // //             if (!string.IsNullOrEmpty(request.MobileNos))
// // //             {
// // //                 var mobileNumbers = request.MobileNos
// // //                     .Split(',')
// // //                     .Select(m => m.Trim())
// // //                     .Where(m => m.Length == 10) // Ensure only valid 10-digit mobile numbers
// // //                     .ToList();
// // //
// // //                 if (mobileNumbers.Any())
// // //                 {
// // //                     // Find ContactBookIds associated with the given mobile numbers
// // //                     var contactBookIds = applicationDbContext.CrmMstContactBook
// // //                         .AsQueryable()
// // //                         .Where(x => mobileNumbers.Contains(x.CommunicationDetail))
// // //                         .Select(x => x.ContactBookId)
// // //                         .ToList();
// // //
// // //                     if (contactBookIds.Any())
// // //                     {
// // //                         // Get TicketIds associated with the ContactBookIds
// // //                         var ticketIds = applicationDbContext.CrmSupportTicket
// // //                             .AsQueryable()
// // //                             .Where(t => contactBookIds.Contains(t.ContactBookId))
// // //                             .Select(t => t.TicketId)
// // //                             .ToList();
// // //
// // //                         // Update filter to include only logs related to these TicketIds
// // //                         filter = filterBuilder.In(log => log.TicketId, ticketIds);
// // //                     }
// // //                     else
// // //                     {
// // //                         // If no tickets found for the provided mobile numbers, set filter to return no results
// // //                         filter = filterBuilder.Eq(log => log.TicketId, string.Empty);
// // //                     }
// // //                 }
// // //                 else
// // //                 {
// // //                     // If no valid mobile numbers are provided, set filter to return no results
// // //                     filter = filterBuilder.Eq(log => log.TicketId, string.Empty);
// // //                 }
// // //             }
// // //             else
// // //             {
// // //                 // Default filter without MobileNos
// // //                 filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
// // //                          filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
// // //
// // //                 if (!string.IsNullOrEmpty(request.UserId))
// // //                 {
// // //                     filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
// // //                 }
// // //
// // //                 if (!string.IsNullOrEmpty(request.OrganizationId))
// // //                 {
// // //                     filter &= filterBuilder.Eq(act => act.OrganizationId, request.OrganizationId);
// // //                 }
// // //
// // //                 if (!string.IsNullOrEmpty(request.ContactPersonId))
// // //                 {
// // //                     filter &= filterBuilder.Eq(act => act.ContactPersonId, request.ContactPersonId);
// // //                 }
// // //
// // //                 if (!string.IsNullOrEmpty(request.ContactBookId))
// // //                 {
// // //                     filter &= filterBuilder.Eq(act => act.ContactBookId, request.ContactBookId);
// // //                 }
// // //             }
// // //
// // //             // Fetch data based on the filter
// // //             var userWorkLogsTask = applicationDbContext.UserTicketWorkLogActivity
// // //                 .Find(filter)
// // //                 .Project(Builders<UserTicketWorkLogActivity>.Projection.Expression(c => new
// // //                 {
// // //                     c.ContactBookId,
// // //                     c.OrganizationId,
// // //                     c.ContactPersonId,
// // //                     c.UserId,
// // //                     c.TicketId,
// // //                     c.ActivityDetail,
// // //                     c.WorkActivityStartDateTime,
// // //                     c.WorkActivityEndDateTime,
// // //                 }))
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var supportActivitiesTask = applicationDbContext.CrmActivity
// // //                 .Find(request.ActivityType != null
// // //                     ? Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP") &
// // //                       Builders<CrmActivityEntity>.Filter.Eq(x => x.LastActivityTypeId, request.ActivityType)
// // //                     : Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// // //                 .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// // //                 {
// // //                     c.TicketId,
// // //                     c.LastActivityTypeId,
// // //                     c.ActivityRemarks,
// // //                     c.ActivityId,
// // //                 }))
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var supportTicketsTask = applicationDbContext.CrmSupportTicket
// // //                 .Find(Builders<CrmSupportTicketEntity>.Filter.Ne(x => x.TicketId, null))
// // //                 .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// // //                 {
// // //                     c.TicketId,
// // //                     c.UserTicketCode,
// // //                     c.ContactNo,
// // //                     c.ContactPersonId,
// // //                     c.OrganizationId,
// // //                     c.LastActivityTypeId
// // //                 }))
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var mstUsersTask = applicationDbContext.MstSystemUser
// // //                 .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// // //                 .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
// // //                 {
// // //                     c.UserId,
// // //                     c.FirstName,
// // //                 }))
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var contactsTask = applicationDbContext.CrmMstContact
// // //                 .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// // //                 .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
// // //                 {
// // //                     c.ContactId,
// // //                     c.FirstName,
// // //                 }))
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var organizationsTask = applicationDbContext.CrmMstOrganization
// // //                 .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// // //                 .Project(Builders<CrmMstOrganizationEntity>.Projection.Expression(c => new
// // //                 {
// // //                     c.OrganizationId,
// // //                     c.OrganizationName,
// // //                 }))
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
// // //
// // //             var userWorkLogs = await userWorkLogsTask;
// // //             var supportActivities = await supportActivitiesTask;
// // //             var supportTickets = await supportTicketsTask;
// // //             var mstUsers = await mstUsersTask;
// // //             var contacts = await contactsTask;
// // //             var organizations = await organizationsTask;
// // //
// // //             // Process work logs
// // //             var workLogDtos = userWorkLogs.Select(userWorkLog =>
// // //             {
// // //                 var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// // //                 var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// // //                 var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// // //                 var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// // //
// // //                 return new WorkLogDto
// // //                 {
// // //                     TicketId = userWorkLog.TicketId ?? string.Empty,
// // //                     TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// // //                     OrganizationName = organization?.OrganizationName,
// // //                     ContactPerson = contact?.FirstName,
// // //                     UserName = sysUser?.FirstName ?? string.Empty,
// // //                     ActivityStartDate = userWorkLog.WorkActivityStartDateTime?.ToString("dd-MM-yyyy"),
// // //                     ActivityEndDate = userWorkLog.WorkActivityEndDateTime?.ToString("dd-MM-yyyy"),
// // //                 };
// // //             }).ToList();
// // //
// // //             return new UserWorkLogDetailDto
// // //             {
// // //                 WorkLogDto = workLogDtos
// // //             };
// // //         }
// // //     }
