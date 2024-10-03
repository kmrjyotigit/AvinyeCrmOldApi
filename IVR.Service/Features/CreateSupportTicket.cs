//
// using System.Net.Http.Headers;
// using IVR.Service.Domain.Entity.Ticket;
// using IVR.Service.Models;
// using MongoDB.Driver;
// using Newtonsoft.Json;
// using TicketRecQuestMobileNo = IVR.Service.Models.TicketRecQuestMobileNo;
//
// namespace IVR.Service.Features;
//
// public class CreateSupportTicket
// {
//     private readonly TimeZoneInfo _indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//     
//
//
//     private List<TicketRecQuestMobileNo> ExtractUniqueMobileNumbers(Response objExam)
//     {
//         return objExam.objects
//             .Select(x => new TicketRecQuestMobileNo { MobileNo = x.customer_number })
//             .DistinctBy(x => x.MobileNo)
//             .ToList();
//     }
//
//     private async Task LogApiCallAsync(ICrMDbContext applicationDbContext, int uniqueMobileNoCount)
//     {
//         var crmIvrApiLogDataEntity = new CrmIvrApiLogDataEntity
//         {
//             ActivityLogId = Guid.NewGuid().ToString(),
//             ActivityLogTime = DateTime.Now,
//             RequestMobileNo = 0,
//             UniqueMobileNo = uniqueMobileNoCount,
//             NoOffTicket = 0,
//             SessionId = 0,
//             SessionStartTime = DateTime.UtcNow,
//             SessionEndTime = DateTime.Now
//         };
//         await applicationDbContext.CrmIvrApiLogDataEntity.InsertOneAsync(crmIvrApiLogDataEntity);
//     }
//
//     public async Task ProcessMobileNumberAsync(ICrMDbContext applicationDbContext, MongoClient client, string ivrMobileNo)
//     {
//         var session = await client.StartSessionAsync();
//         string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
//         session.StartTransaction();
//
//         try
//         {
//             string requestMobileNo = NormalizeMobileNumber(ivrMobileNo);
//             var contactStatus = await GetContactStatusAsync(applicationDbContext, requestMobileNo);
//
//             if (contactStatus?.SpamStatus != "YES")
//             {
//                 var priorityStatus = await GetPriorityStatusAsync(applicationDbContext, requestMobileNo);
//                 string contactBookId = await GetOrCreateContactBookIdAsync(applicationDbContext, session, contactStatus, requestMobileNo, systemSessionId);
//                 if (priorityStatus != null)
//                 {
//                     string ticketId = await GetOrCreateTicketIdAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus.SupportStatus);
//                     await CreateActivityAndCommunicationAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,priorityStatus.SupportStatus);
//
//                 }
//                 else
//                 {
//                     string ticketId = await GetOrCreateTicketIdAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,"");
//                     await CreateActivityAndCommunicationAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,"");
//
//                 }
//                 await session.CommitTransactionAsync();
//             }
//         }
//         catch (Exception ex)
//         {
//             await session.AbortTransactionAsync();
//             // Log the exception if necessary
//         }
//     }
//
//     private string NormalizeMobileNumber(string mobileNo)
//     {
//         return mobileNo.Length switch
//         {
//             11 => mobileNo.Substring(1, 10),
//             12 => mobileNo.Substring(2, 10),
//             13 => mobileNo.Substring(3, 10),
//             _ => mobileNo
//         };
//     }
//
//     private async Task<CrmMstContactBookEntity?> GetContactStatusAsync(ICrMDbContext applicationDbContext, string requestMobileNo)
//     {
//         return await applicationDbContext.CrmMstContactBookEntity
//             .Find(x => x.CommunicationDetail == requestMobileNo)
//             .FirstOrDefaultAsync();
//     }
//     private async Task<CrmSupportPriorityEntity?> GetPriorityStatusAsync(ICrMDbContext applicationDbContext, string requestMobileNo)
//     {
//         try
//         {
//             return await applicationDbContext.CrmSupportPriorityEntity
//                 .Find(x => x.MobileNo == requestMobileNo && x.PrioritySupportStartDateTime <= DateTime.Now && x.PrioritySupportEndDateTime >= DateTime.Now && x.SupportStatus == "ACTIVE")
//                 .FirstOrDefaultAsync();
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             throw;
//         }
//
//     }
//
//     private async Task<string> GetOrCreateContactBookIdAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId)
//     {
//         if (contactStatus == null)
//         {
//             string contactBookId = Guid.NewGuid().ToString();
//             var crmMstContactBookEntity = new CrmMstContactBookEntity
//             {
//                 ContactBookId = contactBookId,
//                 CommunicationDetail = requestMobileNo,
//                 SystemSessionId = systemSessionId,
//                 CommunicationType = "",
//                 CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                 CreatedOn = DateTime.Now
//             };
//             await applicationDbContext.CrmMstContactBookEntity.InsertOneAsync(session, crmMstContactBookEntity);
//             return contactBookId;
//         }
//         return contactStatus.ContactBookId;
//     }
//
//     private async Task<string> GetOrCreateTicketIdAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
//     {
//         var ticketStatus = await applicationDbContext.CrmSupportTicketEntity
//             .Find(x => x.ContactBookId == contactBookId &&
//                        x.LastActivityStatusId != "TICKET_CLOSE" &&
//                        x.LastActivityStatusId != "TICKET_SOLVED")
//             .ToListAsync();
//         
//         if (ticketStatus.Count == 0)
//         {
//             return await CreateNewTicketAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
//         }
//         else
//         {
//             string ticketId = string.Empty;
//             foreach (var ticket in ticketStatus)
//             {
//                 ticketId = ticket.TicketId;
//                 if (ticket.LastActivityTypeId != "FOR_AMC")
//                 {
//                     await UpdateExistingTicketAsync(applicationDbContext, session, ticket.TicketId,priorityStatus);
//                     ticketId= ticket.TicketId;
//                 }
//                 else
//                 {
//                     var amcTicketStatus = await applicationDbContext.CrmSupportTicketEntity
//                         .Find(x => x.ContactBookId == contactBookId &&
//                                    x.LastActivityStatusId != "TICKET_CLOSE" &&
//                                    x.LastActivityStatusId != "TICKET_SOLVED" && x.LastActivityTypeId != "FOR_AMC")
//                         .FirstOrDefaultAsync();
//                     if (amcTicketStatus == null)
//                     {
//                         ticketId=await CreateNewTicketAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
//                     }
//                     else
//                     {
//                         ticketId= ticket.TicketId;
//                     }
//                 }
//             }
//             return ticketId;
//         }
//     }
//     
//     
//
//     private async Task<string> CreateNewTicketAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
//     {
//         var ticketPrefix = await applicationDbContext.CrmSupportPrefixEntity
//             .Find(x => true)
//             .FirstOrDefaultAsync();
//
//         string ticketNo = string.Empty;
//         if (ticketPrefix != null)
//         {
//             ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
//             var filterPrefix = Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-");
//             var updatePrefix = Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1);
//             await applicationDbContext.CrmSupportPrefixEntity.UpdateOneAsync(session, filterPrefix, updatePrefix);
//         }
//
//         string ticketId = Guid.NewGuid().ToString();
//         string lastActivityTypeId = "NOT_ASSIGN";
//         string lastActivitySystemTypeId = "NOT_ASSIGN";
//         if (priorityStatus == "ACTIVE")
//         {
//              lastActivityTypeId = "HIGH_PRIORITY";
//              lastActivitySystemTypeId = "HIGH_PRIORITY";
//         }
//         var crmSupportTicket = new CrmSupportTicketEntity
//         {
//             TicketId = ticketId,
//             UserTicketCode = ticketNo,
//             TicketCreateDate = DateTime.Now,
//             TicketCreateById = "e7a18059-73ca-4254-aea9-69a199afb819",
//             LastActivityStatusId = "WORK_PENDING",
//             LastActivitySystemStatusId = "WORK_PENDING",
//             LastActivityTypeId = lastActivityTypeId,
//             LastActivitySystemTypeId = lastActivitySystemTypeId,
//             LastActivityDateTime = DateTime.Now,
//             LastActivityById = "e7a18059-73ca-4254-aea9-69a199afb819",
//             ContactBookId = contactBookId,
//             SystemSessionId = systemSessionId,
//             OrganizationId = contactStatus?.OrganizationId,
//             ContactPersonId = contactStatus?.ContactPersonId,
//             OrganizationName = contactStatus?.OrganizationName,
//             ContactPersonName = contactStatus?.ContactPersonName,
//             ContactNo = requestMobileNo,
//             CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//             CreatedOn = DateTime.Now,
//             TicketCreateSource = "WEBAPP_IVR",
//             TicketOwner = null,
//             TicketTransferReferenceId = null,
//             IndexDateTime = DateTime.Now,
//         };
//         await applicationDbContext.CrmSupportTicketEntity.InsertOneAsync(session, crmSupportTicket);
//         return ticketId;
//     }
//
//     private async Task UpdateExistingTicketAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string ticketId,string priorityStatus)
//     {
//         string lastActivityTypeId = "NOT_ASSIGN";
//         string lastActivitySystemTypeId = "NOT_ASSIGN";
//         if (priorityStatus == "ACTIVE")
//         {
//             lastActivityTypeId = "HIGH_PRIORITY";
//             lastActivitySystemTypeId = "HIGH_PRIORITY";
//         }
//         var filterTicketNotAssigned = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//         var updateTicketActivityNotAssigned = Builders<CrmSupportTicketEntity>.Update
//             .Set(x => x.LastActivityById, "e7a18059-73ca-4254-aea9-69a199afb819")
//             .Set(x => x.LastActivityStatusId, "WORK_PENDING")
//             .Set(x => x.LastActivitySystemStatusId, "WORK_PENDING")
//             .Set(x => x.LastActivityTypeId, lastActivityTypeId)
//             .Set(x => x.LastActivitySystemTypeId, lastActivitySystemTypeId)
//             .Set(x => x.IndexDateTime, DateTime.Now)
//             .Set(x => x.LastActivityDateTime, DateTime.Now);
//         await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicketNotAssigned, updateTicketActivityNotAssigned);
//     }
//
//     private async Task CreateActivityAndCommunicationAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string ticketId,string priorityStatus)
//     {
//         string lastActivityTypeId = "NOT_ASSIGN";
//         if (priorityStatus == "ACTIVE")
//         {
//             lastActivityTypeId = "HIGH_PRIORITY";
//         }
//         var activityId = Guid.NewGuid().ToString();
//         var crmSuptActivity = new CrmActivityEntity
//         {
//             ActivityId = activityId,
//             TicketId = ticketId,
//             LastActivityStatusId = "WORK_PENDING",
//             LastActivityTypeId = lastActivityTypeId,
//             ContactBookId = contactBookId,
//             SystemSessionId = systemSessionId,
//             OrganizationId = contactStatus?.OrganizationId,
//             ContactPersonId = contactStatus?.ContactPersonId,
//             OrganizationName = contactStatus?.OrganizationName,
//             ContactPersonName = contactStatus?.ContactPersonName,
//             ContactNo = requestMobileNo,
//             ActivitySourceId = "WEBAPP_IVR",
//             LastActivityDateTime = DateTime.Now,
//             CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//             CreatedOn = DateTime.Now
//         };
//         await applicationDbContext.CrmActivityEntity.InsertOneAsync(session, crmSuptActivity);
//
//         var communicationId = Guid.NewGuid().ToString();
//         var crmCommunicationEntity = new CrmCommunicationEntity
//         {
//             CommunicationId = communicationId,
//             CommunicationCategory = "CALL",
//             ActivityId = activityId,
//             TicketId = ticketId,
//             MobileEmailTo = "9136446844",
//             MobileEmailFrom = requestMobileNo,
//             CommunicationTime = DateTime.Now,
//             ContactPersonTo = "e7a18059-73ca-4254-aea9-69a199afb819",
//             ContactPersonFrom = contactBookId,
//             CommunicationType = "CALL",
//             CommunicationStatus = "PICKED",
//             CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//             CreatedOn = DateTime.Now
//         };
//         await applicationDbContext.CrmCommunicationEntity.InsertOneAsync(session, crmCommunicationEntity);
//
//         var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//         var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId);
//         await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket, updateTicketActivity);
//
//         var crmCommunicationScheduleEntity = new CrmCommunicationScheduleEntity
//         {
//             ContactBookId = contactBookId,
//             ContactId = contactStatus?.ContactPersonId,
//             OrganizationId = contactStatus?.OrganizationId,
//             TicketId = ticketId,
//             CommunicationType = "WHATSAPP",
//             CommunicationDetail = requestMobileNo,
//             ActivityTypeId = lastActivityTypeId,
//             ActivityStatusId = "WORK_PENDING",
//             ScheduleCreateBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//             ScheduleCreateDate = DateTime.Now,
//             ScheduleStatus = "PENDING",
//             LedgerId = null
//         };
//         await applicationDbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session, crmCommunicationScheduleEntity);
//     }
// }

