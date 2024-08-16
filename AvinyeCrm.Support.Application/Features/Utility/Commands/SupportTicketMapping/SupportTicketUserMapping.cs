using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketMapping
{
    public class SupportTicketUserMappingCommand
    {
        public async Task<string> CreateTicketMapping(ICrMDbContext applicationDbContext,string ticketId,string ticketTransferTo,string ticketTransferMode,string ticketTransferRemarks,string ticketTransferBy,string ticketPriorityStatus,IClientSessionHandle session,CancellationToken cancellationToken,string sessionId,string lastActivityStatusId,string lastActivityTypeId,SystemSessionDetail systemSessionDetail,string ticketTransferSystemCode,string lastActivitySessionId, string ticketTransferReason="")
        {
            try
            {
                var ticketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
                    .FirstOrDefault(x => x.TicketId == ticketId);
                // var filterTicketMappingLog =
                //     Builders<CrmSupportTicketUserMappingEntity>.Filter.Where(x => x.TicketId==ticketId && x.TicketRowStatus!="DEL");
                var filterTicketMappingLog =
                    Builders<CrmSupportTicketUserMappingEntity>.Filter.Where(x => x.TicketId==ticketId);
                var updateTicketMappingLog = Builders<CrmSupportTicketUserMappingEntity>.Update
                    .Set(x => x.TicketRowStatus,"DEL");
                await applicationDbContext.CrmSupportTicketUserMapping.UpdateOneAsync(session,filterTicketMappingLog, updateTicketMappingLog, cancellationToken: cancellationToken);
                CrmSupportTicketUserMappingEntity crmSupportTicketUserMappingEntity = new CrmSupportTicketUserMappingEntity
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
                    TicketMappingId = Guid.NewGuid().ToString(),
                    TicketTransferReason=ticketTransferReason,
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
                await applicationDbContext.CrmSupportTicketUserMapping.InsertOneAsync(crmSupportTicketUserMappingEntity, cancellationToken: cancellationToken);
                return "OK";
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}


