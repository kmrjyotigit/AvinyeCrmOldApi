using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate
{
    public class SupportTicketCounterUpdateUtility
    {
        public async Task<string> UpdateCounterAccordingActivityType(ICrMDbContext applicationDbContext,string ticketId,string activityTypeId,IClientSessionHandle session,CancellationToken cancellationToken)
        {
            var filterTicket =
                Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId==ticketId);
            string? counter = "";
            int counterTotal = 0;
            if (activityTypeId == "CALL_NOT_CONNECTED")
            {
                counter = applicationDbContext.CrmSupportTicket.AsQueryable().Where(x => x.TicketId == ticketId)
                    .Select(x => x.ExecutiveCallNotConnected).FirstOrDefault().ToString() ?? "0";
                if (counter == "")
                {
                    counter = "0";
                }
                counterTotal =Convert.ToInt16(counter) + 1;
                var updateCallNotConnected = Builders<CrmSupportTicketEntity>.Update
                    .Set(x=>x.ExecutiveCallNotConnected,counterTotal);
                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,filterTicket, updateCallNotConnected, cancellationToken: cancellationToken);
            }
            else if (activityTypeId == "SEND_WHATSAPP_MESSAGE")
            {
                counter = applicationDbContext.CrmSupportTicket.AsQueryable().Where(x => x.TicketId == ticketId)
                    .Select(x => x.ExecutiveMessageReminderSend).FirstOrDefault().ToString()?? "0";
                if (counter == "")
                {
                    counter = "0";
                }
                counterTotal =Convert.ToInt16(counter) + 1;
                var updateMessageReminderSend = Builders<CrmSupportTicketEntity>.Update
                    .Set(x=>x.ExecutiveMessageReminderSend,counterTotal);
                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,filterTicket, updateMessageReminderSend, cancellationToken: cancellationToken);
            }
            else if (activityTypeId == "CALL_BACK")
            {
                counter = applicationDbContext.CrmSupportTicket.AsQueryable().Where(x => x.TicketId == ticketId)
                    .Select(x => x.ExecutiveCallBack).FirstOrDefault().ToString()?? "0";
                if (counter == "")
                {
                    counter = "0";
                }
                counterTotal =Convert.ToInt16(counter) + 1;
                var updateExecutiveCallBack = Builders<CrmSupportTicketEntity>.Update
                    .Set(x=>x.ExecutiveCallBack,counterTotal);
                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,filterTicket, updateExecutiveCallBack, cancellationToken: cancellationToken);
            }

            return "OK";
        }


    }
}