using IVR.Service.Domain.Entity.DB;
using IVR.Service.Domain.Entity.Ticket;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IVR.Service.Features
{
    public class CreateSupportTicket
    {
        private readonly MongoDbContext _dbContext;
        private readonly MongoClient _client;
        private readonly TimeZoneInfo _indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        public CreateSupportTicket(MongoDbContext dbContext, MongoClient client)
        {
            _dbContext = dbContext;
            _client = client;
        }

        public async Task ProcessMobileNumberAsync(string ivrMobileNo)
        {
            using var session = await _client.StartSessionAsync();
            string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
            session.StartTransaction();

            try
            {
                string requestMobileNo = NormalizeMobileNumber(ivrMobileNo);
                var contactStatus = await GetContactStatusAsync(requestMobileNo);
                var priorityStatus = await GetPriorityStatusAsync(requestMobileNo);

                if (contactStatus?.SpamStatus != "YES")
                {
                    string contactBookId = await GetOrCreateContactBookIdAsync(session, contactStatus, requestMobileNo, systemSessionId);
                    string ticketId = await GetOrCreateTicketIdAsync(session, contactBookId, contactStatus, requestMobileNo, systemSessionId, priorityStatus?.SupportStatus ?? "");

                    await CreateActivityAndCommunicationAsync(session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId, priorityStatus?.SupportStatus ?? "");
                    await session.CommitTransactionAsync();
                }
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync();
                Console.WriteLine($"[ERROR] Transaction failed: {ex.Message}");
            }
        }

        private string NormalizeMobileNumber(string mobileNo)
        {
            return mobileNo.Length switch
            {
                11 => mobileNo.Substring(1, 10),
                12 => mobileNo.Substring(2, 10),
                13 => mobileNo.Substring(3, 10),
                _ => mobileNo
            };
        }

        private async Task<CrmMstContactBookEntity?> GetContactStatusAsync(string requestMobileNo)
        {
            return await _dbContext.CrmMstContactBookEntity
                .Find(x => x.CommunicationDetail == requestMobileNo)
                .FirstOrDefaultAsync();
        }

        private async Task<CrmSupportPriorityEntity?> GetPriorityStatusAsync(string requestMobileNo)
        {
            return await _dbContext.CrmSupportPriorityEntity
                .Find(x => x.MobileNo == requestMobileNo && x.PrioritySupportStartDateTime <= DateTime.Now && x.PrioritySupportEndDateTime >= DateTime.Now && x.SupportStatus == "ACTIVE")
                .FirstOrDefaultAsync();
        }

        private async Task<string> GetOrCreateContactBookIdAsync(IClientSessionHandle session, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId)
        {
            if (contactStatus == null)
            {
                string contactBookId = Guid.NewGuid().ToString();
                var crmMstContactBookEntity = new CrmMstContactBookEntity
                {
                    ContactBookId = contactBookId,
                    CommunicationDetail = requestMobileNo,
                    SystemSessionId = systemSessionId,
                    CommunicationType = "",
                    CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
                    CreatedOn = DateTime.Now
                };
                await _dbContext.CrmMstContactBookEntity.InsertOneAsync(session, crmMstContactBookEntity);
                return contactBookId;
            }
            return contactStatus.ContactBookId;
        }

        private async Task<string> GetOrCreateTicketIdAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string priorityStatus)
        {
            var existingTickets = await _dbContext.CrmSupportTicketEntity
                .Find(x => x.ContactBookId == contactBookId && x.LastActivityStatusId != "TICKET_CLOSE" && x.LastActivityStatusId != "TICKET_SOLVED")
                .ToListAsync();

            if (existingTickets.Count == 0)
            {
                return await CreateNewTicketAsync(session, contactBookId, contactStatus, requestMobileNo, systemSessionId, priorityStatus);
            }
            else
            {
                return existingTickets.First().TicketId;
            }
        }

        private async Task<string> CreateNewTicketAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string priorityStatus)
        {
            var ticketPrefix = await _dbContext.CrmSupportPrefixEntity.Find(x => true).FirstOrDefaultAsync();
            string ticketNo = ticketPrefix != null ? ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1) : "TKT-1001";

            var crmSupportTicket = new CrmSupportTicketEntity
            {
                TicketId = Guid.NewGuid()
                    .ToString(),
                UserTicketCode = ticketNo,
                TicketCreateDate = DateTime.Now,
                TicketCreateById = "e7a18059-73ca-4254-aea9-69a199afb819",
                LastActivityStatusId = "WORK_PENDING",
                ContactBookId = contactBookId,
                SystemSessionId = systemSessionId,
                OrganizationId = contactStatus?.OrganizationId,
                ContactNo = requestMobileNo,
                CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
                CreatedOn = DateTime.Now,
                TicketCreateSource = null,
                TicketOwner = null,
                TicketTransferReferenceId = null
            };
            await _dbContext.CrmSupportTicketEntity.InsertOneAsync(session, crmSupportTicket);
            return crmSupportTicket.TicketId;
        }

        private async Task CreateActivityAndCommunicationAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string ticketId, string priorityStatus)
        {
            var crmActivity = new CrmActivityEntity
            {
                ActivityId = Guid.NewGuid()
                    .ToString(),
                TicketId = ticketId,
                LastActivityStatusId = "WORK_PENDING",
                ContactBookId = contactBookId,
                SystemSessionId = systemSessionId,
                OrganizationId = contactStatus?.OrganizationId,
                ContactNo = requestMobileNo,
                CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
                CreatedOn = DateTime.Now,
                OrganizationName = null
            };
            await _dbContext.CrmActivityEntity.InsertOneAsync(session, crmActivity);

            var crmCommunication = new CrmCommunicationEntity
            {
                CommunicationId = Guid.NewGuid()
                    .ToString(),
                ActivityId = crmActivity.ActivityId,
                TicketId = ticketId,
                MobileEmailFrom = requestMobileNo,
                CommunicationTime = DateTime.Now,
                CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
                CreatedOn = DateTime.Now,
                CommunicationCategory = null,
                MobileEmailTo = null,
                ContactPersonTo = null,
                ContactPersonFrom = null,
                CommunicationType = null,
                CommunicationStatus = null
            };
            await _dbContext.CrmCommunicationEntity.InsertOneAsync(session, crmCommunication);
        }
    }
}
