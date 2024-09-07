// using MongoDB.Driver;
// using Whatsapp.SupportTicket.API.Entity.Ticket;
// using Whatsapp.SupportTicket.API.Interface;
// using Whatsapp.SupportTicket.API.Model;
//
//
// namespace Whatsapp.SupportTicket.API.Service;
//
// public class CreateTicketService(IWhatsappDbContext whatsappDbContext) : ICreateTicketService
// {
//     public async Task<string> GenerateTicket(GenerateTicket item)
//     {
//
//         var client = new MongoClient(whatsappDbContext.ConnectionStrings);
//         var session = await client.StartSessionAsync();
//         string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
//         session.StartTransaction();
//         try
//         {
//             string contactBookId;
//             string contactBookDetailId;
//             string ticketNo = string.Empty;
//             string? organizationName = string.Empty;
//             string? contactPersonName = string.Empty;
//             string requestMobileNo = string.Empty;
//             if (item.MobileNo.Length == 12)
//             {
//                 requestMobileNo = item.MobileNo.Substring(2, 10);
//             }
//             else if (item.MobileNo.Length == 13)
//             {
//                 requestMobileNo = item.MobileNo.Substring(3, 10);
//             }
//             else
//             {
//                 requestMobileNo =item.MobileNo;
//             }
//             var contactStatus = await whatsappDbContext
//                 .CrmMstContactBookEntity
//                 .FindAsync(x => x.CommunicationDetail == requestMobileNo).Result.FirstOrDefaultAsync();
//             if (contactStatus == null)
//             {
//                 contactBookId = Guid.NewGuid().ToString();
//                 CrmMstContactBookEntity crmMstContactBookEntity = new CrmMstContactBookEntity
//                 {
//                     ContactBookId = contactBookId,
//                     CommunicationDetail = requestMobileNo,
//                     SystemSessionId = systemSessionId,
//                     CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
//                     CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                     CreatedOn = System.DateTime.Now
//                 };
//                 await whatsappDbContext.CrmMstContactBookEntity
//                     .InsertOneAsync(session, crmMstContactBookEntity);
//             }
//             else
//             {
//                 // //var CrmMstContactBook = await applicationDbContext.CrmMstContactBookEntity
//                 //     .FindAsync(x => x.CommunicationDetail == requestMobileNo).Result.FirstOrDefaultAsync();
//                 // organizationName = CrmMstContactBook.OrganizationName;
//                 // contactPersonName = CrmMstContactBook.ContactPersonName;
//                 contactBookId = contactStatus.ContactBookId;
//             }
//
//
//             var ticketStatus = whatsappDbContext.CrmSupportTicketEntity.AsQueryable()
//                 .Where(x => x.ContactBookId == contactBookId && x.TicketStatus != 0)
//                 .Select(x => new { x.LastActivityTypeId, x.TicketId }).FirstOrDefault();
//             string ticketId;
//             if (ticketStatus == null)
//             {
//                 //Create New Ticket
//                 var ticketPrefix = await whatsappDbContext.CrmSupportPrefixEntity
//                     .FindAsync(x => true).Result
//                     .FirstOrDefaultAsync();
//                 if (ticketPrefix != null)
//                 {
//                     ticketNo = ticketPrefix.TicketPrefix +
//                                Convert.ToString(ticketPrefix.TicketNo + 1);
//                 }
//
//                 //Update Ticket No
//                 var filterPrefix = Builders<CrmSupportPrefixEntity>.Filter
//                     .Eq(x => x.TicketPrefix, "XST-");
//                 var updatePrefix =
//                     Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo,
//                         ticketPrefix?.TicketNo + 1);
//                 await whatsappDbContext.CrmSupportPrefixEntity.UpdateOneAsync(session, filterPrefix,
//                     updatePrefix);
//                 //End Update
//                 ticketId = Guid.NewGuid()
//                     .ToString();
//                 CrmSupportTicketEntity crmSupportTicket = new CrmSupportTicketEntity
//                 {
//                     TicketId = ticketId,
//                     UserTicketCode = ticketNo,
//                     TicketCreateDate = DateTime.Now,
//                     TicketCreateById = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                     LastActivityStatusId = "WORK_PENDING",
//                     LastActivityTypeId = "NOT_ASSIGN",
//                     LastActivityDateTime = DateTime.Now,
//                     LastActivityById = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                     ContactBookId = contactBookId,
//                     SystemSessionId = systemSessionId,
//                     OrganizationId = contactStatus?.OrganizationId,
//                     ContactPersonId = contactStatus?.ContactPersonId,
//                     OrganizationName = contactStatus?.OrganizationName,
//                     ContactPersonName = contactPersonName,
//                     ContactNo = requestMobileNo,
//                     CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                     CreatedOn = DateTime.Now,
//                     TicketCreateSource = "WEBAPP_WHATSAPP"
//
//                 };
//                 await whatsappDbContext.CrmSupportTicketEntity
//                         .InsertOneAsync(session, crmSupportTicket)
//                     ;
//             }
//             else
//             {
//                 //Ticket Found
//                 ticketId = ticketStatus.TicketId;
//                 var filterTicketNotAssigned =
//                     Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//                 var updateTicketActivityNotAssigned = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.LastActivityById, "e7a1a805-73ca-4254-aea9-54fdsdf35364")
//                         .Set(x => x.LastActivityStatusId, "WORK_PENDING")
//                         .Set(x => x.LastActivityTypeId, "NOT_ASSIGN")
//                         .Set(x => x.LastActivityDateTime, DateTime.Now)
//                     ;
//                 await whatsappDbContext.CrmSupportTicketEntity.UpdateOneAsync(session,
//                     filterTicketNotAssigned, updateTicketActivityNotAssigned);
//             }
//
//             //End Ticket
//             //Create Activity
//             var activityId = Guid.NewGuid().ToString();
//             CrmActivityEntity crmSuptActivity = new CrmActivityEntity
//             {
//                 ActivityId = activityId,
//                 TicketId = ticketId,
//                 LastActivityStatusId = "WORK_PENDING",
//                 LastActivityTypeId = "NOT_ASSIGN",
//                 ContactBookId = contactBookId,
//                 SystemSessionId = systemSessionId,
//                 OrganizationId = contactStatus?.OrganizationId,
//                 ContactPersonId = contactStatus?.ContactPersonId,
//                 OrganizationName = organizationName,
//                 ContactPersonName = contactPersonName,
//                 ContactNo = requestMobileNo,
//                 ActivitySourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
//                 LastActivityDateTime = DateTime.Now,
//                 CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                 CreatedOn = DateTime.Now,
//
//
//             };
//             await whatsappDbContext.CrmActivityEntity
//                 .InsertOneAsync(session, crmSuptActivity)
//                 .ConfigureAwait(false);
//             //End Activity
//             //Call Log Activity
//             var communicationId = Guid.NewGuid().ToString();
//             var crmCommunicationEntity = new CrmCommunicationEntity
//             {
//                 CommunicationId = communicationId,
//                 CommunicationCategory = "CALL",
//                 ActivityId = activityId,
//                 TicketId = ticketId,
//                 MobileEmailTo = "9136446844",
//                 MobileEmailFrom = requestMobileNo,
//                 CommunicationTime = DateTime.Now,
//                 ContactPersonTo = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                 ContactPersonFrom = contactBookId,
//                 CommunicationType = "CALL",
//                 CommunicationStatus = "PICKED",
//                 CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
//                 CreatedOn = DateTime.Now,
//             };
//             await whatsappDbContext.CrmCommunicationEntity
//                 .InsertOneAsync(session, crmCommunicationEntity);
//             CrmCommunicationSchedule crmCommunicationScheduleEntity =
//                 new CrmCommunicationSchedule
//                 {
//                     ContactBookId = contactBookId,
//                     ContactId = contactStatus?.ContactPersonId,
//                     OrganizationId = contactStatus?.OrganizationId,
//                     TicketId = ticketId,
//                     CommunicationType = "WHATSAPP",
//                     CommunicationDetail = requestMobileNo,
//                     ActivityTypeId = "NOT_ASSIGN",
//                     ActivityStatusId = "WORK_PENDING",
//                     ScheduleCreateBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                     ScheduleCreateDate = DateTime.Now,
//                     ScheduleStatus = "PENDING",
//                     LedgerId = null,
//                 };
//             await whatsappDbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session,
//                 crmCommunicationScheduleEntity);
//             //Update Ticket Activity
//             var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//             var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                 .Set(x => x.LastActivityReferenceId, activityId);
//             await whatsappDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket,
//                 updateTicketActivity);
//             //Update Contact Book
//             // counter = counter + 1;
//             await session.CommitTransactionAsync();
//             return "";
//         }
//         catch (Exception ex)
//         {
//             await session.AbortTransactionAsync();
//             return "";
//         }
//     }
// }


