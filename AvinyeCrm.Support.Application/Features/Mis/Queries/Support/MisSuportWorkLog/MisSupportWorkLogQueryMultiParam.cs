// // //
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
// // //     public class MisSupportWorkLogQueryMultiParamOld : IRequest<UserWorkLogDetailDto>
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
// // //         public string? MobileNo { get; set; }
// // //     }
// // //
// // //   internal class MisSupportWorkLogQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// // //       : IRequestHandler<MisSupportWorkLogQueryMultiParamOld, UserWorkLogDetailDto>
// // //   {
// // //       private readonly IMapper _mapper = mapper;
// // //      private long _count = 0;
// // //
// // //      public async Task<UserWorkLogDetailDto> Handle(MisSupportWorkLogQueryMultiParamOld request, CancellationToken cancellationToken)
// // //       {
// // // var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// // // var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
// // // var currentDateIST = nowIST.Date;
// // //
// // // var startOfDayUTC = request.FromDate ?? currentDateIST;
// // // var endOfDayUTC = request.ToDate ?? currentDateIST.AddDays(1);
// // //
// // // // Define the filter for UserTicketWorkLogActivity
// // // var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // // FilterDefinition<UserTicketWorkLogActivity> filter;
// // //
// // // // Handle multiple comma-separated mobile numbers
// // // if (!string.IsNullOrEmpty(request.MobileNo))
// // // {
// // //     var mobileNumbers = request.MobileNo
// // //         .Split(',')
// // //         .Select(m => m.Trim())
// // //         .Where(m => m.Length == 10) // Ensure only valid 10-digit mobile numbers
// // //         .ToList();
// // //
// // //     if (mobileNumbers.Any())
// // //     {
// // //         // Find ContactBookIds associated with the given mobile numbers
// // //         var contactBookIds = applicationDbContext.CrmMstContactBook
// // //             .AsQueryable()
// // //             .Where(x => mobileNumbers.Contains(x.CommunicationDetail))
// // //             .Select(x => x.ContactBookId)
// // //             .ToList();
// // //
// // //         if (contactBookIds.Any())
// // //         {
// // //             // Get TicketIds associated with the ContactBookIds
// // //             var ticketIds = applicationDbContext.CrmSupportTicket
// // //                 .AsQueryable()
// // //                 .Where(t => contactBookIds.Contains(t.ContactBookId))
// // //                 .Select(t => t.TicketId)
// // //                 .ToList();
// // //
// // //             // Update filter to include only logs related to these TicketIds
// // //             filter = filterBuilder.In(log => log.TicketId, ticketIds);
// // //         }
// // //         else
// // //         {
// // //             // If no tickets found for the provided mobile numbers, set filter to return no results
// // //             filter = filterBuilder.Eq(log => log.TicketId, string.Empty);
// // //         }
// // //     }
// // //     else
// // //     {
// // //         // If no valid mobile numbers are provided, set filter to return no results
// // //         filter = filterBuilder.Eq(log => log.TicketId, string.Empty);
// // //     }
// // // }
// // // else
// // // {
// // //     // Default filter without MobileNos
// // //     filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
// // //              filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
// // //
// // //     if (!string.IsNullOrEmpty(request.UserId))
// // //     {
// // //         filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
// // //     }
// // //
// // //     if (!string.IsNullOrEmpty(request.OrganizationId))
// // //     {
// // //         filter &= filterBuilder.Eq(act => act.OrganizationId, request.OrganizationId);
// // //     }
// // //
// // //     if (!string.IsNullOrEmpty(request.ContactPersonId))
// // //     {
// // //         filter &= filterBuilder.Eq(act => act.ContactPersonId, request.ContactPersonId);
// // //     }
// // //
// // //     if (!string.IsNullOrEmpty(request.ContactBookId))
// // //     {
// // //         filter &= filterBuilder.Eq(act => act.ContactBookId, request.ContactBookId);
// // //     }
// // // }
// // // var userWorkLogsTask = applicationDbContext.UserTicketWorkLogActivity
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
// // //         c.SessionId,
// // //         
// // //         
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // // var supportActivitiesTask = applicationDbContext.CrmActivity
// // //     .Find(request.ActivityType != null
// // //         ? Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP") &
// // //           Builders<CrmActivityEntity>.Filter.Eq(x => x.LastActivityTypeId, request.ActivityType)
// // //         : Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// // //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// // //     {
// // //         c.TicketId,
// // //         c.LastActivityTypeId,
// // //         c.ActivityRemarks,
// // //         c.ActivityId,
// // //         c.SessionId,
// // //         c.CreatedBy
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // // var supportActivitiesTask = _applicationDbContext.CrmActivity
// // // //     .Find(Builders<CrmActivityEntity>.Filter.Eq(x => x.ActivitySourceId, "WEB_APP"))
// // // //     .Project(Builders<CrmActivityEntity>.Projection.Expression(c => new
// // // //     {
// // // //         c.TicketId,
// // // //         c.LastActivityTypeId,
// // // //         c.ActivityRemarks,
// // // //         c.ActivityId,
// // // //     }))
// // // //     .ToListAsync(cancellationToken);
// // // var filterBuilderSupportTicket = Builders<CrmSupportTicketEntity>.Filter;
// // // var filterSupportTicket = filterBuilderSupportTicket.Ne(x => x.TicketId, null);
// // // var supportTicketsTask = applicationDbContext.CrmSupportTicket
// // //     .Find(filterSupportTicket)
// // //     .Project(Builders<CrmSupportTicketEntity>.Projection.Expression(c => new
// // //     {
// // //         c.TicketId,
// // //         c.UserTicketCode,
// // //         c.ContactNo,
// // //         c.ContactPersonId,
// // //         c.OrganizationId,
// // //         c.LastActivityTypeId,
// // //         c.SessionId,
// // //         c.CreatedBy
// // //         
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var mstUsersTask = applicationDbContext.MstSystemUser
// // //     .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// // //     .Project(Builders<MstSystemUserEntity>.Projection.Expression(c => new
// // //     {
// // //         c.UserId,
// // //         c.FirstName,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var contactsTask = applicationDbContext.CrmMstContact
// // //     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// // //     .Project(Builders<CrmMstContactEntity>.Projection.Expression(c => new
// // //     {
// // //         c.ContactId,
// // //         c.FirstName,
// // //     }))
// // //     .ToListAsync(cancellationToken);
// // //
// // // var organizationsTask = applicationDbContext.CrmMstOrganization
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
// // // // Set previousEndTime to 10:30 AM IST on the current date
// // // var previousEndTimeIST = new DateTime(
// // //     currentDateIST.Year,
// // //     currentDateIST.Month,
// // //     currentDateIST.Day,
// // //     10,  // Hour (10 AM)
// // //     30,  // Minutes (30)
// // //     0,   // Seconds (0)
// // //     DateTimeKind.Unspecified // Use Unspecified for conversion to UTC
// // // );
// // // previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(previousEndTimeIST, istTimeZone);
// // //
// // // // Order by WorkActivityStartDateTime
// // // var orderedUserWorkLogs = userWorkLogs
// // //     .OrderBy(uwl => uwl.WorkActivityStartDateTime)
// // //     .ToList();
// // //
// // // // Calculate time gap between previousEndTime and the start time of the next activity
// // // var workLogDtos = orderedUserWorkLogs.Select(userWorkLog =>
// // // {
// // //     // Handle possible null value for WorkActivityStartDateTime
// // //     var workActivityStartDateTimeIST = userWorkLog.WorkActivityStartDateTime.HasValue
// // //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, istTimeZone)
// // //         : (DateTime?)null;
// // //     var workActivityEndDateTimeIST = userWorkLog.WorkActivityEndDateTime.HasValue
// // //         ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone)
// // //         : (DateTime?)null;
// // //
// // //     // Calculate time gap if WorkActivityStartDateTime is not null
// // //     var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue
// // //         ? previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
// // //             ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString(@"hh\:mm\:ss")
// // //             : null
// // //         : null;
// // //
// // //     // Update previousEndTime to current WorkActivityEndDateTime if available
// // //     previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;
// // //
// // //     var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// // //     var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// // //     var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// // //     var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// // //      var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId
// // //          && a.ActivityId == (userWorkLog.ActivityDetail?.FirstOrDefault()?.ActivityActivityId ?? Guid.Empty.ToString()));
// // //    // var supportActivity = supportActivities.FirstOrDefault(a =>  a.CreatedBy == userWorkLog.UserId);
// // //
// // //     return new WorkLogDto
// // //     {
// // //         TicketId = userWorkLog.TicketId ?? string.Empty,
// // //         TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// // //         ActivityType = supportActivity?.LastActivityTypeId,
// // //         OrganizationName = organization?.OrganizationName,
// // //         ContactPerson = contact?.FirstName,
// // //         UserName = sysUser?.FirstName ?? string.Empty,
// // //         ActivityStartDate = workActivityStartDateTimeIST?.ToString("dd-MM-yyyy"),
// // //         ActivityStartTime = workActivityStartDateTimeIST?.ToString("hh:mm:ss tt"),
// // //         ActivityEndDate = workActivityEndDateTimeIST?.ToString("dd-MM-yyyy"),
// // //         ActivityEndTime = workActivityEndDateTimeIST?.ToString("hh:mm:ss tt"),
// // //         CallerNo = supportTicket?.ContactNo,
// // //         Remarks = supportActivity?.ActivityRemarks,
// // //         ActivityId = supportActivity?.ActivityId ?? string.Empty,
// // //         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
// // //             ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
// // //             : null,
// // //         TimeGapDifference = timeGap
// // //     };
// // // }).ToList();
// // //
// // // var sortedByUserActivityTypeCounts = workLogDtos
// // //     .GroupBy(dto => dto.UserName) // Group by UserName
// // //     .Select(userGroup => new
// // //     {
// // //         UserName = userGroup.Key,
// // //         ActivityTypes = userGroup
// // //             .GroupBy(dto => dto.ActivityType) // Group by ActivityType within each user
// // //             .Select(activityGroup => new
// // //             {
// // //                 ActivityType = activityGroup.Key,
// // //                 Count = activityGroup.Count()
// // //             })
// // //             .OrderByDescending(activity => activity.Count) // Order by count in descending
// // //             .ToList()
// // //     })
// // //     .OrderByDescending(user => user.ActivityTypes.Sum(activity => activity.Count)) // Optionally, order users by total count of activities
// // //     .ToList();
// // //
// // // var timeDifferences = workLogDtos
// // //     .GroupBy(dto => dto.UserName) // Group by UserName
// // //     .Select(userGroup => new UserWorkLogWorkTimeDtoActivity
// // //     {
// // //         UserName = userGroup.Key,
// // //         TotalTimeDifference = userGroup
// // //             .Select(dto => dto.TimeDifference)
// // //             .Where(diff => !string.IsNullOrEmpty(diff)) // Ensure there are no null or empty values
// // //             .Select(diff => TimeSpan.Parse(diff)) // Convert string to TimeSpan
// // //             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)), // Sum TimeDifferences
// // //         TotalTimeGapDifference = userGroup
// // //             .Select(dto => dto.TimeGapDifference)
// // //             .Where(gap => !string.IsNullOrEmpty(gap)) // Ensure there are no null or empty values
// // //             .Select(gap => TimeSpan.Parse(gap)) // Convert string to TimeSpan
// // //             .Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)) // Sum TimeGapDifferences
// // //     })
// // //     .ToList();
// // //
// // // // If you want to flatten the list for easier access, you can do:
// // // var flattenedSortedByUserActivityTypeCounts = sortedByUserActivityTypeCounts
// // //     .SelectMany(user => user.ActivityTypes.Select(activity => new UserWorkLogDetailDtoActivity
// // //     {
// // //         UserName = user.UserName,
// // //         ActivityType = activity.ActivityType,
// // //         Count = activity.Count
// // //     }))
// // //     .ToList();
// // //
// // //          UserWorkLogDetailDto userWorkLogDetailDto = new UserWorkLogDetailDto();
// // //          userWorkLogDetailDto.UserWorkLogActivityCount = flattenedSortedByUserActivityTypeCounts.ToList();
// // //          userWorkLogDetailDto.WorkLogDto = workLogDtos;
// // //          userWorkLogDetailDto.UserWorkLogWorkTimeDtoActivity = timeDifferences;
// // //          return userWorkLogDetailDto;
// // //      }
// // //      private TimeZoneInfo AppTimeZone => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// // //  }
// // // }
// // //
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
// // //         public int PageSize { get; init; } = 100;  // Use pagination
// // //         public string? UserId { get; set; }
// // //         public string? ActivityType { get; set; }
// // //         public string? ContactPersonId { get; set; }
// // //         public string? OrganizationId { get; set; }
// // //         public string? ContactBookId { get; set; }
// // //         public DateTime? FromDate { get; set; }
// // //         public DateTime? ToDate { get; set; }
// // //         public string? MobileNo { get; set; }
// // //     }
// // //
// // //     internal class MisSupportWorkLogQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// // //         : IRequestHandler<MisSupportWorkLogQueryMultiParam, UserWorkLogDetailDto>
// // //     {
// // //         private readonly IMapper _mapper = mapper;
// // //         private readonly IMongoCollection<UserTicketWorkLogActivity> _userTicketWorkLogActivity = applicationDbContext.UserTicketWorkLogActivity;
// // //         private readonly IMongoCollection<CrmActivityEntity> _crmActivity = applicationDbContext.CrmActivity;
// // //         private readonly IMongoCollection<UserWorkLogEntity> _userWorkLog = applicationDbContext.UserWorkLog;
// // //         private readonly IMongoCollection<CrmSupportTicketEntity> _crmSupportTicket = applicationDbContext.CrmSupportTicket;
// // //         private readonly IMongoCollection<MstSystemUserEntity> _mstSystemUser = applicationDbContext.MstSystemUser;
// // //         private readonly IMongoCollection<CrmMstContactEntity> _crmMstContact = applicationDbContext.CrmMstContact;
// // //         private readonly IMongoCollection<CrmMstOrganizationEntity> _crmMstOrganization = applicationDbContext.CrmMstOrganization;
// // //         private readonly IMongoCollection<CrmMstContactBookEntity> _crmMstContactBook = applicationDbContext.CrmMstContactBook;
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
// // //             var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
// // //             var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
// // //                          filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
// // //
// // //             if (!string.IsNullOrEmpty(request.UserId))
// // //                 filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
// // //
// // //             if (!string.IsNullOrEmpty(request.OrganizationId))
// // //                 filter &= filterBuilder.Eq(act => act.OrganizationId, request.OrganizationId);
// // //
// // //             if (!string.IsNullOrEmpty(request.ContactPersonId))
// // //                 filter &= filterBuilder.Eq(act => act.ContactPersonId, request.ContactPersonId);
// // //
// // //             if (!string.IsNullOrEmpty(request.ContactBookId))
// // //                 filter &= filterBuilder.Eq(act => act.ContactBookId, request.ContactBookId);
// // //
// // //             // Efficient Mobile Numbers Handling
// // //             List<string> ticketIds = new();
// // //             if (!string.IsNullOrEmpty(request.MobileNo))
// // //             {
// // //                 var mobileNumbers = request.MobileNo.Split(',')
// // //                     .Select(m => m.Trim())
// // //                     .Where(m => m.Length == 10)
// // //                     .ToList();
// // //
// // //                 if (mobileNumbers.Any())
// // //                 {
// // //                     var contactBookIds = await _crmMstContactBook
// // //                         .Find(x => mobileNumbers.Contains(x.CommunicationDetail))
// // //                         .Project(x => x.ContactBookId)
// // //                         .ToListAsync(cancellationToken);
// // //
// // //                     if (contactBookIds.Any())
// // //                     {
// // //                         ticketIds = await _crmSupportTicket
// // //                             .Find(t => contactBookIds.Contains(t.ContactBookId))
// // //                             .Project(t => t.TicketId)
// // //                             .ToListAsync(cancellationToken);
// // //
// // //                         filter &= filterBuilder.In(log => log.TicketId, ticketIds);
// // //                     }
// // //                 }
// // //             }
// // //
// // //             // Fetch Data in Parallel with Projections
// // //             var userWorkLogsTask = _userTicketWorkLogActivity
// // //                 .Find(filter)
// // //                 .Limit(request.PageSize) // Pagination
// // //                 .Project(x => new
// // //                 {
// // //                     x.TicketId,
// // //                     x.UserId,
// // //                     x.WorkActivityStartDateTime,
// // //                     x.WorkActivityEndDateTime,
// // //                     x.SessionId,
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var supportTicketsTask = _crmSupportTicket
// // //                 .Find(Builders<CrmSupportTicketEntity>.Filter.In(x => x.TicketId, ticketIds))
// // //                 .Project(x => new
// // //                 {
// // //                     x.TicketId,
// // //                     x.UserTicketCode,
// // //                     x.ContactNo,
// // //                     x.ContactPersonId,
// // //                     x.OrganizationId
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var supportActivitiesTask = _crmActivity
// // //                 .Find(Builders<CrmActivityEntity>.Filter.In(x => x.TicketId, ticketIds))
// // //                 .Project(x => new
// // //                 {
// // //                     x.TicketId,
// // //                     x.LastActivityTypeId,
// // //                     x.ActivityRemarks,
// // //                     x.ActivityId
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //             
// // //             var userWorkLogTask = _userWorkLog
// // //                 .Find(Builders<UserWorkLogEntity>.Filter.In(x => x.TicketId, ticketIds))
// // //                 .Project(x => new
// // //                 {
// // //                     x.TicketId,
// // //                     x.EndTicketActivityTypeId,
// // //                     x.ActivitySessionId,
// // //                     x.CreatedBy,
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var mstUsersTask = _mstSystemUser
// // //                 .Find(Builders<MstSystemUserEntity>.Filter.Empty)
// // //                 .Project(x => new
// // //                 {
// // //                     x.UserId,
// // //                     x.FirstName
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var contactsTask = _crmMstContact
// // //                 .Find(Builders<CrmMstContactEntity>.Filter.Empty)
// // //                 .Project(x => new
// // //                 {
// // //                     x.ContactId,
// // //                     x.FirstName
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             var organizationsTask = _crmMstOrganization
// // //                 .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
// // //                 .Project(x => new
// // //                 {
// // //                     x.OrganizationId,
// // //                     x.OrganizationName
// // //                 })
// // //                 .ToListAsync(cancellationToken);
// // //
// // //             await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask,userWorkLogTask);
// // //
// // //             var userWorkLogs = await userWorkLogsTask;
// // //             var supportActivities = await supportActivitiesTask;
// // //             var supportTickets = await supportTicketsTask;
// // //             var mstUsers = await mstUsersTask;
// // //             var contacts = await contactsTask;
// // //             var organizations = await organizationsTask;
// // //             var userWorkLogDetail = await userWorkLogTask;
// // //
// // //             // Data Mapping
// // //             var workLogDtos = userWorkLogs.Select(userWorkLog =>
// // //             {
// // //                 var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
// // //                 var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
// // //                 var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
// // //                 var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
// // //                 var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId);
// // //                 var userWorkLogt = userWorkLogDetail.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId && a.CreatedBy==userWorkLog.UserId && a.ActivitySessionId==userWorkLog.SessionId );
// // //
// // //                 return new WorkLogDto
// // //                 {
// // //                     TicketId = userWorkLog.TicketId ?? string.Empty,
// // //                     TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
// // //                     ActivityType = supportActivity?.LastActivityTypeId,
// // //                     OrganizationName = organization?.OrganizationName,
// // //                     ContactPerson = contact?.FirstName,
// // //                     UserName = sysUser?.FirstName ?? string.Empty,
// // //                     CallerNo = supportTicket?.ContactNo,
// // //                     Remarks = supportActivity?.ActivityRemarks
// // //                 };
// // //             }).ToList();
// // //
// // //             return new UserWorkLogDetailDto
// // //             {
// // //                 WorkLogDto = workLogDtos
// // //             };
// // //         }
// // //     }
// // //}
// //
// //
// //
// //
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
//     public class MisSupportWorkLogQueryMultiParam : IRequest<UserWorkLogDetailDto>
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
//   internal class MisSupportWorkLogQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//       : IRequestHandler<MisSupportWorkLogQueryMultiParam, UserWorkLogDetailDto>
//   {
//       private readonly IMapper _mapper = mapper;
//      private long _count = 0;
//
//      public async Task<UserWorkLogDetailDto> Handle(MisSupportWorkLogQueryMultiParam request, CancellationToken cancellationToken)
//       {
//            var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//             var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
//             var currentDateIST = nowIST.Date;
//
//             var startOfDayUTC = request.FromDate ?? currentDateIST;
//             var endOfDayUTC = request.ToDate ?? currentDateIST.AddDays(1);
//
//             var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
//             var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
//                          filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);
//
//             if (!string.IsNullOrEmpty(request.UserId))
//                 filter &= filterBuilder.Eq(user => user.UserId, request.UserId);
//
//             if (!string.IsNullOrEmpty(request.OrganizationId))
//                 filter &= filterBuilder.Eq(act => act.OrganizationId, request.OrganizationId);
//
//             if (!string.IsNullOrEmpty(request.ContactPersonId))
//                 filter &= filterBuilder.Eq(act => act.ContactPersonId, request.ContactPersonId);
//
//             if (!string.IsNullOrEmpty(request.ContactBookId))
//                 filter &= filterBuilder.Eq(act => act.ContactBookId, request.ContactBookId);
//
//             // **Determine ticketIds based on MobileNo**
//             List<string?> ticketIds = new();
//             if (!string.IsNullOrEmpty(request.MobileNo))
//             {
//                 var mobileNumbers = request.MobileNo.Split(',')
//                     .Select(m => m.Trim())
//                     .Where(m => m.Length == 10)
//                     .ToList();
//
//                 if (mobileNumbers.Any())
//                 {
//                     var contactBookIds = await applicationDbContext.CrmMstContactBook
//                         .Find(x => mobileNumbers.Contains(x.CommunicationDetail))
//                         .Project(x => x.ContactBookId)
//                         .ToListAsync(cancellationToken);
//
//                     if (contactBookIds.Any())
//                     {
//                         ticketIds = (await applicationDbContext.CrmSupportTicket
//                             .Find(t => contactBookIds.Contains(t.ContactBookId))
//                             .Project(t => t.TicketId)
//                             .ToListAsync(cancellationToken))!;
//                     }
//                 }
//             }
//             else
//             {
//                 // **Get unique TicketIds from UserTicketWorkLogActivity if MobileNo is NOT provided**
//                 ticketIds = await applicationDbContext.UserTicketWorkLogActivity
//                     .Find(filter)
//                     .Project(x => x.TicketId)
//                     .ToListAsync(cancellationToken);
//                
//             }
//
//             // Apply TicketId filter if any ticketIds are available
//             if (ticketIds.Any())
//                 filter &= filterBuilder.In(log => log.TicketId, ticketIds);
//
//             // **Parallel Queries with Projections**
//             var userWorkLogsTask = applicationDbContext.UserTicketWorkLogActivity
//                 .Find(filter)
//                 .Limit(request.PageSize)
//                 .Project(x => new
//                 {
//                     x.TicketId,
//                     x.UserId,
//                     x.WorkActivityStartDateTime,
//                     x.WorkActivityEndDateTime,
//                     x.ActivityDetail,
//                     x.SessionId,
//                 })
//                 .ToListAsync(cancellationToken);
//              // var userWorkLogTask = applicationDbContext.UserWorkLog
//              //     .Find(Builders<UserWorkLogEntity>.Filter.In(x => x.TicketId, ticketIds))
//              //     .Project(x => new
//              //     {
//              //         x.TicketId,
//              //         x.EndTicketActivityTypeId,
//              //         x.ActivitySessionId,
//              //         x.CreatedBy,
//              //     })
//              //     .ToListAsync(cancellationToken);
//              // var userTicketWorkLogTask = applicationDbContext.UserTicketWorkLogActivity
//              //     .Find(Builders<UserTicketWorkLogActivity>.Filter.In(x => x.TicketId, ticketIds))
//              //     .Project(x => new
//              //     {
//              //         x.TicketId,
//              //         x.ActivityDetail[0].ActivityTypeCode,
//              //         x.UserId,
//              //         x.WorkActivityStartDateTime,
//              //         x.WorkLogUniqId
//              //     })
//              //     .ToListAsync(cancellationToken);
//             var supportTicketsTask = applicationDbContext.CrmSupportTicket
//                 .Find(Builders<CrmSupportTicketEntity>.Filter.In(x => x.TicketId, ticketIds))
//                 .Project(x => new
//                 {
//                     x.TicketId,
//                     x.UserTicketCode,
//                     x.ContactNo,
//                     x.ContactPersonId,
//                     x.OrganizationId
//                 })
//                 .ToListAsync(cancellationToken);
//
//             var supportActivitiesTask = applicationDbContext.CrmActivity
//                 .Find(Builders<CrmActivityEntity>.Filter.In(x => x.TicketId, ticketIds))
//                 .Project(x => new
//                 {
//                     x.TicketId,
//                     x.LastActivityTypeId,
//                     x.ActivityRemarks,
//                     x.ActivityId
//                 })
//                 .ToListAsync(cancellationToken);
//
//             var mstUsersTask = applicationDbContext.MstSystemUser
//                 .Find(Builders<MstSystemUserEntity>.Filter.Empty)
//                 .Project(x => new
//                 {
//                     x.UserId,
//                     x.FirstName
//                 })
//                 .ToListAsync(cancellationToken);
//
//             var contactsTask = applicationDbContext.CrmMstContact
//                 .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//                 .Project(x => new
//                 {
//                     x.ContactId,
//                     x.FirstName
//                 })
//                 .ToListAsync(cancellationToken);
//
//             var organizationsTask = applicationDbContext.CrmMstOrganization
//                 .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
//                 .Project(x => new
//                 {
//                     x.OrganizationId,
//                     x.OrganizationName
//                 })
//                 .ToListAsync(cancellationToken);
//
//             await Task.WhenAll(userWorkLogsTask, supportActivitiesTask, supportTicketsTask, mstUsersTask, contactsTask, organizationsTask);
//
//             var userWorkLogs = await userWorkLogsTask;
//             var supportActivities = await supportActivitiesTask;
//             var supportTickets = await supportTicketsTask;
//             var mstUsers = await mstUsersTask;
//             var contacts = await contactsTask;
//             var organizations = await organizationsTask;
//             // var userWorkLogDetail = await userWorkLogTask;
//             // var userTicketWorkLogDetail = await userTicketWorkLogTask;
//             var previousEndTimeIST = new DateTime(
//                 currentDateIST.Year,
//                 currentDateIST.Month,
//                 currentDateIST.Day,
//                 10,  // Hour (10 AM)
//                 30,  // Minutes (30)
//                 0,   // Seconds (0)
//                 DateTimeKind.Unspecified // Use Unspecified for conversion to UTC
//             );
//             previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(previousEndTimeIST, istTimeZone);
//             // **Data Mapping**
//             var workLogDtos = userWorkLogs.Select(userWorkLog =>
//             {
//                 var workActivityStartDateTimeIST = userWorkLog.WorkActivityStartDateTime.HasValue
//                     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityStartDateTime.Value, istTimeZone)
//                     : (DateTime?)null;
//                 var workActivityEndDateTimeIST = userWorkLog.WorkActivityEndDateTime.HasValue
//                     ? TimeZoneInfo.ConvertTimeFromUtc(userWorkLog.WorkActivityEndDateTime.Value, istTimeZone)
//                     : (DateTime?)null;
//                 var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue
//                     ? previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
//                         ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString(@"hh\:mm\:ss")
//                         : null
//                     : null;
//                 var sysUser = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
//                 var supportTicket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
//                 var contact = contacts.FirstOrDefault(c => c.ContactId == supportTicket?.ContactPersonId);
//                 var organization = organizations.FirstOrDefault(o => o.OrganizationId == supportTicket?.OrganizationId);
//                 var supportActivity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId && a.LastActivityTypeId == request.ActivityType);
//                 //var userWorkLogActivity = userWorkLogDetail.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId && a.CreatedBy==userWorkLog.UserId);
//                // var userWorkLogActivity = userTicketWorkLogDetail .FirstOrDefault(a => a.TicketId == userWorkLog.TicketId && a.UserId==userWorkLog.UserId);
//                 return new WorkLogDto
//                 {
//                     TicketId = userWorkLog.TicketId ?? string.Empty,
//                     TicketNo = supportTicket?.UserTicketCode ?? string.Empty,
//                     ActivityType = (userWorkLog?.ActivityDetail!).Select(x=>x.ActivityTypeCode).FirstOrDefault(),
//                    //ActivityType= userWorkLog.
//                     // ActivityType = userWorkLogActivity?.ActivityDetail?.ToString().Replace(" ", "_").ToUpper() switch
//                     // {
//                     //     "CLOSED_BY_ADMIN" => "CLOSE_BY_ADMIN",
//                     //     "SKIP" => "TICKET_SKIP",
//                     //     "TICKET_CLOSED"=>"CLOSE_BY_ADMIN",
//                     //     "Not Assigned"=>"Not Assigned",
//                     //     var other => other
//                     // },
//                     OrganizationName = organization?.OrganizationName,
//                     ContactPerson = contact?.FirstName,
//                     UserName = sysUser?.FirstName ?? string.Empty,
//                     CallerNo = supportTicket?.ContactNo,
//                     ActivityStartDate = workActivityStartDateTimeIST?.ToString("dd-MM-yyyy"),
//                     ActivityStartTime = workActivityStartDateTimeIST?.ToString("hh:mm:ss tt"),
//                     ActivityEndDate = workActivityEndDateTimeIST?.ToString("dd-MM-yyyy"),
//                     ActivityEndTime = workActivityEndDateTimeIST?.ToString("hh:mm:ss tt"),
//                  
//                              Remarks = supportActivity?.ActivityRemarks,
//          ActivityId = supportActivity?.ActivityId ?? string.Empty,
//          TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
//              ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString(@"hh\:mm\:ss")
//              : null,
//          TimeGapDifference = timeGap
//                 };
//             }).ToList();
//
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

