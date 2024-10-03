using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemManagement;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyDashboard
{
    public class MyDashboardStatusWiseTicketCounterQuery : IRequest<ApiResponse<MyDashboardCounter>>
    {
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }

        internal class MyDashboardStatusWiseTicketCounterQueryHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            IMemoryCache cache)
            : IRequestHandler<MyDashboardStatusWiseTicketCounterQuery, ApiResponse<MyDashboardCounter>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;

            public async Task<ApiResponse<MyDashboardCounter>> Handle(MyDashboardStatusWiseTicketCounterQuery request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                try
                {

                    session.StartTransaction();
                    var systemCheck = new SystemSettingsSessionCheckUtility();
                    var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);

                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<MyDashboardCounter>(null, "SESSION", "Session is expired", "SESSION_EXPIRE");
                    }
                    var ticketPriority = applicationDbContext.MstSystemUser
                        .AsQueryable()
                        .Where(x => x.UserId == request.CreatedBy)
                        .Select(x => x.SupportActivityStatus)
                        .FirstOrDefault()?
                        .ToList().OrderBy(x=>x.Ranking);
                    List<MyDashboardTicketStatusWiseCounter> myDashboardTicketStatusWiseCounter =
                        new List<MyDashboardTicketStatusWiseCounter>();
                    List<DashboardTicketStatusWiseCounter> dashboardTicketStatusWiseCounter =
                        new List<DashboardTicketStatusWiseCounter>();
                    foreach (var _ticketPriority in ticketPriority)
                    {
                        MyDashboardTicketStatusWiseCounter myTicketStatusCounter = new MyDashboardTicketStatusWiseCounter();
                        //DashboardTicketStatusWiseCounter TicketStatusCounter = new DashboardTicketStatusWiseCounter();
                        var Mycount = applicationDbContext.CrmSupportTicketUserMapping.AsQueryable().Count(x => x.TicketTransferTo == request.CreatedBy &&
                            x.TicketRowStatus != "DEL" &&
                            x.TicketCurrentActivity == _ticketPriority.SupportActivityTypeId);
                        myTicketStatusCounter.StatueName = _ticketPriority.SupportActivityTypeId!.Replace("_"," ");
                        myTicketStatusCounter.Counter = Mycount;
                        myDashboardTicketStatusWiseCounter.Add(myTicketStatusCounter);

                        DashboardTicketStatusWiseCounter ticketStatusCounter = new DashboardTicketStatusWiseCounter();
                        var count = applicationDbContext.CrmSupportTicket.AsQueryable().Count(x =>
                            (x.LastActivityStatusId != "TICKET_CLOSE" ||  x.LastActivityStatusId != "TICKET_SOLVED") &&
                            x.LastActivityTypeId == _ticketPriority.SupportActivityTypeId);
                        ticketStatusCounter.StatueName = _ticketPriority.SupportActivityTypeId!.Replace("_"," ");
                        ticketStatusCounter.Counter = count;
                        dashboardTicketStatusWiseCounter.Add(ticketStatusCounter);

                    }
                    MyDashboardCounter myDashboardCounter = new MyDashboardCounter();
                    myDashboardCounter.DashboardTicketStatusWiseCounter = dashboardTicketStatusWiseCounter;
                    myDashboardCounter.MyDashboardTicketStatusWiseCounter = myDashboardTicketStatusWiseCounter;
                    // string ticketId = ticketPriority?
                    //     .Select(priority => applicationDbContext.CrmSupportTicket
                    //         .AsQueryable()
                    //         .Where(x => x.LastActivityTypeId == priority.SupportActivityTypeId && x.TicketCurrentWorkingStatus != "WORKING")
                    //         .Select(x => x.TicketId)
                    //         .FirstOrDefault())
                    //     .FirstOrDefault(id => !string.IsNullOrEmpty(id))!;


                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<MyDashboardCounter>(myDashboardCounter, "SESSION", "", "SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<MyDashboardCounter>(null, "ERROR", ex.Message, "FAILURE");
                }
            }
        }
    }
}