using MongoDB.Driver;
using Whatsapp.SupportTicket.API.Entity.Ticket;
using Whatsapp.SupportTicket.API.Interface;
using Whatsapp.SupportTicket.API.Model;
using System.Threading.Tasks;

namespace Whatsapp.SupportTicket.API.Service
{
    public class CreateTicketService(IWhatsappDbContext whatsappDbContext) : ICreateTicketService
    {
        public async Task<string> GenerateTicket(GenerateTicket item)
        {
            var client = new MongoClient(whatsappDbContext.ConnectionStrings);
            using var session = await client.StartSessionAsync();
            var systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");

            session.StartTransaction();

            try
            {
                var requestMobileNo = FormatMobileNo(item.MobileNo);
                var contactStatus = await whatsappDbContext.CrmMstContactBookEntity
                    .Find(x => x.CommunicationDetail == requestMobileNo)
                    .FirstOrDefaultAsync();

                var contactBookId = contactStatus?.ContactBookId ?? Guid.NewGuid().ToString();
                if (contactStatus == null)
                {
                    var newContact = new CrmMstContactBookEntity
                    {
                        ContactBookId = contactBookId,
                        CommunicationDetail = requestMobileNo,
                        SystemSessionId = systemSessionId,
                        CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
                        CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                        CreatedOn = DateTime.Now,

                    };
                    await whatsappDbContext.CrmMstContactBookEntity.InsertOneAsync(session, newContact);
                }
                // var ticketStatus = whatsappDbContext.CrmSupportTicketEntity.AsQueryable()
                //     .Where(x => x.ContactBookId == contactBookId && x.TicketStatus != 0)
                //     .Select(x => new { x.LastActivityTypeId, x.TicketId })
                //     .FirstOrDefault();
                var ticketStatus = await whatsappDbContext.CrmSupportTicketEntity
                    .Find(x => x.ContactBookId == contactBookId && x.LastActivityStatusId != "TICKET_CLOSE"  && x.LastActivityStatusId != "TICKET_SOLVED")
                    .FirstOrDefaultAsync();

                var ticketId = ticketStatus?.TicketId ?? await CreateNewTicket(session, contactBookId, systemSessionId, requestMobileNo,item.Message);
                if (ticketStatus != null)
                {
                    if (ticketStatus.LastActivityTypeId != "FOR_AMC")
                    {
                        await UpdateTicketActivity(session, ticketId,item.Message,requestMobileNo,contactBookId);
                    }

                }
                await CreateActivity(session, ticketId, contactBookId, systemSessionId, requestMobileNo, contactStatus?.OrganizationId, contactStatus?.ContactPersonId, contactStatus?.OrganizationName, contactStatus?.ContactPersonName);

                await session.CommitTransactionAsync();
                return "Ticket generated successfully.";
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync();
                return $"An error occurred: {ex.Message}";
            }
        }

