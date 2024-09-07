using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class SupportTicketUserMappingCommand
    {
        public async Task<string> CreateTicketMapping(
            ICrMDbContext applicationDbContext,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetail,
            string ticketId,
            string ticketTransferTo,
            string ticketTransferMode,
            string ticketTransferRemarks,
            string ticketTransferBy,
            string ticketPriorityStatus,
            string lastActivityStatusId,
            string lastActivityTypeId,
            string ticketTransferSystemCode,
            string ticketTransferReason = "")
        {
            try
            {
                // Fetch the ticket details
                var ticketDetail = await applicationDbContext.CrmSupportTicket
                    .Find(x => x.TicketId == ticketId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (ticketDetail == null)
                {
                    return "Ticket not found";
                }

                // Update existing mappings to "DEL" status
                var filterTicketMappingLog = Builders<CrmSupportTicketUserMappingEntity>.Filter
                    .Eq(x => x.TicketId, ticketId);
                var updateTicketMappingLog = Builders<CrmSupportTicketUserMappingEntity>.Update
                    .Set(x => x.TicketRowStatus, "DEL");

                await applicationDbContext.CrmSupportTicketUserMapping
                    .UpdateManyAsync(session, filterTicketMappingLog, updateTicketMappingLog, cancellationToken: cancellationToken);

                // Create a new ticket mapping entity
                var ticketMappingId = Guid.NewGuid().ToString();
                var crmSupportTicketUserMappingEntity = new CrmSupportTicketUserMappingEntity
                {
                    TicketId = ticketId,
                    TicketCreateSource = ticketDetail.TicketCreateSource,
                    TicketCreatedBy = ticketDetail.TicketCreateById,
                    TicketTransferTo = ticketTransferTo,
                    TicketTransferMode = ticketTransferMode,
                    TicketTransferRemarks = ticketTransferRemarks,
                    TicketTransferBy = ticketTransferBy,
                    TicketPriorityStatus = ticketPriorityStatus,
                    TicketCurrentStatus = lastActivityStatusId,
                    TicketCurrentActivity = lastActivityTypeId,
                    TicketTransferDatetime = DateTime.Now,
                    TicketMappingId = ticketMappingId,
                    TicketTransferReason = ticketTransferReason,
                    CompanyCode = systemSessionDetail.CompanyCode,
                    LocationCode = systemSessionDetail.LocationCode,
                    BranchCode = systemSessionDetail.BranchCode,
                    NodeCode = systemSessionDetail.NodeCode,
                    SessionId = systemSessionDetail.SessionId,
                    FinancialYearId = systemSessionDetail.FinancialYearId,
                    CreatedBy = systemSessionDetail.UserId,
                    CreatedOn = DateTime.Now,
                    TicketTransferSystemCode = ticketTransferSystemCode,
                    LastActivitySessionId = systemSessionDetail.SessionId
                };

                await applicationDbContext.CrmSupportTicketUserMapping
                    .InsertOneAsync(crmSupportTicketUserMappingEntity, cancellationToken: cancellationToken);

                // Update the ticket entity with the new details
                var filterTicket = Builders<CrmSupportTicketEntity>.Filter
                    .Eq(x => x.TicketId, ticketId);
                var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
                    .Set(x => x.TicketOwner, ticketTransferTo)
                    .Set(x => x.TicketTransferSystemCode, ticketTransferSystemCode)
                    .Set(x => x.TicketTransferReferenceId, ticketMappingId)
                    .Set(x => x.TicketTransferReason, ticketTransferReason)
                    .Set(x => x.IndexDateTime,DateTime.Now)
                    .Set(x => x.TicketTransferDatetime, DateTime.Now);

                await applicationDbContext.CrmSupportTicket
                    .UpdateOneAsync(session, filterTicket, updateTicketActivity, cancellationToken: cancellationToken);

                return "OK";
            }
            catch (Exception ex)
            {
                // Consider logging the exception details here
                return $"ERROR: {ex.Message}";
            }
        }
    }
}