using AutoMapper;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.MIS.Support;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.MisSuportWorkLog
{
    public class MisSupportWorkLogQueryMultiParam : IRequest<UserWorkLogDetailDto>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 100000000;
        public string? UserId { get; set; }
        public string? ActivityType { get; set; }
        public string? ContactPersonId { get; set; }
        public string? OrganizationId { get; set; }
        public string? ContactBookId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? MobileNo { get; set; }
    }

    internal class MisSupportWorkLogQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<MisSupportWorkLogQueryMultiParam, UserWorkLogDetailDto>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<UserWorkLogDetailDto> Handle(MisSupportWorkLogQueryMultiParam request, CancellationToken cancellationToken)
        {
            try
            {
                var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                var nowIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istTimeZone);
                var currentDateIST = nowIST.Date;

                var startOfDayUTC = request.FromDate ?? currentDateIST;
                var endOfDayUTC = request.ToDate ?? currentDateIST.AddDays(1);

                var filterBuilder = Builders<UserTicketWorkLogActivity>.Filter;
                var filter = filterBuilder.Gte(user => user.WorkActivityStartDateTime, startOfDayUTC) &
                             filterBuilder.Lt(user => user.WorkActivityStartDateTime, endOfDayUTC);

                if (!string.IsNullOrEmpty(request.UserId))
                    filter &= filterBuilder.Eq(user => user.UserId, request.UserId);

                if (!string.IsNullOrEmpty(request.OrganizationId))
                    filter &= filterBuilder.Eq(act => act.OrganizationId, request.OrganizationId);

                if (!string.IsNullOrEmpty(request.ContactPersonId))
                    filter &= filterBuilder.Eq(act => act.ContactPersonId, request.ContactPersonId);

                if (!string.IsNullOrEmpty(request.ContactBookId))
                    filter &= filterBuilder.Eq(act => act.ContactBookId, request.ContactBookId);

                // Exclude records where ActivityDetail is null or empty
                filter &= filterBuilder.And(
                    filterBuilder.Ne(x => x.ActivityDetail, null),
                    filterBuilder.Not(filterBuilder.Size(x => x.ActivityDetail, 0))
                );

                List<string?> ticketIds = new();
                if (!string.IsNullOrEmpty(request.MobileNo))
                {
                    var mobileNumbers = request.MobileNo.Split(',')
                        .Select(m => m.Trim())
                        .Where(m => m.Length == 10)
                        .ToList();

                    if (mobileNumbers.Any())
                    {
                        var contactBookIds = await applicationDbContext.CrmMstContactBook
                            .Find(x => mobileNumbers.Contains(x.CommunicationDetail))
                            .Project(x => x.ContactBookId)
                            .ToListAsync(cancellationToken);

                        if (contactBookIds.Any())
                        {
                            ticketIds = (await applicationDbContext.CrmSupportTicket
                                .Find(t => contactBookIds.Contains(t.ContactBookId))
                                .Project(t => t.TicketId)
                                .ToListAsync(cancellationToken))!;
                        }
                    }
                }
                else
                {
                    ticketIds = await applicationDbContext.UserTicketWorkLogActivity
                        .Find(filter)
                        .Project(x => x.TicketId)
                        .ToListAsync(cancellationToken);
                }

                if (ticketIds.Any())
                    filter &= filterBuilder.In(log => log.TicketId, ticketIds);

                var userWorkLogs = await applicationDbContext.UserTicketWorkLogActivity
                    .Find(filter)
                    .Limit(request.PageSize)
                    .Project(x => new
                    {
                        x.TicketId,
                        x.UserId,
                        x.WorkActivityStartDateTime,
                        x.WorkActivityEndDateTime,
                        x.ActivityDetail,
                        x.SessionId,
                    })
                    .ToListAsync(cancellationToken);

                var supportTickets = await applicationDbContext.CrmSupportTicket
                    .Find(Builders<CrmSupportTicketEntity>.Filter.In(x => x.TicketId, ticketIds))
                    .Project(x => new { x.TicketId, x.UserTicketCode, x.ContactNo, x.ContactPersonId, x.OrganizationId })
                    .ToListAsync(cancellationToken);

                var supportActivities = await applicationDbContext.CrmActivity
                    .Find(Builders<CrmActivityEntity>.Filter.In(x => x.TicketId, ticketIds))
                    .Project(x => new { x.TicketId, x.LastActivityTypeId, x.ActivityRemarks, x.ActivityId })
                    .ToListAsync(cancellationToken);

                var mstUsers = await applicationDbContext.MstSystemUser
                    .Find(Builders<MstSystemUserEntity>.Filter.Empty)
                    .Project(x => new { x.UserId, x.FirstName })
                    .ToListAsync(cancellationToken);

                var contacts = await applicationDbContext.CrmMstContact
                    .Find(Builders<CrmMstContactEntity>.Filter.Empty)
                    .Project(x => new { x.ContactId, x.FirstName })
                    .ToListAsync(cancellationToken);

                var organizations = await applicationDbContext.CrmMstOrganization
                    .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
                    .Project(x => new { x.OrganizationId, x.OrganizationName })
                    .ToListAsync(cancellationToken);

                var previousEndTimeIST = TimeZoneInfo.ConvertTimeToUtc(new DateTime(currentDateIST.Year, currentDateIST.Month, currentDateIST.Day, 10, 30, 0), istTimeZone);

                // var workLogDtos = userWorkLogs.Select(userWorkLog =>
                // {
                //     var startIST = userWorkLog.WorkActivityStartDateTime?.ToLocalTime();
                //     var endIST = userWorkLog.WorkActivityEndDateTime?.ToLocalTime();
                //     var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue && previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
                //         ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString("hh\\:mm\\:ss")
                //         : null;
                //
                //     previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;
                //
                //     var user = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
                //     var ticket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
                //     var contact = contacts.FirstOrDefault(c => c.ContactId == ticket?.ContactPersonId);
                //     var org = organizations.FirstOrDefault(o => o.OrganizationId == ticket?.OrganizationId);
                //     var activity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId && a.LastActivityTypeId == request.ActivityType);
                //
                //     return new WorkLogDto
                //     {
                //         TicketId = userWorkLog.TicketId ?? string.Empty,
                //         TicketNo = ticket?.UserTicketCode ?? string.Empty,
                //         ActivityType = userWorkLog.ActivityDetail.First().ActivityTypeCode,
                //         OrganizationName = org?.OrganizationName,
                //         ContactPerson = contact?.FirstName,
                //         UserName = user?.FirstName ?? string.Empty,
                //         CallerNo = ticket?.ContactNo,
                //         ActivityStartDate = startIST?.ToString("dd-MM-yyyy"),
                //         ActivityStartTime = startIST?.ToString("hh:mm:ss tt"),
                //         ActivityEndDate = endIST?.ToString("dd-MM-yyyy"),
                //         ActivityEndTime = endIST?.ToString("hh:mm:ss tt"),
                //         Remarks = activity?.ActivityRemarks,
                //         ActivityId = activity?.ActivityId ?? string.Empty,
                //         TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue ?
                //             (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString("hh\\:mm\\:ss") : null,
                //         TimeGapDifference = timeGap
                //     };
                // }).ToList();
                
                var workLogDtos = userWorkLogs
    .Select(userWorkLog =>
    {
        var startIST = userWorkLog.WorkActivityStartDateTime?.ToLocalTime();
        var endIST = userWorkLog.WorkActivityEndDateTime?.ToLocalTime();
        var timeGap = userWorkLog.WorkActivityStartDateTime.HasValue && previousEndTimeIST < userWorkLog.WorkActivityStartDateTime
            ? (userWorkLog.WorkActivityStartDateTime.Value - previousEndTimeIST).ToString("hh\\:mm\\:ss")
            : null;

        previousEndTimeIST = userWorkLog.WorkActivityEndDateTime ?? previousEndTimeIST;

        var user = mstUsers.FirstOrDefault(u => u.UserId == userWorkLog.UserId);
        var ticket = supportTickets.FirstOrDefault(t => t.TicketId == userWorkLog.TicketId);
        var contact = contacts.FirstOrDefault(c => c.ContactId == ticket?.ContactPersonId);
        var org = organizations.FirstOrDefault(o => o.OrganizationId == ticket?.OrganizationId);
        var activity = supportActivities.FirstOrDefault(a => a.TicketId == userWorkLog.TicketId && a.LastActivityTypeId == request.ActivityType);

        return new
        {
            SortDate = startIST,
            WorkLog = new WorkLogDto
            {
                TicketId = userWorkLog.TicketId ?? string.Empty,
                TicketNo = ticket?.UserTicketCode ?? string.Empty,
                ActivityType = userWorkLog.ActivityDetail.First().ActivityTypeCode,
                OrganizationName = org?.OrganizationName,
                ContactPerson = contact?.FirstName,
                UserName = user?.FirstName ?? string.Empty,
                CallerNo = ticket?.ContactNo,
                ActivityStartDate = startIST?.ToString("dd-MM-yyyy"),
                ActivityStartTime = startIST?.ToString("hh:mm:ss tt"),
                ActivityEndDate = endIST?.ToString("dd-MM-yyyy"),
                ActivityEndTime = endIST?.ToString("hh:mm:ss tt"),
                Remarks = activity?.ActivityRemarks,
                ActivityId = activity?.ActivityId ?? string.Empty,
                TimeDifference = userWorkLog.WorkActivityStartDateTime.HasValue && userWorkLog.WorkActivityEndDateTime.HasValue
                    ? (userWorkLog.WorkActivityEndDateTime.Value - userWorkLog.WorkActivityStartDateTime.Value).ToString("hh\\:mm\\:ss")
                    : null,
                TimeGapDifference = timeGap
            }
        };
    })
    .OrderBy(x => x.SortDate)  // ✅ sorting by DateTime
    .Select(x => x.WorkLog)    // extract only the WorkLog
    .ToList();

                var activityCounts = workLogDtos
                    .GroupBy(w => w.UserName)
                    .SelectMany(g => g.GroupBy(a => a.ActivityType)
                        .Select(sub => new UserWorkLogDetailDtoActivity
                        {
                            UserName = g.Key,
                            ActivityType = sub.Key,
                            Count = sub.Count()
                        })).ToList();

                var timeSums = workLogDtos
                    .GroupBy(dto => dto.UserName)
                    .Select(userGroup => new UserWorkLogWorkTimeDtoActivity
                    {
                        UserName = userGroup.Key,
                        TotalTimeDifference = userGroup.Where(dto => !string.IsNullOrEmpty(dto.TimeDifference)).Select(dto => TimeSpan.Parse(dto.TimeDifference)).Aggregate(TimeSpan.Zero, (total, next) => total.Add(next)),
                        TotalTimeGapDifference = userGroup.Where(dto => !string.IsNullOrEmpty(dto.TimeGapDifference)).Select(dto => TimeSpan.Parse(dto.TimeGapDifference)).Aggregate(TimeSpan.Zero, (total, next) => total.Add(next))
                    }).ToList();

                return new UserWorkLogDetailDto
                {
                    WorkLogDto = workLogDtos,
                    UserWorkLogActivityCount = activityCounts,
                    UserWorkLogWorkTimeDtoActivity = timeSums
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while retrieving user work log details.", ex);
            }
        }
    }
}