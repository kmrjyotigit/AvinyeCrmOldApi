using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class SupportTicketAddCommunicationCommand
    {
        public async Task<string> updateLastActivity(
            ICrMDbContext applicationDbContext,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetails,
            string ticketId,
            string communicationCategory,
            string communicationTo,
            string communicationFrom,
            DateTime communicationTime,
            string contactPersonTo,
            string contactPersonFrom,
            string communicationType,
            string communicationStatus)
        {
            try
            {
                var activityId = Guid.NewGuid().ToString();
                var communication = new CrmCommunicationEntity
                {
                    CommunicationId = Guid.NewGuid()
                        .ToString(),
                    ActivityId = activityId,
                    TicketId = ticketId,
                    CreatedBy = systemSessionDetails.UserId,
                    CreatedOn = DateTime.Now,
                    CommunicationCategory = communicationCategory,
                    MobileEmailTo = communicationTo,
                    MobileEmailFrom = communicationFrom,
                    CommunicationTime = communicationTime,
                    ContactPersonTo = contactPersonTo,
                    ContactPersonFrom = contactPersonFrom,
                    CommunicationType = communicationType,
                    CommunicationStatus = communicationStatus,
                };
                await applicationDbContext.CrmCommunication.InsertOneAsync(session, communication,
                    cancellationToken: cancellationToken);
                return "OK";
            }
            catch (Exception ex)
            {
                return "ERROR";
            }
        }
    }
}
