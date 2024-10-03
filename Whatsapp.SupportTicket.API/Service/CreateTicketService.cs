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


using System.Collections.Concurrent;
using MongoDB.Driver;
using Whatsapp.SupportTicket.API.Entity.Ticket;
using Whatsapp.SupportTicket.API.Interface;
using Whatsapp.SupportTicket.API.Model;
using System.Threading.Tasks;
using FuzzySharp;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Caching.Memory;

namespace Whatsapp.SupportTicket.API.Service
{
    public class CreateTicketService(IWhatsappDbContext whatsappDbContext, IMemoryCache cache) : ICreateTicketService
    {
        private async Task<List<MessageWorkflowsEntity>?> LoadWorkflowsAsync()
        {
            try
            {
                return await cache.GetOrCreateAsync("WorkflowsCache", async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                    return await whatsappDbContext.MessageWorkflowsEntity.Find(w => w.IsEnabled).ToListAsync();
                    // return await _workflowCollection.Find(w => w.IsEnabled).ToListAsync();
                });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        // private async Task<string?> MatchText(string inputText)
        // {
        //     try
        //     {
        //         var workflows = await LoadWorkflowsAsync();
        //
        //         var bestMatch = new ConcurrentDictionary<string, int>();
        //
        //         // Parallel fuzzy matching for performance
        //         if (workflows != null)
        //             Parallel.ForEach(workflows, workflow =>
        //             {
        //                 foreach (var similarity in workflow.Keywords.Select(keyword => Fuzz.Ratio(inputText, keyword)).Where(similarity => similarity > 40))
        //                 {
        //                     bestMatch.AddOrUpdate(workflow.Action, similarity, (key, oldValue) => Math.Max(oldValue, similarity));
        //                 }
        //             });
        //
        //
        //         // Return the action with the highest similarity score
        //         return bestMatch.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).FirstOrDefault();
        //     }
        //     catch (Exception e)
        //     {
        //         Console.WriteLine(e);
        //         throw;
        //     }
        //     // Load workflows from cache or MongoDB
        //
        // }
        private string NormalizeText(string text)
        {
            return text.ToLower()
                .Replace(",", "")
                .Replace(".", "")
                .Replace("!", "")
                .Replace("?", "")
                .Trim();
        }
        private async Task<string?> MatchText(string inputText)
        {
            try
            {

                var workflows = await LoadWorkflowsAsync();
                var bestMatch = new ConcurrentDictionary<string, double>();

                if (workflows != null)
                {
                    Parallel.ForEach(workflows, workflow =>
                    {
                        foreach (var keyword in workflow.Keywords)
                        {
                            string normalizedInput = NormalizeText(inputText);
                            string normalizedKeyword = NormalizeText(keyword);

                            double similarity = HybridSimilarity(normalizedInput, normalizedKeyword);

                            if (similarity > 0.5) // Set a similarity threshold (e.g., 50%)
                            {
                                bestMatch.AddOrUpdate(workflow.Action, similarity, (key, oldValue) => Math.Max(oldValue, similarity));
                                break;
                            }
                        }
                    });
                }

                // Return the action with the highest similarity score
                return bestMatch.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).FirstOrDefault();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private double JaccardSimilarity(string text1, string text2)
        {
            var set1 = new HashSet<string>(text1.Split(' '));
            var set2 = new HashSet<string>(text2.Split(' '));

            var intersection = set1.Intersect(set2).Count();
            var union = set1.Union(set2).Count();

            return (double)intersection / union;
        }

        private double CosineSimilarity(string text1, string text2)
        {
            var words1 = text1.Split(' ').GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            var words2 = text2.Split(' ').GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());

            var allWords = words1.Keys.Union(words2.Keys);
            var dotProduct = allWords.Sum(word => (words1.ContainsKey(word) ? words1[word] : 0) * (words2.ContainsKey(word) ? words2[word] : 0));
            var magnitude1 = Math.Sqrt(words1.Sum(kv => kv.Value * kv.Value));
            var magnitude2 = Math.Sqrt(words2.Sum(kv => kv.Value * kv.Value));

            return dotProduct / (magnitude1 * magnitude2);
        }

        private double HybridSimilarity(string text1, string text2)
        {
            double jaccard = JaccardSimilarity(text1, text2);
            double cosine = CosineSimilarity(text1, text2);
            int fuzzy = Fuzz.TokenSetRatio(text1, text2);
            // Weighted average
            return (jaccard * 0.4) + (cosine * 0.4) + (fuzzy / 100.0 * 0.2);
        }

        public async Task<string> GenerateTicket(GenerateTicket item)
        {

            try
            {
                var action = await MatchText(item.Message);

                switch (action)
                {
                    case "STOP_TICKET":
                        break;
                    case "ENQUIRY":
                        await GenerateTicketAction(item,"ENQUIRY","ENQUIRY");
                        break;
                    default:
                        await GenerateTicketAction(item,"NOT_ASSIGN","NOT_ASSIGN");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            // Perform fuzzy matching

            return "Ticket generated successfully.";
        }

        private async Task<string> GenerateTicketAction(GenerateTicket item,string lastActivitySystemTypeId,string lastActivityTypeId)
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
                var priorityStatus = await GetPriorityStatusAsync(whatsappDbContext, requestMobileNo);
                if (priorityStatus is { SupportStatus: "ACTIVE" })
                {
                    lastActivitySystemTypeId = "HIGH_PRIORITY";
                    lastActivityTypeId = "HIGH_PRIORITY";
                }

                // var ticketStatus = whatsappDbContext.CrmSupportTicketEntity.AsQueryable()
                //     .Where(x => x.ContactBookId == contactBookId && x.TicketStatus != 0)
                //     .Select(x => new { x.LastActivityTypeId, x.TicketId })
                //     .FirstOrDefault();
                var ticketStatus = await whatsappDbContext.CrmSupportTicketEntity
                    .Find(x => x.ContactBookId == contactBookId && x.LastActivityStatusId != "TICKET_CLOSE" &&
                               x.LastActivityStatusId != "TICKET_SOLVED")
                    .ToListAsync();
                string ticketId = string.Empty;
                if (ticketStatus.Count == 0)
                {
                        ticketId =  await CreateNewTicket(session, contactBookId, systemSessionId,
                        requestMobileNo, item.Message,lastActivitySystemTypeId, lastActivityTypeId);
                        await CreateActivity(session, ticketId, contactBookId, systemSessionId, requestMobileNo,
                            contactStatus?.OrganizationId, contactStatus?.ContactPersonId, contactStatus?.OrganizationName,
                            contactStatus?.ContactPersonName);

                }
                else
                {
                    foreach (var ticket in ticketStatus)
                    {
                        if (ticket.LastActivityTypeId != "FOR_AMC" || ticket.LastActivityTypeId != "DEVELOPMENT_ISSUE")
                        {
                            if (priorityStatus?.SupportStatus != "ACTIVE")
                            {
                                await UpdateTicketActivity(session, ticket.TicketId, item.Message,
                                    requestMobileNo, contactBookId);
                                await CreateActivity(session, ticket.TicketId, contactBookId, systemSessionId, requestMobileNo,
                                    contactStatus?.OrganizationId, contactStatus?.ContactPersonId, contactStatus?.OrganizationName,
                                    contactStatus?.ContactPersonName);
                            }
                            else
                            {
                                await UpdateTicketActivity(session, ticket.TicketId, item.Message,
                                    requestMobileNo, contactBookId, "HIGH_PRIORITY", "HIGH_PRIORITY");
                                await CreateActivity(session, ticket.TicketId, contactBookId, systemSessionId, requestMobileNo,
                                    contactStatus?.OrganizationId, contactStatus?.ContactPersonId, contactStatus?.OrganizationName,
                                    contactStatus?.ContactPersonName);
                            }
                        }
                        else
                        {
                            var amcTicketStatus = await whatsappDbContext.CrmSupportTicketEntity
                                .Find(x => x.ContactBookId == contactBookId &&
                                           x.LastActivityStatusId != "TICKET_CLOSE" &&
                                           x.LastActivityStatusId != "TICKET_SOLVED" && x.LastActivityTypeId != "FOR_AMC")
                                .FirstOrDefaultAsync();
                            if (amcTicketStatus == null)
                            {
                                ticketId =  await CreateNewTicket(session, contactBookId, systemSessionId,
                                    requestMobileNo, item.Message,lastActivitySystemTypeId, lastActivityTypeId);
                                await CreateActivity(session, ticketId, contactBookId, systemSessionId, requestMobileNo,
                                    contactStatus?.OrganizationId, contactStatus?.ContactPersonId, contactStatus?.OrganizationName,
                                    contactStatus?.ContactPersonName);
                            }
                            else
                            {
                                ticketId= ticket.TicketId;
                                // await CreateActivity(session, ticket.TicketId, contactBookId, systemSessionId, requestMobileNo,
                                //     contactStatus?.OrganizationId, contactStatus?.ContactPersonId, contactStatus?.OrganizationName,
                                //     contactStatus?.ContactPersonName);
                            }
                        }
                    }
                }

               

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

        private async Task<string> CreateNewTicket(IClientSessionHandle session, string contactBookId,
            string systemSessionId, string requestMobileNo, string message,string lastActivitySystemTypeId,string lastActivityTypeId)
        {
            var ticketPrefix = await whatsappDbContext.CrmSupportPrefixEntity.Find(_ => true).FirstOrDefaultAsync();
            var ticketNo = ticketPrefix != null
                ? $"{ticketPrefix.TicketPrefix}{ticketPrefix.TicketNo + 1}"
                : string.Empty;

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
                // LastActivitySystemTypeId = "NOT_ASSIGN",
                // LastActivityTypeId = "NOT_ASSIGN",
                 LastActivitySystemTypeId = lastActivitySystemTypeId,
                 LastActivityTypeId = lastActivityTypeId,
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
                IndexDateTime = DateTime.Now,
            };
            await whatsappDbContext.CrmSupportTicketEntity.InsertOneAsync(session, newTicket);
            WhatsAppMessageLog whatsAppMessageLog = new WhatsAppMessageLog
            {
                MessageLogId = Guid.NewGuid().ToString(),
                TicketId = ticketId,
                MessageFrom = requestMobileNo,
                PhoneNoId = "1234567890",
                ParentMessageId = null,
                MessageType = "TEXT",
                MessageText = message,
                UserId = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
                ContactBookId = contactBookId,
            };
            await whatsappDbContext.WhatsAppMessageLogEntity.InsertOneAsync(session, whatsAppMessageLog);



            return ticketId;
        }

        private async Task UpdateTicketActivity(IClientSessionHandle session, string ticketId, string message,
            string requestMobileNo, string contactBookId,string LastActivitySystemTypeId="NOT_ASSIGN",string LastActivityTypeId="NOT_ASSIGN")
        {
            try
            {


                var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
                    .Set(x => x.LastActivityById, "e7a1a805-73ca-4254-aea9-54fdsdf35364")
                    .Set(x => x.LastActivitySystemStatusId, "WORK_PENDING")
                    .Set(x => x.LastActivityStatusId, "WORK_PENDING")
                    .Set(x => x.LastActivitySystemTypeId, LastActivitySystemTypeId)
                    .Set(x => x.LastActivityTypeId, LastActivityTypeId)
                    .Set(x => x.WhatsAppMessage, message)
                    .Set(x => x.IndexDateTime, DateTime.Now)
                    .Set(x => x.LastActivityDateTime, DateTime.Now);
                await whatsappDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket,
                    updateTicketActivity);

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
                    MessageLogId = Guid.NewGuid().ToString(),
                    TicketId = ticketId,
                    MessageFrom = requestMobileNo,
                    PhoneNoId = "1234567890",
                    ParentMessageId = parentMessageId?.ToString(),
                    MessageType = "TEXT",
                    MessageText = message,
                    UserId = "e7a1a805-73ca-4254-aea9-54fdsdf35364",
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

        private async Task CreateActivity(IClientSessionHandle session, string ticketId, string contactBookId,
            string systemSessionId, string requestMobileNo, string organizationId, string contactPersonId,
            string organizationName, string contactPersonName)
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
            var updateTicketActivity =
                Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId);
            await whatsappDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket, updateTicketActivity);
        }

