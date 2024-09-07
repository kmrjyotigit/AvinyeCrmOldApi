// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// using MediatR;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
//
// namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLogActivity;
//
// public class UserWorkLogActivityQuery : IRequest<ApiResponse<UserWorkLogActivityDto>>
// {
//     internal class UserWorkLogActivityQueryHandler(
//         ICrMDbContext applicationDbContext,
//         IMapper mapper,
//         ICacheService cacheService)
//         : IRequestHandler<UserWorkLogActivityQuery, ApiResponse<UserWorkLogActivityDto>>
//     {
//         private readonly IMapper _mapper = mapper;
//         private long _count = 0;
//
//         public async Task<ApiResponse<UserWorkLogActivityDto>> Handle(UserWorkLogActivityQuery request,
//             CancellationToken cancellationToken)
//         {
//
//
//
//
// //             var mstUser = applicationDbContext.MstSystemUser.AsQueryable().Where(x => x.IsActive == 1)
// //                 .Select(x => new { x.UserId, x.FirstName }).ToList();
// //             List<UserWorkLogActivityDto> UserWorkLogActivityDtos=new List<UserWorkLogActivityDto>();
// //             foreach (var user in mstUser)
// //             {
// //                 var today = DateTime.Today;
// //                 var indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
// //
// // // Step 1: Retrieve the data from the database
// //                 var userTicketWorkLogActivities = await applicationDbContext.UserTicketWorkLogActivity.AsQueryable()
// //                     .Where(x => x.UserId == user.UserId)
// //                     .ToListAsync();
// //
// // // Step 2: Convert the WorkActivityStartDateTime to IST and filter the results in memory
// //                 var todayNoOffTicket = userTicketWorkLogActivities
// //                     .Count(x => TimeZoneInfo.ConvertTimeFromUtc(x.WorkActivityStartDateTime, indianTimeZone).Date == today);
// //                 if (todayNoOffTicket > 0)
// //                 {
// //                     var firstTicketOpenTime = applicationDbContext.UserTicketWorkLogActivity.AsQueryable()
// //                         .Where(x => x.UserId == user.UserId).OrderByDescending(x => x.WorkActivityStartDateTime)
// //                         .Select(x => x.WorkActivityStartDateTime).FirstOrDefault();
// //                     var currentTicketDetail = applicationDbContext.UserTicketWorkLogActivity.AsQueryable()
// //                         .Where(x => x.UserId == user.UserId && x.CurrentStatus == "OPEN")
// //                         .Select(x => new { x.TicketId, x.WorkActivityStartDateTime }).FirstOrDefault();
// //                    string userTicketNo=string.Empty;
// //                     if (currentTicketDetail != null)
// //                     {
// //                         var ticketNo = applicationDbContext.CrmSupportTicket.AsQueryable()
// //                             .Where(x => x.TicketId == currentTicketDetail.TicketId)
// //                             .Select(x => new { x.UserTicketCode })
// //                             .FirstOrDefault();
// //                         userTicketNo=ticketNo.ToString();
// //                     }
// //
// //                     UserWorkLogActivityDto userWorkLogActivityDto = new UserWorkLogActivityDto();
// //                     userWorkLogActivityDto.UserId = user.UserId;
// //                     userWorkLogActivityDto.UserName = user.FirstName;
// //                     userWorkLogActivityDto.TicketNo = userTicketNo;
// //                     userWorkLogActivityDto.TodayNoOffTicket=todayNoOffTicket.ToString();
// //                     userWorkLogActivityDto.StartTime=TimeZoneInfo.ConvertTimeFromUtc(firstTicketOpenTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")).ToString(@"dd\-MM\-yyyy hh\:mm\:ss tt");
// //                     UserWorkLogActivityDtos.Add(userWorkLogActivityDto);
// //                 }
// //                 else
// //                 {
// //                     UserWorkLogActivityDto userWorkLogActivityDto = new UserWorkLogActivityDto();
// //                     userWorkLogActivityDto.UserId = user.UserId;
// //                     userWorkLogActivityDto.UserName = user.FirstName;
// //                     userWorkLogActivityDto.TicketNo = "";
// //                     UserWorkLogActivityDtos.Add(userWorkLogActivityDto);
// //                 }
//
//            // }
//
//             return new ApiResponse<UserWorkLogActivityDto>(null, "SESSION", "Session Expired",
//                 "SESSION_EXPIRE", UserWorkLogActivityDtos);
//         }
//     }
// }


// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.MIS.Support;
// using MediatR;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
// using System.Linq;
// using System.Threading;
// using System.Threading.Tasks;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
//
// namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLogActivity;
//
// public class UserWorkLogActivityQuery : IRequest<PaginatedList<UserWorkLogActivityDto>>
// {
//     internal class UserWorkLogActivityQueryHandler : IRequestHandler<UserWorkLogActivityQuery, PaginatedList<UserWorkLogActivityDto>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//
//         public UserWorkLogActivityQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//         }
//
//         public async Task<PaginatedList<UserWorkLogActivityDto>> Handle(UserWorkLogActivityQuery request, CancellationToken cancellationToken)
//         {
//             var indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//             var todayUtc = DateTime.UtcNow.Date;
//
//             // Step 1: Retrieve all active users
//             var activeUsers = await _applicationDbContext.MstSystemUser
//                 .AsQueryable()
//                 .Where(u => u.IsActive == 1)
//                 .Select(u => new { u.UserId, u.FirstName })
//                 .ToListAsync(cancellationToken);
//
//             var userWorkLogActivityDtos = new List<UserWorkLogActivityDto>();
//
//             // Step 2: For each user, retrieve their work log activities for today and current open ticket
//             foreach (var user in activeUsers)
//             {
//                 var workLogs = await _applicationDbContext.UserTicketWorkLogActivity
//                     .AsQueryable()
//                     .Where(log => log.UserId == user.UserId)
//                     .ToListAsync(cancellationToken);
//
//                 // Filter work logs for today in IST
//                 var todayWorkLogs = workLogs
//                     .Where(log => TimeZoneInfo.ConvertTimeFromUtc((DateTime)log.WorkActivityStartDateTime, indianTimeZone).Date == todayUtc)
//                     .ToList();
//
//                 var todayNoOffTicket = todayWorkLogs.Count;
// string currentTicketId=string.Empty;
//                 string ticketNo = string.Empty;
//                 string ticketWorkTime = string.Empty;
// string todayCheckInTime = string.Empty;
//                 if (todayNoOffTicket > 0)
//                 {
//                     // Get the first ticket open time in IST
//                     var firstTicketOpenTime = todayWorkLogs
//                         .OrderBy(log => log.WorkActivityStartDateTime)
//                         .First().WorkActivityStartDateTime;
//                     todayCheckInTime = TimeZoneInfo.ConvertTimeFromUtc((DateTime)firstTicketOpenTime, indianTimeZone).ToString(@"dd\-MM\-yyyy hh\:mm\:ss tt");
//
//                     // Get the current open ticket if any
//                     var currentTicket = workLogs.FirstOrDefault(log => log.CurrentStatus == "OPEN");
//                     if (currentTicket != null)
//                     {
//                         currentTicketId=currentTicket.TicketId;
//                         ticketWorkTime = TimeZoneInfo.ConvertTimeFromUtc((DateTime)currentTicket.WorkActivityStartDateTime, indianTimeZone).ToString(@"dd\-MM\-yyyy hh\:mm\:ss tt");
//
//                         var ticketDetail = await _applicationDbContext.CrmSupportTicket
//                             .AsQueryable()
//                             .Where(t => t.TicketId == currentTicket.TicketId)
//                             .Select(t => t.UserTicketCode)
//                             .FirstOrDefaultAsync(cancellationToken);
//                         ticketNo = ticketDetail ?? string.Empty;
//                     }
//                 }
//
//                 // Create and add the DTO
//                 userWorkLogActivityDtos.Add(new UserWorkLogActivityDto
//                 {
//                     TodayWorkStartTime=todayCheckInTime,
//                     UserId = user.UserId,
//                     UserName = user.FirstName,
//                     CurrentTicketNo = ticketNo,
//                     CurrentTicketId = currentTicketId,
//                     TodayNoOffTicket = todayNoOffTicket.ToString(),
//                     StartTime = ticketWorkTime
//                 });
//             }
//
//             return new PaginatedList<UserWorkLogActivityDto>(userWorkLogActivityDtos, "SUCCESS", "Data retrieved successfully", "SUCCESS_CODE");
//         }
//     }
// }


