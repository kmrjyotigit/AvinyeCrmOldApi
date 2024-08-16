using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TakeBreak
{
    public class CreateTakeBreakCommand : IRequest<ApiResponse<string>>
    {

        public required string ActivityType { get; set; }
        public required string CreatedBy { get; set; }
        public required string SessionId { get; set; }
        internal class CreateTakeBreakCommandHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            IHub sentryHub)
            : IRequestHandler<CreateTakeBreakCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<string>> Handle(CreateTakeBreakCommand request, CancellationToken cancellationToken)
            {
                using var session = await new DatabaseSession(applicationDbContext).StartDatabaseSession(cancellationToken);
                var childSpan = sentryHub.GetSpan()?.StartChild("TAKE_BREAK");
                var auditService = new AuditService(applicationDbContext, session);

                try
                {
                    var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                        .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }
                    var takeBreakActivityCommand = new TakeBreakActivityCommand();
                    await takeBreakActivityCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails,
                        request.CreatedBy,"TAKE_BREAK");
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>("", "SAVE", "Ticket created successfully", "SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    childSpan?.Finish(SpanStatus.InternalError);
                    return new ApiResponse<string>(ex.Message, "Error", ex.Message, "ERROR");
                }
            }
        }
    }
}