        private static string FormatMobileNo(string mobileNo)
        {
            return mobileNo.Length switch
            {
                12 => mobileNo.Substring(2, 10),
                13 => mobileNo.Substring(3, 10),
                _ => mobileNo,
            };
        }

        private async Task<string> CreateNewTicket(IClientSessionHandle session, string contactBookId, string systemSessionId, string requestMobileNo,string message)
        {
            var ticketPrefix = await whatsappDbContext.CrmSupportPrefixEntity.Find(_ => true).FirstOrDefaultAsync();
            var ticketNo = ticketPrefix != null ? $"{ticketPrefix.TicketPrefix}{ticketPrefix.TicketNo + 1}" : string.Empty;

            var filterPrefix = Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-");
            var updatePrefix = Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix?.TicketNo + 1);
            await whatsappDbContext.CrmSupportPrefixEntity.UpdateOneAsync(session, filterPrefix, updatePrefix);
            var contactStatus = await whatsappDbContext.CrmMstContactBookEntity
                .Find(x => x.CommunicationDetail == requestMobileNo)
                .FirstOrDefaultAsync();
            var ticketId = Guid.NewGuid().ToString();
            var newTicket = new CrmSupportTicketEntity
            {
                TicketId = ticketId,
                UserTicketCode = ticketNo,
                TicketCreateDate = DateTime.Now,
                TicketCreateById = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                LastActivitySystemStatusId = "WORK_PENDING",
                LastActivityStatusId = "WORK_PENDING",
                LastActivitySystemTypeId = "NOT_ASSIGN",
                LastActivityTypeId = "NOT_ASSIGN",
                LastActivityDateTime = DateTime.Now,
                LastActivityById = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                ContactBookId = contactBookId,
                OrganizationId = contactStatus?.OrganizationId,
                ContactPersonId = contactStatus?.ContactPersonId,
                OrganizationName = contactStatus?.OrganizationName,
                ContactPersonName = contactStatus?.ContactPersonName,
                SystemSessionId = systemSessionId,
                ContactNo = requestMobileNo,
                CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                CreatedOn = DateTime.Now,
                TicketCreateSource = "WEBAPP_WHATSAPP",
                TicketOwner = null,
                TicketTransferReferenceId = null,
                WhatsAppMessage = message,
                IndexDateTime=DateTime.Now,
            };
            await whatsappDbContext.CrmSupportTicketEntity.InsertOneAsync(session, newTicket);
            WhatsAppMessageLog whatsAppMessageLog = new WhatsAppMessageLog
            {
                MessageLogId =Guid.NewGuid().ToString(),
                TicketId = ticketId,
                MessageFrom = requestMobileNo,
                PhoneNoId="1234567890",
                ParentMessageId = null,
                MessageType = "TEXT",
                MessageText = message,
                UserId="e7a1a805-73ca-4254-aea9-54fdsdf35364",
                ContactBookId = contactBookId,
            };
            await whatsappDbContext.WhatsAppMessageLogEntity.InsertOneAsync(session, whatsAppMessageLog);



