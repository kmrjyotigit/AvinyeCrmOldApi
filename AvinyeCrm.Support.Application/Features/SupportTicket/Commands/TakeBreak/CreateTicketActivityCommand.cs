using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Other;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TakeBreak;

public class CreateTakeBreakCommand :IRequest<ApiResponse<string>>
{
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
    internal class CreateTakeBreakCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateTakeBreakCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateTakeBreakCommand request, CancellationToken cancellationToken)
        {
            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("TAKE_BREAK");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                    .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
                await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, "WORK_END", request.TicketId,"WORK_PENDING","TICKET_SKIP","WORK_PENDING","TICKET_SKIP");



                var workLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
                if (request.CreatedBy != null)
                {
                    await workLogUtilityCommand.TicketWorkLog(applicationDbContext, request.CreatedBy,
                        "TICKET", request.TicketId, "WORK_END",
                        "WORK_SKIP", "WORK_PENDING", "TICKET_SKIP", session,
                        cancellationToken, systemSessionDetails);
                }
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "Error");
            }
        }
    }
}

