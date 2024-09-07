using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MongoDB.Driver;
namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class SupportTicketLastActivityUpdateCommand
    {
        public async Task<string> TicketLastActivity(
            ICrMDbContext applicationDbContext,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetails,
            string lastActivityById,
            string lastActivityReferenceId,
            string lastActivityStatusId,
            string lastActivityTypeId,
            string lastActivitySessionId,
            string ticketId)
        {
            try
            {
                string lastActivitySystemTypeId = string.Empty;
                if (lastActivityStatusId is "TICKET_SOLVED" or "PARTIALLY_SOLVED" or "SOLVED")
                {
                    lastActivitySystemTypeId = lastActivityStatusId;
                }
                else
                {
                    lastActivitySystemTypeId = lastActivityTypeId;
                }
                var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                var update = Builders<CrmSupportTicketEntity>.Update
                    .Set(x => x.LastActivityById, lastActivityById)
                    .Set(x => x.LastActivityReferenceId, lastActivityReferenceId)
                    .Set(x => x.LastActivityStatusId, lastActivityStatusId)
                    .Set(x => x.LastActivityTypeId, lastActivityTypeId)
                    .Set(x => x.LastActivitySystemTypeId, lastActivitySystemTypeId)
                    .Set(x => x.LastActivitySystemStatusId, lastActivityStatusId)
                    .Set(x => x.LastActivitySessionId, lastActivitySessionId)
                    .Set(x => x.IndexDateTime,DateTime.Now)
                    .Set(x => x.LastActivityDateTime, DateTime.UtcNow);

                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);

                return "Update Successful";
            }
            catch (Exception ex)
            {
                // Log exception (consider using a logging framework)
                Console.WriteLine($"Error updating ticket: {ex.Message}");
                return null;
            }
        }

        public async Task<string> TicketLastSystemActivity(
            ICrMDbContext applicationDbContext,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetails,
            string lastActivitySystemStatusId,
            string lastActivitySessionId,
            string ticketId)
        {
            try
            {
                // string lastActivitySystemTypeId = string.Empty;
                // if (lastActivitySystemStatusId is "TICKET_SOLVED" or "PARTIALLY_SOLVED" or "SOLVED")
                // {
                //     lastActivitySystemTypeId = lastActivityStatusId;
                // }
                // else
                // {
                //     lastActivitySystemTypeId = lastActivityTypeId;
                // }
                var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                var update = Builders<CrmSupportTicketEntity>.Update
                    .Set(x => x.LastActivitySystemStatusId, lastActivitySystemStatusId)
                    .Set(x => x.LastActivityStatusId, lastActivitySystemStatusId)
                    .Set(x => x.LastActivitySessionId, lastActivitySessionId)
                    .Set(x => x.IndexDateTime,DateTime.Now)
                    .Set(x => x.LastActivityDateTime, DateTime.UtcNow);

                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);

                return "Update Successful";
            }
            catch (Exception ex)
            {
                // Log exception (consider using a logging framework)
                Console.WriteLine($"Error updating ticket: {ex.Message}");
                return null;
            }
        }
    }
}