        private async Task<CrmSupportPriorityEntity?> GetPriorityStatusAsync(IWhatsappDbContext whatsappDbContext, string requestMobileNo)
        {
            try
            {
                return await whatsappDbContext.CrmSupportPriorityEntity
                    .Find(x => x.MobileNo == requestMobileNo && x.PrioritySupportStartDateTime <= DateTime.Now && x.PrioritySupportEndDateTime >= DateTime.Now && x.SupportStatus == "ACTIVE")
                    .FirstOrDefaultAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }
         private async Task ClosedTicket(IClientSessionHandle session, string mobileNo, CancellationToken cancellationToken)
        {


            // var supportTicketDetail = whatsappDbContext.CrmSupportTicketEntity.AsQueryable()
            //     .Where(x => x.TicketId == request.TicketId)
            //     .Select(x => new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
            //     .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart)
            //     .FirstOrDefault();
            //
            // var activityStatusManage = new ActivityStatusManage();
            // var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
            // var ticketDetail = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
            //     .Where(x => x.TicketId == request.TicketId);
            // string ticketActivityStatusId = string.Empty;
            //
            //     ticketActivityStatusId= activityStatusManage.SystemStatusActivityStatusCreateAccordingToActivityTypeWithProblem(request.TicketId,
            //          applicationDbContext);
            //     // if (!string.IsNullOrEmpty(ticketActivityStatusId))
            //     // {
            //     //
            //     // }
            //     if (!string.IsNullOrEmpty(ticketActivityStatusId))
            //     {
            //         await supportTicketLastActivityUpdateCommand.TicketLastSystemActivity(applicationDbContext, session,
            //             cancellationToken, systemSessionDetails,
            //             ticketActivityStatusId, systemSessionDetails.SessionId, request.TicketId);
            //     }
            //
            //     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == request.TicketId);
            // var updateTicket = Builders<CrmSupportTicketEntity>.Update
            //     .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
            //     .Set(x => x.TicketCurrentWorkingStatus, null);
            // await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicket, cancellationToken: cancellationToken);
            // var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Where(x => x.TicketId == request.TicketId && x.UserId == request.UserId);
            // var updateTicketLog = Builders<CrmSupportTicketLog>.Update.Set(x => x.ActivityEndTme, DateTime.Now);
            // await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog, updateTicketLog, cancellationToken: cancellationToken);
            // await SendMessageRequest(request, session, cancellationToken);
            // var workLogCommand = new SupportTicketWorkLogCommand();
            // await workLogCommand.TicketWorkLog(
            //     applicationDbContext, session, cancellationToken, systemSessionDetails,
            //     request.UserId, "WORK_END", request.TicketId, "WORK_END",
            //     "TICKET_CLOSED", "WORK_END", "TICKET_CLOSED");
            // var statusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
            // await statusUpdateCommand.UpdateTicketStatus(
            //     applicationDbContext, session, cancellationToken, systemSessionDetails,
            //     request.UserId, "WORK_END", request.TicketId);
            // var userMappingCommand = new SupportTicketUserMappingCommand();
            // await userMappingCommand.CreateTicketMapping(
            //     applicationDbContext, session, cancellationToken, systemSessionDetails,
            //     request.TicketId, request.UserId, "SELF_TRANSFER", "", request.UserId, "NORMAL",
            //     await GetActivityStatus(request.TicketId), await GetActivityType(request.TicketId), "SELF_TRANSFER", "");
            // await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(applicationDbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,"WORK_END","WORK_END","CLOSE_ACTIVITY","","","","","");
        }



    }
}

