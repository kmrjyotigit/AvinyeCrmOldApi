using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class SupportTicketWorkingStatusUpdateCommand
    {
        public async Task<string> UpdateTicketStatus(
            ICrMDbContext applicationDbContext,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetails,
            string userId,
            string activityType,
            string ticketId)
        {
            try
            {
                if (activityType == "WORK_START")
                {
                    var ticketStatus = applicationDbContext.CrmSupportTicket.AsQueryable()
                        .Where(x => x.TicketCurrentWorkingBy == userId && x.TicketCurrentWorkingStatus == "WORKING")
                        .Select(x => new{ x.TicketId,x.UserTicketCode}).ToList();
                    foreach (var ticket in ticketStatus)
                    {
                        await ResetTicketStatusAsync(applicationDbContext, session, ticket.TicketId, userId, cancellationToken);
                    }

                    await UpdateTicketStatusAsync(applicationDbContext, session, ticketId, userId, cancellationToken);
                }
                else
                {
                    await ResetTicketStatusAsync(applicationDbContext, session, ticketId, userId, cancellationToken);
                }
                return "OK";
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task UpdateTicketStatusAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string ticketId, string userId, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(ticketId))
            {
                var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                var update = Builders<CrmSupportTicketEntity>.Update
                    .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
                    .Set(x => x.TicketCurrentWorkingDateTimeStart, DateTime.Now)
                    .Set(x => x.TicketCurrentWorkingBy, userId);

                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            }
        }
        public async Task ResetTicketStatusAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string ticketId, string userId, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(ticketId))
            {
                var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                var update = Builders<CrmSupportTicketEntity>.Update
                    .Set(x => x.TicketCurrentWorkingStatus, null)
                    .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
                    .Set(x => x.TicketCurrentWorkingBy, userId);

                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            }

        }
    }
}