            return ticketId;
        }

        private async Task UpdateTicketActivity(IClientSessionHandle session, string ticketId,string message,string requestMobileNo,string contactBookId)
        {
            try
            {


            var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
            var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
                .Set(x => x.LastActivityById, "e7a1a805-73ca-4254-aea9-54fdsdf35364")
                .Set(x => x.LastActivitySystemStatusId, "WORK_PENDING")
                .Set(x => x.LastActivityStatusId, "WORK_PENDING")
                .Set(x => x.LastActivitySystemTypeId, "NOT_ASSIGN")
                .Set(x => x.LastActivityTypeId, "NOT_ASSIGN")
                .Set(x=>x.WhatsAppMessage,message)
                .Set(x=>x.IndexDateTime,DateTime.Now)
                .Set(x => x.LastActivityDateTime, DateTime.Now);
            await whatsappDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket, updateTicketActivity);

            // var parentMessageId = whatsappDbContext.WhatsAppMessageLogEntity.AsQueryable()
            //     .Where(x => x.MessageFrom == requestMobileNo && x.TicketId == ticketId).Select(x => x.MessageLogId)
            //     .FirstOrDefault()!.OrderDescending();
            var parentMessageId = whatsappDbContext.WhatsAppMessageLogEntity
                .AsQueryable()
                .Where(x => x.MessageFrom == requestMobileNo && x.TicketId == ticketId)
                .OrderByDescending(x => x.MessageLogId) // Ensure you get the latest message first
                .Select(x => x.MessageLogId)
                .FirstOrDefault();
            // if (parentMessageId != null)
            // {
            //
            // }
            WhatsAppMessageLog whatsAppMessageLog = new WhatsAppMessageLog
            {
                MessageLogId =Guid.NewGuid().ToString(),
                TicketId = ticketId,
                MessageFrom = requestMobileNo,
                PhoneNoId="1234567890",
                ParentMessageId = parentMessageId?.ToString(),
                MessageType = "TEXT",
                MessageText = message,
                UserId="e7a1a805-73ca-4254-aea9-54fdsdf35364",
                ContactBookId = contactBookId,
                MessageSource = "CUSTOMER"
            };
            await whatsappDbContext.WhatsAppMessageLogEntity.InsertOneAsync(session, whatsAppMessageLog);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        private async Task CreateActivity(IClientSessionHandle session, string ticketId, string contactBookId, string systemSessionId, string requestMobileNo, string organizationId, string contactPersonId, string organizationName, string contactPersonName)
        {
            var activityId = Guid.NewGuid().ToString();
            var newActivity = new CrmActivityEntity
            {
                ActivityId = activityId,
                TicketId = ticketId,
                LastActivityStatusId = "WORK_PENDING",
                LastActivityTypeId = "NOT_ASSIGN",
                ContactBookId = contactBookId,
                SystemSessionId = systemSessionId,
                OrganizationId = organizationId,
                ContactPersonId = contactPersonId,
                OrganizationName = organizationName,
                ContactPersonName = contactPersonName,
                ContactNo = requestMobileNo,
                ActivitySourceId = "WEBAPP_WHATSAPP",
                LastActivityDateTime = DateTime.Now,
                CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                CreatedOn = DateTime.Now
            };
            await whatsappDbContext.CrmActivityEntity.InsertOneAsync(session, newActivity);

            var newCommunication = new CrmCommunicationEntity
            {
                CommunicationId = Guid.NewGuid().ToString(),
                CommunicationCategory = "CALL",
                ActivityId = activityId,
                TicketId = ticketId,
                MobileEmailTo = "9136446844",
                MobileEmailFrom = requestMobileNo,
                CommunicationTime = DateTime.Now,
                ContactPersonTo = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                ContactPersonFrom = contactBookId,
                CommunicationType = "CALL",
                CommunicationStatus = "PICKED",
                CreatedBy = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                CreatedOn = DateTime.Now
            };
            await whatsappDbContext.CrmCommunicationEntity.InsertOneAsync(session, newCommunication);

            var newCommunicationSchedule = new CrmCommunicationSchedule
            {
                ContactBookId = contactBookId,
                ContactId = contactPersonId,
                OrganizationId = organizationId,
                TicketId = ticketId,
                CommunicationType = "WHATSAPP",
                CommunicationDetail = requestMobileNo,
                ActivityTypeId = "NOT_ASSIGN",
                ActivityStatusId = "WORK_PENDING",
                ScheduleCreateBy = "e7a18059-73ca-4254-aea9-69a199afb819",
                ScheduleCreateDate = DateTime.Now,
                ScheduleStatus = "PENDING",
                LedgerId = null
            };
            await whatsappDbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session, newCommunicationSchedule);
            var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
            var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId);
            await whatsappDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket, updateTicketActivity);
        }
    }
}