using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.MIS.Support;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLogActivity;
public class UserWorkLogActivityQuery : IRequest<PaginatedList<UserWorkLogActivityDto>>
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
    ICrMDbContext _applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<UserWorkLogActivityQuery, PaginatedList<UserWorkLogActivityDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;
    public async Task<PaginatedList<UserWorkLogActivityDto>> Handle(UserWorkLogActivityQuery request, CancellationToken cancellationToken)
    {
        var contact = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
    }
    private async Task<List<UserWorkLogActivityDto>> FetchDataFromDb(UserWorkLogActivityQuery request, CancellationToken cancellationToken)
    {

        try
        {
            var indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var todayUtc = DateTime.UtcNow.Date;

            // Step 1: Retrieve all active users
            var activeUsers =  _applicationDbContext.MstSystemUser
                .AsQueryable()
                .Where(u => u.IsActive == 1)
                .Select(u => new { u.UserId, u.FirstName })
                .ToList();

            var userWorkLogActivityDtos = new List<UserWorkLogActivityDto>();

            // Step 2: For each user, retrieve their work log activities for today and current open ticket
            foreach (var user in activeUsers)
            {
                var workLogs =  _applicationDbContext.UserTicketWorkLogActivity
                    .AsQueryable()
                    .Where(log => log.UserId == user.UserId)
                    .ToList();

                // Filter work logs for today in IST
                var todayWorkLogs = workLogs
                    .Where(log => TimeZoneInfo.ConvertTimeFromUtc((DateTime)log.WorkActivityStartDateTime, indianTimeZone).Date == todayUtc)
                    .ToList();

                var todayNoOffTicket = todayWorkLogs.Count;
                string currentTicketId=string.Empty;
                string ticketNo = string.Empty;
                string ticketWorkTime = string.Empty;
                string todayCheckInTime = string.Empty;
                if (todayNoOffTicket > 0)
                {
                    // Get the first ticket open time in IST
                    var firstTicketOpenTime = todayWorkLogs
                        .OrderBy(log => log.WorkActivityStartDateTime)
                        .First().WorkActivityStartDateTime;
                    todayCheckInTime = TimeZoneInfo.ConvertTimeFromUtc((DateTime)firstTicketOpenTime, indianTimeZone).ToString(@"dd\-MM\-yyyy hh\:mm\:ss tt");

                    // Get the current open ticket if any
                    var currentTicket = workLogs.FirstOrDefault(log => log.CurrentStatus == "OPEN");
                    if (currentTicket != null)
                    {
                        currentTicketId=currentTicket.TicketId;
                        ticketWorkTime = TimeZoneInfo.ConvertTimeFromUtc((DateTime)currentTicket.WorkActivityStartDateTime, indianTimeZone).ToString(@"dd\-MM\-yyyy hh\:mm\:ss tt");

                        var ticketDetail =  _applicationDbContext.CrmSupportTicket
                            .AsQueryable()
                            .Where(t => t.TicketId == currentTicket.TicketId)
                            .Select(t => t.UserTicketCode)
                            .FirstOrDefault();
                        ticketNo = ticketDetail ?? string.Empty;
                    }
                }

                // Create and add the DTO
                userWorkLogActivityDtos.Add(new UserWorkLogActivityDto
                {
                    TodayWorkStartTime=todayCheckInTime,
                    UserId = user.UserId,
                    UserName = user.FirstName,
                    CurrentTicketNo = ticketNo,
                    CurrentTicketId = currentTicketId,
                    TodayNoOffTicket = todayNoOffTicket.ToString(),
                    StartTime = ticketWorkTime
                });
            }

// // Get the total count of results
//         _count = query.Count();
//
// Implement pagination
            // var contactBooks = userWorkLogActivityDtos
            //     .Skip((request.PageNumber - 1) * request.PageSize)
            //     .Take(request.PageSize)
            //     .ToList();

// Return the paginated list
            return userWorkLogActivityDtos;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }
    private async Task<PaginatedList<UserWorkLogActivityDto>> PaginateData(List<UserWorkLogActivityDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
