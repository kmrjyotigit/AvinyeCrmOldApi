// using System.Text.Json;
// using IVR.Service.Models;
//
// namespace IVR.Service;
//
// public class CallEventService(HttpClient httpClient)
// {
//     //  private readonly ApplicationDbContext _dbContext;
//
//  public async Task StartListeningToStream()
//     {
//         var stream = await httpClient.GetStreamAsync("https://konnectprodstream3.knowlarity.com:8200/update-stream/20062e6b-b025-4bee-889a-fb85c160d742/konnect");
//
//         using var reader = new StreamReader(stream);
//         while (!reader.EndOfStream)
//         {
//             var line = await reader.ReadLineAsync();
//
//             if (line?.StartsWith("data: ") == true)
//             {
//                 var jsonData = line.Substring(6);
//                 var callEvent = JsonSerializer.Deserialize<CallEvent>(jsonData);
//
//                 if (callEvent != null)
//                 {
//                     await SaveCallEvent(callEvent);
//                 }
//             }
//         }
//     }
//
//     private Task SaveCallEvent(CallEvent callEvent)
//     {
//         CreateTicketTicketRequest createTicketTicketRequest = new CreateTicketTicketRequest();
//        // createTicketTicketRequest.ticketRecQuestMobileNo = 
//         return Task.CompletedTask;
//         // objExam.objects.AsQueryable().Select(x =>  new TicketRecQuestMobileNo
//             // {
//             //     MobileNo = x.customer_number
//             // }).ToList();
//         // _dbContext.CallEvents.Add(callEvent);
//         // await _dbContext.SaveChangesAsync();
//         // Console.WriteLine($"Saved event {callEvent.Uuid}");
//     }
// }
//}

using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using IVR.Service.Domain.Entity.DB;
using IVR.Service.Domain.Entity.Ticket;


