using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.LogOut
{
    public class CreatLogOutCommand : IRequest<ApiResponse<string>>
    {
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }
    }

    public class CreatLogOutCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreatLogOutCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(CreatLogOutCommand request, CancellationToken cancellationToken)
        {
            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemSessionDetails = new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                var ticketStatus = applicationDbContext.CrmSupportTicket.AsQueryable()
                    .Where(x => x.TicketCurrentWorkingBy == request.CreatedBy && x.TicketCurrentWorkingStatus == "WORKING")
                    .Select(x => new{ x.TicketId,x.UserTicketCode}).ToList();
                SupportTicketWorkingStatusUpdateCommand supportTicketWorkingStatusUpdateCommand =
                    new SupportTicketWorkingStatusUpdateCommand();
                foreach (var ticket in ticketStatus)
                {
                    var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticket.TicketId);
                    var update = Builders<CrmSupportTicketEntity>.Update
                        .Set(x => x.TicketCurrentWorkingStatus, null)
                        .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
                        .Set(x => x.TicketCurrentWorkingBy, request.CreatedBy);

                    await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
                    //await supportTicketWorkingStatusUpdateCommand.ResetTicketStatusAsync(applicationDbContext, session, ticket.TicketId,request.CreatedBy, cancellationToken);
                }

                var ticketStatusWorkLog = applicationDbContext.UserTicketWorkLogActivity.AsQueryable()
                    .Where(x => x.UserId == request.CreatedBy && x.CurrentStatus == "OPEN")
                    .Select(x => new{ x.TicketId}).ToList();
                foreach (var ticket in ticketStatusWorkLog)
                {
                    var filter = Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.TicketId, ticket.TicketId);
                    var update = Builders<UserTicketWorkLogActivity>.Update
                        .Set(x => x.CurrentStatus, "CLOSED")
                        .Set(x => x.CloseMode,"LOGOUT_CLOSE")
                        .Set(x => x.WorkActivityEndDateTime,DateTime.Now);

                    await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
                }


                var workLogCommand = new SupportTicketWorkLogCommand();
                await workLogCommand.UpdateExistingWorkLogOutAsync(
                    applicationDbContext, session, cancellationToken, systemSessionDetails);
                await session.CommitTransactionAsync(cancellationToken);
                return new ApiResponse<string>(request.SessionId, "SUCCESS", "Session Expired", "LOGOUT");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "Error");
            }
        }
    }
}
