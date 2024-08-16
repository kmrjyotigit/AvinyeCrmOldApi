using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.MyDailyWorkLog
{
    public class MyDailyWorkLogCommand : IRequest<ApiResponse<MyDailyWorkLogDetail>>
    {
        public string? FilterReference { get; set; }
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SessionId { get; set; }

        public class MyDailyWorkLogCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<MyDailyWorkLogCommand, ApiResponse<MyDailyWorkLogDetail>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<MyDailyWorkLogDetail>> Handle(MyDailyWorkLogCommand request,
                CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session = await startSession.StartDatabaseSession(cancellationToken);
                var auditService = new AuditService(applicationDbContext, session);
                try
                {
                    var today = DateTime.Today;
                    var tomorrow = today.AddDays(1);
                    var MyDailyWorkLog = applicationDbContext.UserWorkLog.AsQueryable()
                        .Where(x => x.UserId == request.FilterReference && x.CreatedOn >= today && x.CreatedOn < tomorrow)
                        .Select(
                            x => new MyDailyWorkLogDetail
                            {
                                TicketNo = x.TicketId,
                                WorkStartTime = x.ActivityStartTime,
                                WorkEndTime = x.ActivityEndTme,
                                StartTicketStatus = x.StartTicketActivityStatusId,
                                StartTicketActivityType = x.StartTicketActivityTypeId,
                                EndTicketStatus = x.EndTicketActivityStatusId,
                                EndTicketActivityType = x.EndTicketActivityTypeId,
                                StartActivityStatus = x.StartActivityStatusId,
                                StartActivityType = x.StartActivityTypeId,
                                EndActivityStatus = x.EndActivityStatusId,
                                EndActivityType = x.EndActivityTypeId
                            });
                    var systemSessionDetails =
                        new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.FilterReference,
                            request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<MyDailyWorkLogDetail>(null, "SESSION", "Session Expired",
                            "SESSION_EXPIRE");
                    }

                    return new ApiResponse<MyDailyWorkLogDetail>(null, "SUCCESS", "Record Save successfully",
                        "SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<MyDailyWorkLogDetail>(null, "", ex.Message, "ERROE");
                }
            }
        }
    }
}