using IVR.Service.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace IVR.Service
{
    
    public class CallEventService
    {
        private readonly HttpClient _httpClient;
        private readonly MongoDbContext _dbContext;
        private readonly MongoClient _client;
        private readonly TimeZoneInfo _indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        public CallEventService(MongoDbContext dbContext, MongoClient client,HttpClient httpClient) 
        {
            _dbContext = dbContext;
            _client = client;
            _httpClient = httpClient;
        }
        public async Task StartListeningToStream()
        {
            try
            {
                await using var stream = await _httpClient.GetStreamAsync("https://konnectprodstream3.knowlarity.com:8200/update-stream/20062e6b-b025-4bee-889a-fb85c160d742/konnect");
                using var reader = new StreamReader(stream);

                bool skipFirstId = true; // Flag to skip the first "id: 1" entry

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();

                    // Skip first ID: 1 entry
                    if (line.StartsWith("id: ") && skipFirstId)
                    {
                        skipFirstId = false;
                        continue;
                    }

                    if (line.StartsWith("data: "))
                    {
                        var jsonData = line.Substring(6).Trim(); // Extract JSON data

                        try
                        {
                            var jsonObject = JsonNode.Parse(jsonData)?.AsObject();
                            if (jsonObject == null) continue;

                            // Extract CustomerNumber, Caller_Id, and Uuid dynamically
                            var extractedValues = ExtractCustomerNumberCallerIdAndUuid(jsonObject);

                            if (extractedValues.HasValue) // Ensure extractedValues is not null
                            {
                                await SaveExtractedValues(extractedValues.Value);
                            }
                        }
                        catch (JsonException ex)
                        {
                            Console.WriteLine($"[ERROR] JSON Parsing Failed: {ex.Message} | Data: {jsonData}");
                        }
                    }
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"[ERROR] HTTP Request Failed: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Unexpected Error: {ex.Message}");
            }
        }

        private static (string? CustomerNumber, string? CallerId, string? Uuid)? ExtractCustomerNumberCallerIdAndUuid(JsonObject jsonObject)
        {
            string? customerNumber = jsonObject.TryGetPropertyValue("CustomerNumber", out var cn) && cn != null ? cn.ToString() : null;
    
            // Handling case variations (caller_id, Caller_Id, CALLER_ID, etc.)
            string? callerId = jsonObject.TryGetPropertyValue("caller_id", out var ci) && ci != null ? ci.ToString() :
                jsonObject.TryGetPropertyValue("Caller_Id", out var ciAlt) && ciAlt != null ? ciAlt.ToString() : null;
    
            // Handling case variations for UUID (uuid, UUID, Uuid, etc.)
            string? uuid = jsonObject.TryGetPropertyValue("uuid", out var u) && u != null ? u.ToString() :
                jsonObject.TryGetPropertyValue("Uuid", out var uAlt) && uAlt != null ? uAlt.ToString() : null;

            // Ensure at least one value is extracted
            if (customerNumber == null && callerId == null && uuid == null)
            {
                return null; // No relevant data found
            }

            return (customerNumber, callerId, uuid); // Correct nullable tuple type

           
        }

        private async Task SaveExtractedValues((string? CustomerNumber, string? CallerId, string? Uuid) extractedValues)
        {
            try
            {
                
                // Simulated async save operation (replace with actual DB call if needed)
                await Task.Delay(10);
                await ProcessMobileNumberAsync(extractedValues.CallerId);
                Console.WriteLine($"[SUCCESS] Extracted Data - " +
                                  $"CustomerNumber: {extractedValues.CustomerNumber ?? "N/A"}, " +
                                  $"Caller_Id: {extractedValues.CallerId ?? "N/A"}, " +
                                  $"Uuid: {extractedValues.Uuid ?? "N/A"}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Saving extracted values failed: {ex.Message}");
            }
        }
         private async Task ProcessMobileNumberAsync(  string ivrMobileNo)
    {
        var session = await _client.StartSessionAsync();
        string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
        session.StartTransaction();

        try
        {
            string requestMobileNo = NormalizeMobileNumber(ivrMobileNo);
            var contactStatus = await GetContactStatusAsync( requestMobileNo);

            if (contactStatus?.SpamStatus != "YES")
            {
                var priorityStatus = await GetPriorityStatusAsync( requestMobileNo);
                string contactBookId = await GetOrCreateContactBookIdAsync( session, contactStatus, requestMobileNo, systemSessionId);
                if (priorityStatus != null)
                {
                    string ticketId = await GetOrCreateTicketIdAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus.SupportStatus);
                    await CreateActivityAndCommunicationAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,priorityStatus.SupportStatus);

                }
                else
                {
                    string ticketId = await GetOrCreateTicketIdAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId,"");
                    await CreateActivityAndCommunicationAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,"");

                }
                await session.CommitTransactionAsync();
            }
        }
        catch (Exception ex)
        {
            await session.AbortTransactionAsync();
            // Log the exception if necessary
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

    private async Task<CrmMstContactBookEntity?> GetContactStatusAsync( string requestMobileNo)
    {
        return await _dbContext.CrmMstContactBookEntity
            .Find(x => x.CommunicationDetail == requestMobileNo)
            .FirstOrDefaultAsync();
    }
    private async Task<CrmSupportPriorityEntity?> GetPriorityStatusAsync( string requestMobileNo)
    {
        try
        {
            return await _dbContext.CrmSupportPriorityEntity
                .Find(x => x.MobileNo == requestMobileNo && x.PrioritySupportStartDateTime <= DateTime.Now && x.PrioritySupportEndDateTime >= DateTime.Now && x.SupportStatus == "ACTIVE")
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    private async Task<string> GetOrCreateContactBookIdAsync( IClientSessionHandle session, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId)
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

    private async Task<string> GetOrCreateTicketIdAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
    {
        var ticketStatus = await _dbContext.CrmSupportTicketEntity
            .Find(x => x.ContactBookId == contactBookId &&
                       x.LastActivityStatusId != "TICKET_CLOSE" &&
                       x.LastActivityStatusId != "TICKET_SOLVED")
            .ToListAsync();
        
        if (ticketStatus.Count == 0)
        {
            return await CreateNewTicketAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
        }
        else
        {
            string ticketId = string.Empty;
            foreach (var ticket in ticketStatus)
            {
                ticketId = ticket.TicketId;
                if (ticket.LastActivityTypeId != "FOR_AMC")
                {
                    await UpdateExistingTicketAsync( session, ticket.TicketId,priorityStatus);
                    ticketId= ticket.TicketId;
                }
                else
                {
                    var amcTicketStatus = await _dbContext.CrmSupportTicketEntity
                        .Find(x => x.ContactBookId == contactBookId &&
                                   x.LastActivityStatusId != "TICKET_CLOSE" &&
                                   x.LastActivityStatusId != "TICKET_SOLVED" && x.LastActivityTypeId != "FOR_AMC")
                        .FirstOrDefaultAsync();
                    if (amcTicketStatus == null)
                    {
                        ticketId=await CreateNewTicketAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
                    }
                    else
                    {
                        ticketId= ticket.TicketId;
                    }
                }
            }
            return ticketId;
        }
    }
    
    // private async Task<string> GetOrCreateTicketIdAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
    // {
    //     var ticketStatus = await applicationDbContext.CrmSupportTicketEntity
    //         .Find(x => x.ContactBookId == contactBookId &&
    //                    x.LastActivityStatusId != "TICKET_CLOSE" &&
    //                    x.LastActivityStatusId != "TICKET_SOLVED")
    //         .FirstOrDefaultAsync();
    //
    //     if (ticketStatus == null)
    //     {
    //         return await CreateNewTicketAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
    //     }
    //     else
    //     {
    //         if (ticketStatus.LastActivityTypeId != "FOR_AMC")
    //         {
    //             await UpdateExistingTicketAsync(applicationDbContext, session, ticketStatus.TicketId,priorityStatus);
    //             return ticketStatus.TicketId;
    //         }
    //         else
    //         {
    //             var amcTicketStatus = await applicationDbContext.CrmSupportTicketEntity
    //                 .Find(x => x.ContactBookId == contactBookId &&
    //                            x.LastActivityStatusId != "TICKET_CLOSE" &&
    //                            x.LastActivityStatusId != "TICKET_SOLVED" && x.LastActivityTypeId != "FOR_AMC")
    //                 .FirstOrDefaultAsync();
    //             if (amcTicketStatus == null)
    //             {
    //                 return await CreateNewTicketAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
    //             }
    //             else
    //             {
    //                 return ticketStatus.TicketId;
    //             }
    //         }
    //     }
    // }

    private async Task<string> CreateNewTicketAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
    {
        var ticketPrefix = await _dbContext.CrmSupportPrefixEntity
            .Find(x => true)
            .FirstOrDefaultAsync();

        string ticketNo = string.Empty;
        if (ticketPrefix != null)
        {
            ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
            var filterPrefix = Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-");
            var updatePrefix = Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1);
            await _dbContext.CrmSupportPrefixEntity.UpdateOneAsync(session, filterPrefix, updatePrefix);
        }

        string ticketId = Guid.NewGuid().ToString();
        string lastActivityTypeId = "NOT_ASSIGN";
        string lastActivitySystemTypeId = "NOT_ASSIGN";
        if (priorityStatus == "ACTIVE")
        {
             lastActivityTypeId = "HIGH_PRIORITY";
             lastActivitySystemTypeId = "HIGH_PRIORITY";
        }
        var crmSupportTicket = new CrmSupportTicketEntity
        {
            TicketId = ticketId,
            UserTicketCode = ticketNo,
            TicketCreateDate = DateTime.Now,
            TicketCreateById = "e7a18059-73ca-4254-aea9-69a199afb819",
            LastActivityStatusId = "WORK_PENDING",
            LastActivitySystemStatusId = "WORK_PENDING",
            LastActivityTypeId = lastActivityTypeId,
            LastActivitySystemTypeId = lastActivitySystemTypeId,
            LastActivityDateTime = DateTime.Now,
            LastActivityById = "e7a18059-73ca-4254-aea9-69a199afb819",
            ContactBookId = contactBookId,
            SystemSessionId = systemSessionId,
            OrganizationId = contactStatus?.OrganizationId,
            ContactPersonId = contactStatus?.ContactPersonId,
            OrganizationName = contactStatus?.OrganizationName,
            ContactPersonName = contactStatus?.ContactPersonName,
            ContactNo = requestMobileNo,
            CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
            CreatedOn = DateTime.Now,
            TicketCreateSource = "WEBAPP_IVR",
            TicketOwner = null,
            TicketTransferReferenceId = null,
            IndexDateTime = DateTime.Now,
        };
        await _dbContext.CrmSupportTicketEntity.InsertOneAsync(session, crmSupportTicket);
        return ticketId;
    }

    private async Task UpdateExistingTicketAsync( IClientSessionHandle session, string ticketId,string priorityStatus)
    {
        string lastActivityTypeId = "NOT_ASSIGN";
        string lastActivitySystemTypeId = "NOT_ASSIGN";
        if (priorityStatus == "ACTIVE")
        {
            lastActivityTypeId = "HIGH_PRIORITY";
            lastActivitySystemTypeId = "HIGH_PRIORITY";
        }
        var filterTicketNotAssigned = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
        var updateTicketActivityNotAssigned = Builders<CrmSupportTicketEntity>.Update
            .Set(x => x.LastActivityById, "e7a18059-73ca-4254-aea9-69a199afb819")
            .Set(x => x.LastActivityStatusId, "WORK_PENDING")
            .Set(x => x.LastActivitySystemStatusId, "WORK_PENDING")
            .Set(x => x.LastActivityTypeId, lastActivityTypeId)
            .Set(x => x.LastActivitySystemTypeId, lastActivitySystemTypeId)
            .Set(x => x.IndexDateTime, DateTime.Now)
            .Set(x => x.LastActivityDateTime, DateTime.Now);
        await _dbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicketNotAssigned, updateTicketActivityNotAssigned);
    }

    private async Task CreateActivityAndCommunicationAsync( IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string ticketId,string priorityStatus)
    {
        string lastActivityTypeId = "NOT_ASSIGN";
        if (priorityStatus == "ACTIVE")
        {
            lastActivityTypeId = "HIGH_PRIORITY";
        }
        var activityId = Guid.NewGuid().ToString();
        var crmSuptActivity = new CrmActivityEntity
        {
            ActivityId = activityId,
            TicketId = ticketId,
            LastActivityStatusId = "WORK_PENDING",
            LastActivityTypeId = lastActivityTypeId,
            ContactBookId = contactBookId,
            SystemSessionId = systemSessionId,
            OrganizationId = contactStatus?.OrganizationId,
            ContactPersonId = contactStatus?.ContactPersonId,
            OrganizationName = contactStatus?.OrganizationName,
            ContactPersonName = contactStatus?.ContactPersonName,
            ContactNo = requestMobileNo,
            ActivitySourceId = "WEBAPP_IVR",
            LastActivityDateTime = DateTime.Now,
            CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
            CreatedOn = DateTime.Now
        };
        await _dbContext.CrmActivityEntity.InsertOneAsync(session, crmSuptActivity);

        var communicationId = Guid.NewGuid().ToString();
        var crmCommunicationEntity = new CrmCommunicationEntity
        {
            CommunicationId = communicationId,
            CommunicationCategory = "CALL",
            ActivityId = activityId,
            TicketId = ticketId,
            MobileEmailTo = "9136446844",
            MobileEmailFrom = requestMobileNo,
            CommunicationTime = DateTime.Now,
            ContactPersonTo = "e7a18059-73ca-4254-aea9-69a199afb819",
            ContactPersonFrom = contactBookId,
            CommunicationType = "CALL",
            CommunicationStatus = "PICKED",
            CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
            CreatedOn = DateTime.Now
        };
        await _dbContext.CrmCommunicationEntity.InsertOneAsync(session, crmCommunicationEntity);

        var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
        var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId);
        await _dbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket, updateTicketActivity);

        var crmCommunicationScheduleEntity = new CrmCommunicationScheduleEntity
        {
            ContactBookId = contactBookId,
            ContactId = contactStatus?.ContactPersonId,
            OrganizationId = contactStatus?.OrganizationId,
            TicketId = ticketId,
            CommunicationType = "WHATSAPP",
            CommunicationDetail = requestMobileNo,
            ActivityTypeId = lastActivityTypeId,
            ActivityStatusId = "WORK_PENDING",
            ScheduleCreateBy = "e7a18059-73ca-4254-aea9-69a199afb819",
            ScheduleCreateDate = DateTime.Now,
            ScheduleStatus = "PENDING",
            LedgerId = null
        };
        await _dbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session, crmCommunicationScheduleEntity);
    }

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        //  public async Task ProcessMobileNumberAsync(string ivrMobileNo)
        // {
        //    
        //     using var session = await _client.StartSessionAsync();
        //     string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
        //     session.StartTransaction();
        //
        //     try
        //     {
        //         string requestMobileNo = NormalizeMobileNumber(ivrMobileNo);
        //         var contactStatus = await GetContactStatusAsync( requestMobileNo);
        //
        //         if (contactStatus?.SpamStatus != "YES")
        //         {
        //             var priorityStatus = await GetPriorityStatusAsync(requestMobileNo);
        //             string contactBookId = await GetOrCreateContactBookIdAsync( session, contactStatus, requestMobileNo, systemSessionId);
        //             if (priorityStatus != null)
        //             {
        //                 string ticketId = await GetOrCreateTicketIdAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus.SupportStatus);
        //                 await CreateActivityAndCommunicationAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,priorityStatus.SupportStatus);
        //
        //             }
        //             else
        //             {
        //                 string ticketId = await GetOrCreateTicketIdAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId,"");
        //                 await CreateActivityAndCommunicationAsync( session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,"");
        //
        //             }
        //             await session.CommitTransactionAsync();
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         await session.AbortTransactionAsync();
        //         // Log the exception if necessary
        //     }
        //     // using var session = await _client.StartSessionAsync();
        //     // string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
        //     // session.StartTransaction();
        //     //
        //     // try
        //     // {
        //     //     string requestMobileNo = NormalizeMobileNumber(ivrMobileNo);
        //     //     var contactStatus = await GetContactStatusAsync(requestMobileNo);
        //     //     var priorityStatus = await GetPriorityStatusAsync(requestMobileNo);
        //     //
        //     //     if (contactStatus?.SpamStatus != "YES")
        //     //     {
        //     //         string contactBookId = await GetOrCreateContactBookIdAsync(session, contactStatus, requestMobileNo, systemSessionId);
        //     //         string ticketId = await GetOrCreateTicketIdAsync(session, contactBookId, contactStatus, requestMobileNo, systemSessionId, priorityStatus?.SupportStatus ?? "");
        //     //
        //     //         await CreateActivityAndCommunicationAsync(session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId, priorityStatus?.SupportStatus ?? "");
        //     //         await session.CommitTransactionAsync();
        //     //     }
        //     // }
        //     // catch (Exception ex)
        //     // {
        //     //     await session.AbortTransactionAsync();
        //     //     Console.WriteLine($"[ERROR] Transaction failed: {ex.Message}");
        //     // }
        // }
        //
        // private string NormalizeMobileNumber(string mobileNo)
        // {
        //     return mobileNo.Length switch
        //     {
        //         11 => mobileNo.Substring(1, 10),
        //         12 => mobileNo.Substring(2, 10),
        //         13 => mobileNo.Substring(3, 10),
        //         _ => mobileNo
        //     };
        // }
        //
        // private async Task<CrmMstContactBookEntity?> GetContactStatusAsync(string requestMobileNo)
        // {
        //     return await _dbContext.CrmMstContactBookEntity
        //         .Find(x => x.CommunicationDetail == requestMobileNo)
        //         .FirstOrDefaultAsync();
        // }
        //
        // private async Task<CrmSupportPriorityEntity?> GetPriorityStatusAsync(string requestMobileNo)
        // {
        //     return await _dbContext.CrmSupportPriorityEntity
        //         .Find(x => x.MobileNo == requestMobileNo && x.PrioritySupportStartDateTime <= DateTime.Now && x.PrioritySupportEndDateTime >= DateTime.Now && x.SupportStatus == "ACTIVE")
        //         .FirstOrDefaultAsync();
        // }
        //
        // private async Task<string> GetOrCreateContactBookIdAsync(IClientSessionHandle session, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId)
        // {
        //     if (contactStatus == null)
        //     {
        //         string contactBookId = Guid.NewGuid().ToString();
        //         var crmMstContactBookEntity = new CrmMstContactBookEntity
        //         {
        //             ContactBookId = contactBookId,
        //             CommunicationDetail = requestMobileNo,
        //             SystemSessionId = systemSessionId,
        //             CommunicationType = "",
        //             CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
        //             CreatedOn = DateTime.Now
        //         };
        //         await _dbContext.CrmMstContactBookEntity.InsertOneAsync(session, crmMstContactBookEntity);
        //         return contactBookId;
        //     }
        //     return contactStatus.ContactBookId;
        // }
        //
        // private async Task<string> GetOrCreateTicketIdAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string priorityStatus)
        // {
        //     var existingTickets = await _dbContext.CrmSupportTicketEntity
        //         .Find(x => x.ContactBookId == contactBookId && x.LastActivityStatusId != "TICKET_CLOSE" && x.LastActivityStatusId != "TICKET_SOLVED")
        //         .ToListAsync();
        //
        //     if (existingTickets.Count == 0)
        //     {
        //         return await CreateNewTicketAsync(session, contactBookId, contactStatus, requestMobileNo, systemSessionId, priorityStatus);
        //     }
        //     else
        //     {
        //         return existingTickets.First().TicketId;
        //     }
        // }
        //
        // private async Task<string> CreateNewTicketAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string priorityStatus)
        // {
        //     var ticketPrefix = await _dbContext.CrmSupportPrefixEntity.Find(x => true).FirstOrDefaultAsync();
        //     string ticketNo = ticketPrefix != null ? ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1) : "TKT-1001";
        //
        //     var crmSupportTicket = new CrmSupportTicketEntity
        //     {
        //         TicketId = Guid.NewGuid()
        //             .ToString(),
        //         UserTicketCode = ticketNo,
        //         TicketCreateDate = DateTime.Now,
        //         TicketCreateById = "e7a18059-73ca-4254-aea9-69a199afb819",
        //         LastActivityStatusId = "WORK_PENDING",
        //         ContactBookId = contactBookId,
        //         SystemSessionId = systemSessionId,
        //         OrganizationId = contactStatus?.OrganizationId,
        //         ContactNo = requestMobileNo,
        //         CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
        //         CreatedOn = DateTime.Now,
        //         TicketCreateSource = null,
        //         TicketOwner = null,
        //         TicketTransferReferenceId = null
        //     };
        //     await _dbContext.CrmSupportTicketEntity.InsertOneAsync(session, crmSupportTicket);
        //     return crmSupportTicket.TicketId;
        // }
        //
        // private async Task CreateActivityAndCommunicationAsync(IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string ticketId, string priorityStatus)
        // {
        //     var crmActivity = new CrmActivityEntity
        //     {
        //         ActivityId = Guid.NewGuid()
        //             .ToString(),
        //         TicketId = ticketId,
        //         LastActivityStatusId = "WORK_PENDING",
        //         ContactBookId = contactBookId,
        //         SystemSessionId = systemSessionId,
        //         OrganizationId = contactStatus?.OrganizationId,
        //         ContactNo = requestMobileNo,
        //         CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
        //         CreatedOn = DateTime.Now,
        //         OrganizationName = null
        //     };
        //     await _dbContext.CrmActivityEntity.InsertOneAsync(session, crmActivity);
        //
        //     var crmCommunication = new CrmCommunicationEntity
        //     {
        //         CommunicationId = Guid.NewGuid()
        //             .ToString(),
        //         ActivityId = crmActivity.ActivityId,
        //         TicketId = ticketId,
        //         MobileEmailFrom = requestMobileNo,
        //         CommunicationTime = DateTime.Now,
        //         CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
        //         CreatedOn = DateTime.Now,
        //         CommunicationCategory = null,
        //         MobileEmailTo = null,
        //         ContactPersonTo = null,
        //         ContactPersonFrom = null,
        //         CommunicationType = null,
        //         CommunicationStatus = null
        //     };
        //     await _dbContext.CrmCommunicationEntity.InsertOneAsync(session, crmCommunication);
        // }

    }
}