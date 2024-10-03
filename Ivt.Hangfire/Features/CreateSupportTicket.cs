// using System.Net.Http.Headers;
// using Ivt.Hangfire.Domain.Entity.Ticket;
// using Ivt.Hangfire.Interface;
// using Ivt.Hangfire.Models;
// using MongoDB.Driver;
// using Newtonsoft.Json;
// using TicketRecQuestMobileNo = Ivt.Hangfire.Models.TicketRecQuestMobileNo;
//
// namespace Ivt.Hangfire.Features;
//
// public class CreateSupportTicket
// {
//     public async Task CreateIvrTicket(ICrMDbContext applicationDbContext)
//     {
//         TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//         var client = new MongoClient(applicationDbContext.ConnectionStrings);
//         DateTime apiStartTime = applicationDbContext.CrmIvrApiLogDataEntity.AsQueryable()
//             .OrderByDescending(x => x.ActivityLogTime).Select(x=>x.ActivityLogTime).FirstOrDefault();
//         HttpClient httpClient = new HttpClient();
//         //DateTime utcDateTime = apiStartTime;
//         DateTime istTime = TimeZoneInfo.ConvertTimeFromUtc(apiStartTime.ToUniversalTime(), indiaTimeZone);
//         httpClient.DefaultRequestHeaders.Add("channel", "Basic");
//         httpClient.DefaultRequestHeaders.Add("channel", "Basic");
//         httpClient.DefaultRequestHeaders.Add("x-api-key", "FCuHkpmxisQGVM0nMjLc85CwXc8pckE1camKBSS0");
//         httpClient.DefaultRequestHeaders.Add("Authorization", "20062e6b-b025-4bee-889a-fb85c160d742");
//         httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//         httpClient.DefaultRequestHeaders.Add("cache-control", "no-cache");
//         // HttpResponseMessage response = httpClient.GetAsync("https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time=" + dt1.Rows[0][0].ToString() + "&end_time=" + dt1.Rows[0][1].ToString() + "&limit=200", cancellationToken).Result;
//         HttpResponseMessage response = httpClient
//             .GetAsync(
//                 "https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time=" +istTime +"&end_time="+DateTime.Now+"&limit=200")
//
//              // .GetAsync(
//              //     "https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time=2024-06-06 01:23:05&end_time=2024-06-07 12:10:00&limit=200")
//             .Result;
//         if (response.IsSuccessStatusCode)
//         {
//             var responses = response.Content.ReadAsStringAsync().Result;
//             Response? objExam = JsonConvert.DeserializeObject<Response>(responses);
//             if (objExam != null)
//             {
//                 IEnumerable<TicketRecQuestMobileNo> ticketRecQuestMobileNo = objExam.objects.AsQueryable().Select(x =>
//                     new TicketRecQuestMobileNo
//                     {
//                         MobileNo = x.customer_number
//                     }).ToList().DistinctBy(x=>x.MobileNo);
//
//                 CrmIvrApiLogDataEntity crmIvrApiLogDataEntity = new CrmIvrApiLogDataEntity
//                 {
//                     ActivityLogId = Guid.NewGuid()
//                         .ToString(),
//                     ActivityLogTime = DateTime.Now,
//                     RequestMobileNo = 0,
//                     UniqueMobileNo = ticketRecQuestMobileNo.Count(),
//                     NoOffTicket = 0,
//                     SessionId = 0,
//                     SessionStartTime = DateTime.UtcNow,
//                     SessionEndTime = DateTime.Now
//
//                 };
//                 await applicationDbContext.CrmIvrApiLogDataEntity.InsertOneAsync(crmIvrApiLogDataEntity);
//                     foreach (var ivrMobileNo in ticketRecQuestMobileNo)
//                     {
//                         int counter = 1;
//
//                         var session = await client.StartSessionAsync();
//                         string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
//                         session.StartTransaction();
//                         try
//                         {
//                             string contactBookId;
//                             string contactBookDetailId;
//                             string ticketNo = string.Empty;
//                             string? organizationName = string.Empty;
//                             string? contactPersonName = string.Empty;
//                             string requestMobileNo = string.Empty;
//                             if (ivrMobileNo.MobileNo.Length == 12)
//                             {
//                                 requestMobileNo = ivrMobileNo.MobileNo.Substring(2, 10);
//                             }
//                             else if (ivrMobileNo.MobileNo.Length == 13)
//                             {
//                                 requestMobileNo = ivrMobileNo.MobileNo.Substring(3, 10);
//                             }
//                             else
//                             {
//                                 requestMobileNo =ivrMobileNo.MobileNo;
//                             }
//
//                             var contactStatus = await applicationDbContext
//                                 .CrmMstContactBookEntity
//                                 .FindAsync(x => x.CommunicationDetail == requestMobileNo).Result.FirstOrDefaultAsync();
//                             if (contactStatus == null)
//                             {
//                                 contactBookId = Guid.NewGuid().ToString();
//                                 CrmMstContactBookEntity crmMstContactBookEntity = new CrmMstContactBookEntity
//                                 {
//                                     ContactBookId = contactBookId,
//                                     CommunicationDetail = requestMobileNo,
//                                     SystemSessionId = systemSessionId,
//                                     CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
//                                     CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     CreatedOn = System.DateTime.Now
//                                 };
//                                 await applicationDbContext.CrmMstContactBookEntity
//                                     .InsertOneAsync(session, crmMstContactBookEntity);
//                             }
//                             else
//                             {
//                                 // //var CrmMstContactBook = await applicationDbContext.CrmMstContactBookEntity
//                                 //     .FindAsync(x => x.CommunicationDetail == requestMobileNo).Result.FirstOrDefaultAsync();
//                                 // organizationName = CrmMstContactBook.OrganizationName;
//                                 // contactPersonName = CrmMstContactBook.ContactPersonName;
//                                 contactBookId = contactStatus.ContactBookId;
//                             }
//
//
//                             // var ticketStatus = applicationDbContext.CrmSupportTicketEntity.AsQueryable()
//                             //     .Where(x => x.ContactBookId == contactBookId && x.TicketStatus != 0)
//                             //     .Select(x => new { x.LastActivityTypeId, x.TicketId }).FirstOrDefault();
//                             var ticketStatus = await applicationDbContext.CrmSupportTicketEntity
//                                 .Find(x => x.ContactBookId == contactBookId && x.LastActivityStatusId != "TICKET_CLOSE"  && x.LastActivityStatusId != "TICKET_SOLVED")
//                                 .FirstOrDefaultAsync();
//                             string ticketId;
//                             if (ticketStatus == null)
//                             {
//                                 //Create New Ticket
//                                 var ticketPrefix = await applicationDbContext.CrmSupportPrefixEntity
//                                     .FindAsync(x => true).Result
//                                     .FirstOrDefaultAsync();
//                                 if (ticketPrefix != null)
//                                 {
//                                     ticketNo = ticketPrefix.TicketPrefix +
//                                                Convert.ToString(ticketPrefix.TicketNo + counter);
//                                 }
//
//                                 //Update Ticket No
//                                 var filterPrefix = Builders<CrmSupportPrefixEntity>.Filter
//                                     .Eq(x => x.TicketPrefix, "XST-");
//                                 var updatePrefix =
//                                     Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo,
//                                         ticketPrefix?.TicketNo + counter);
//                                 await applicationDbContext.CrmSupportPrefixEntity.UpdateOneAsync(session, filterPrefix,
//                                     updatePrefix);
//                                 //End Update
//                                 ticketId = Guid.NewGuid()
//                                     .ToString();
//                                 CrmSupportTicketEntity crmSupportTicket = new CrmSupportTicketEntity
//                                 {
//                                     TicketId = ticketId,
//                                     UserTicketCode = ticketNo,
//                                     TicketCreateDate = DateTime.Now,
//                                     TicketCreateById = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     LastActivityStatusId = "WORK_PENDING",
//                                     LastActivityTypeId = "NOT_ASSIGN",
//                                     LastActivityDateTime = DateTime.Now,
//                                     LastActivityById = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     ContactBookId = contactBookId,
//                                     SystemSessionId = systemSessionId,
//                                     OrganizationId = contactStatus?.OrganizationId,
//                                     ContactPersonId = contactStatus?.ContactPersonId,
//                                     OrganizationName = contactStatus?.OrganizationName,
//                                     ContactPersonName = contactStatus?.ContactPersonName,
//                                     ContactNo = requestMobileNo,
//                                     CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     CreatedOn = DateTime.Now,
//                                     TicketCreateSource = "WEBAPP_IVR"
//
//                                 };
//                                 await applicationDbContext.CrmSupportTicketEntity
//                                         .InsertOneAsync(session, crmSupportTicket)
//                                     ;
//                             }
//                             else
//                             {
//                                 //Ticket Found
//                                 ticketId = ticketStatus.TicketId;
//                                 var filterTicketNotAssigned =
//                                     Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//                                 var updateTicketActivityNotAssigned = Builders<CrmSupportTicketEntity>.Update
//                                         .Set(x => x.LastActivityById, "e7a18059-73ca-4254-aea9-69a199afb819")
//                                         .Set(x => x.LastActivityStatusId, "WORK_PENDING")
//                                         .Set(x => x.LastActivityTypeId, "NOT_ASSIGN")
//                                         .Set(x => x.LastActivityDateTime, DateTime.Now)
//                                     ;
//                                 await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session,
//                                     filterTicketNotAssigned, updateTicketActivityNotAssigned);
//                             }
//
//                             //End Ticket
//                             //Create Activity
//                             var activityId = Guid.NewGuid().ToString();
//                             CrmActivityEntity crmSuptActivity = new CrmActivityEntity
//                             {
//                                 ActivityId = activityId,
//                                 TicketId = ticketId,
//                                 LastActivityStatusId = "WORK_PENDING",
//                                 LastActivityTypeId = "NOT_ASSIGN",
//                                 ContactBookId = contactBookId,
//                                 SystemSessionId = systemSessionId,
//                                 OrganizationId = contactStatus?.OrganizationId,
//                                 ContactPersonId = contactStatus?.ContactPersonId,
//                                 OrganizationName = contactStatus?.OrganizationName,
//                                 ContactPersonName = contactStatus?.ContactPersonName,
//                                 ContactNo = requestMobileNo,
//                                 ActivitySourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
//                                 LastActivityDateTime = DateTime.Now,
//                                 CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                 CreatedOn = DateTime.Now,
//
//
//                             };
//                             await applicationDbContext.CrmActivityEntity
//                                 .InsertOneAsync(session, crmSuptActivity)
//                                 .ConfigureAwait(false);
//                             //End Activity
//                             //Call Log Activity
//                             var communicationId = Guid.NewGuid().ToString();
//                             var crmCommunicationEntity = new CrmCommunicationEntity
//                             {
//                                 CommunicationId = communicationId,
//                                 CommunicationCategory = "CALL",
//                                 ActivityId = activityId,
//                                 TicketId = ticketId,
//                                 MobileEmailTo = "9136446844",
//                                 MobileEmailFrom = requestMobileNo,
//                                 CommunicationTime = DateTime.Now,
//                                 ContactPersonTo = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                 ContactPersonFrom = contactBookId,
//                                 CommunicationType = "CALL",
//                                 CommunicationStatus = "PICKED",
//                                 CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                 CreatedOn = DateTime.Now,
//                             };
//                             await applicationDbContext.CrmCommunicationEntity
//                                 .InsertOneAsync(session, crmCommunicationEntity);
//                             //Update Ticket Activity
//                             var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//                             var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                                 .Set(x => x.LastActivityReferenceId, activityId);
//                             await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket,
//                                 updateTicketActivity);
//                             //Update Contact Book
//                            // counter = counter + 1;
//                            CrmCommunicationScheduleEntity crmCommunicationScheduleEntity =
//                                new CrmCommunicationScheduleEntity
//                                {
//                                    ContactBookId = contactBookId,
//                                    ContactId = contactStatus?.ContactPersonId,
//                                    OrganizationId = contactStatus?.OrganizationId,
//                                    TicketId = ticketId,
//                                    CommunicationType = "WHATSAPP",
//                                    CommunicationDetail = requestMobileNo,
//                                    ActivityTypeId = "NOT_ASSIGN",
//                                    ActivityStatusId = "WORK_PENDING",
//                                    ScheduleCreateBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                    ScheduleCreateDate = DateTime.Now,
//                                    ScheduleStatus = "PENDING",
//                                    LedgerId = null,
//                                };
//                            await applicationDbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session,
//                                crmCommunicationScheduleEntity);
//
//                             await session.CommitTransactionAsync();
//                         }
//                         catch (Exception ex)
//                         {
//                             await session.AbortTransactionAsync();
//                             //return "";
//                         }
//                         //return "SUCCESS";
//                     }
//             }
//         }
//     }
// }

//
// using System.Net.Http.Headers;
// using Ivt.Hangfire.Domain.Entity.Ticket;
// using Ivt.Hangfire.Interface;
// using Ivt.Hangfire.Models;
// using MongoDB.Driver;
// using Newtonsoft.Json;
// using TicketRecQuestMobileNo = Ivt.Hangfire.Models.TicketRecQuestMobileNo;
//
// namespace Ivt.Hangfire.Features;
//
// public class CreateSupportTicket
// {
//     public async Task CreateIvrTicket(ICrMDbContext applicationDbContext)
//     {
//         try
//         {
//
//
//             // Define the India Standard Time timezone
//             TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
//
//             // Initialize MongoDB client
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//
//             // Fetch the latest ActivityLogTime from CrmIvrApiLogDataEntity
//             DateTime apiStartTime = applicationDbContext.CrmIvrApiLogDataEntity
//                 .AsQueryable()
//                 .OrderByDescending(x => x.ActivityLogTime)
//                 .Select(x => x.ActivityLogTime)
//                 .FirstOrDefault();
//
//             // Initialize HttpClient and set headers
//             HttpClient httpClient = new HttpClient();
//             DateTime istTime = TimeZoneInfo.ConvertTimeFromUtc(apiStartTime.ToUniversalTime(), indiaTimeZone);
//             httpClient.DefaultRequestHeaders.Add("channel", "Basic");
//             httpClient.DefaultRequestHeaders.Add("x-api-key", "FCuHkpmxisQGVM0nMjLc85CwXc8pckE1camKBSS0");
//             httpClient.DefaultRequestHeaders.Add("Authorization", "20062e6b-b025-4bee-889a-fb85c160d742");
//             httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//             httpClient.DefaultRequestHeaders.Add("cache-control", "no-cache");
//
//             // Call external API to fetch call logs
//             HttpResponseMessage response = await httpClient.GetAsync(
//                 $"https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time={istTime}&end_time={DateTime.Now}&limit=200"
//             );
//
//             if (response.IsSuccessStatusCode)
//             {
//                 var responses = await response.Content.ReadAsStringAsync();
//                 Response? objExam = JsonConvert.DeserializeObject<Response>(responses);
//                 if (objExam != null)
//                 {
//                     // Extract unique mobile numbers from the response
//                     var ticketRecQuestMobileNo = objExam.objects
//                         .Select(x => new TicketRecQuestMobileNo { MobileNo = x.customer_number })
//                         .DistinctBy(x => x.MobileNo)
//                         .ToList();
//
//                     // Log the API call in CrmIvrApiLogDataEntity
//                     var crmIvrApiLogDataEntity = new CrmIvrApiLogDataEntity
//                     {
//                         ActivityLogId = Guid.NewGuid().ToString(),
//                         ActivityLogTime = DateTime.Now,
//                         RequestMobileNo = 0,
//                         UniqueMobileNo = ticketRecQuestMobileNo.Count,
//                         NoOffTicket = 0,
//                         SessionId = 0,
//                         SessionStartTime = DateTime.UtcNow,
//                         SessionEndTime = DateTime.Now
//                     };
//                     await applicationDbContext.CrmIvrApiLogDataEntity.InsertOneAsync(crmIvrApiLogDataEntity);
//
//                     foreach (var ivrMobileNo in ticketRecQuestMobileNo)
//                     {
//                         var session = await client.StartSessionAsync();
//                         string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
//                         session.StartTransaction();
//
//                         try
//                         {
//                             string contactBookId;
//                             string ticketNo = string.Empty;
//                             string requestMobileNo = ivrMobileNo.MobileNo.Length switch
//                             {
//                                 11 => ivrMobileNo.MobileNo.Substring(1, 10),
//                                 12 => ivrMobileNo.MobileNo.Substring(2, 10),
//                                 13 => ivrMobileNo.MobileNo.Substring(3, 10),
//                                 _ => ivrMobileNo.MobileNo
//                             };
//
//                             // var contactStatus = await applicationDbContext.CrmMstContactBookEntity
//                             //     .Find(x => x.CommunicationDetail == https://service.avinyaerp.com/hangfire/servers)
//                             //     .FirstOrDefaultAsync();
//                             var contactStatus = await applicationDbContext.CrmMstContactBookEntity
//                                 .Find(x => x.CommunicationDetail == requestMobileNo)
//                                 .FirstOrDefaultAsync();
//                             if (contactStatus.SpamStatus != "YES")
//                             {
//                                 if (contactStatus == null)
//                                 {
//                                     // Create a new contact book entry
//                                     contactBookId = Guid.NewGuid().ToString();
//                                     var crmMstContactBookEntity = new CrmMstContactBookEntity
//                                     {
//                                         ContactBookId = contactBookId,
//                                         CommunicationDetail = requestMobileNo,
//                                         SystemSessionId = systemSessionId,
//                                         CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
//                                         CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                         CreatedOn = DateTime.Now
//                                     };
//                                     await applicationDbContext.CrmMstContactBookEntity.InsertOneAsync(session,
//                                         crmMstContactBookEntity);
//                                 }
//                                 else
//                                 {
//                                     contactBookId = contactStatus.ContactBookId;
//                                 }
//
//                                 var ticketStatus = await applicationDbContext.CrmSupportTicketEntity
//                                     .Find(x => x.ContactBookId == contactBookId &&
//                                                x.LastActivityStatusId != "TICKET_CLOSE" &&
//                                                x.LastActivityStatusId != "TICKET_SOLVED")
//                                     .FirstOrDefaultAsync();
//
//                                 string ticketId;
//                                 if (ticketStatus == null)
//                                 {
//                                     // Create a new ticket
//                                     var ticketPrefix = await applicationDbContext.CrmSupportPrefixEntity
//                                         .Find(x => true)
//                                         .FirstOrDefaultAsync();
//                                     if (ticketPrefix != null)
//                                     {
//                                         ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
//                                         var filterPrefix =
//                                             Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-");
//                                         var updatePrefix =
//                                             Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo,
//                                                 ticketPrefix.TicketNo + 1);
//                                         await applicationDbContext.CrmSupportPrefixEntity.UpdateOneAsync(session,
//                                             filterPrefix, updatePrefix);
//                                     }
//
//                                     ticketId = Guid.NewGuid().ToString();
//                                     var crmSupportTicket = new CrmSupportTicketEntity
//                                     {
//                                         TicketId = ticketId,
//                                         UserTicketCode = ticketNo,
//                                         TicketCreateDate = DateTime.Now,
//                                         TicketCreateById = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                         LastActivityStatusId = "WORK_PENDING",
//                                         LastActivitySystemStatusId = "WORK_PENDING",
//                                         LastActivityTypeId = "NOT_ASSIGN",
//                                         LastActivitySystemTypeId = "NOT_ASSIGN",
//                                         LastActivityDateTime = DateTime.Now,
//                                         LastActivityById = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                         ContactBookId = contactBookId,
//                                         SystemSessionId = systemSessionId,
//                                         OrganizationId = contactStatus?.OrganizationId,
//                                         ContactPersonId = contactStatus?.ContactPersonId,
//                                         OrganizationName = contactStatus?.OrganizationName,
//                                         ContactPersonName = contactStatus?.ContactPersonName,
//                                         ContactNo = requestMobileNo,
//                                         CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                         CreatedOn = DateTime.Now,
//                                         TicketCreateSource = "WEBAPP_IVR",
//                                         TicketOwner = null,
//                                         TicketTransferReferenceId = null,
//                                         IndexDateTime = DateTime.Now,
//                                     };
//                                     await applicationDbContext.CrmSupportTicketEntity.InsertOneAsync(session,
//                                         crmSupportTicket);
//                                 }
//                                 else
//                                 {
//                                     // Update the existing ticket
//                                     ticketId = ticketStatus.TicketId;
//                                     var filterTicketNotAssigned =
//                                         Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//                                     var updateTicketActivityNotAssigned = Builders<CrmSupportTicketEntity>.Update
//                                         .Set(x => x.LastActivityById, "e7a18059-73ca-4254-aea9-69a199afb819")
//                                         .Set(x => x.LastActivityStatusId, "WORK_PENDING")
//                                         .Set(x => x.LastActivitySystemStatusId, "WORK_PENDING")
//                                         .Set(x => x.LastActivityTypeId, "NOT_ASSIGN")
//                                         .Set(x => x.LastActivitySystemTypeId, "NOT_ASSIGN")
//                                         .Set(x => x.IndexDateTime, DateTime.Now)
//                                         .Set(x => x.LastActivityDateTime, DateTime.Now);
//                                     await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session,
//                                         filterTicketNotAssigned, updateTicketActivityNotAssigned);
//                                 }
//
//                                 // Create a new activity for the ticket
//                                 var activityId = Guid.NewGuid().ToString();
//                                 var crmSuptActivity = new CrmActivityEntity
//                                 {
//                                     ActivityId = activityId,
//                                     TicketId = ticketId,
//                                     LastActivityStatusId = "WORK_PENDING",
//                                     LastActivityTypeId = "NOT_ASSIGN",
//                                     ContactBookId = contactBookId,
//                                     SystemSessionId = systemSessionId,
//                                     OrganizationId = contactStatus?.OrganizationId,
//                                     ContactPersonId = contactStatus?.ContactPersonId,
//                                     OrganizationName = contactStatus?.OrganizationName,
//                                     ContactPersonName = contactStatus?.ContactPersonName,
//                                     ContactNo = requestMobileNo,
//                                     ActivitySourceId = "WEBAPP_IVR",
//                                     LastActivityDateTime = DateTime.Now,
//                                     CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     CreatedOn = DateTime.Now
//                                 };
//                                 await applicationDbContext.CrmActivityEntity.InsertOneAsync(session, crmSuptActivity);
//
//                                 // Create a new communication log
//                                 var communicationId = Guid.NewGuid().ToString();
//                                 var crmCommunicationEntity = new CrmCommunicationEntity
//                                 {
//                                     CommunicationId = communicationId,
//                                     CommunicationCategory = "CALL",
//                                     ActivityId = activityId,
//                                     TicketId = ticketId,
//                                     MobileEmailTo = "9136446844",
//                                     MobileEmailFrom = requestMobileNo,
//                                     CommunicationTime = DateTime.Now,
//                                     ContactPersonTo = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     ContactPersonFrom = contactBookId,
//                                     CommunicationType = "CALL",
//                                     CommunicationStatus = "PICKED",
//                                     CreatedBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     CreatedOn = DateTime.Now
//                                 };
//                                 await applicationDbContext.CrmCommunicationEntity.InsertOneAsync(session,
//                                     crmCommunicationEntity);
//
//                                 // Update the ticket's last activity reference
//                                 var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//                                 var updateTicketActivity =
//                                     Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId);
//                                 await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket,
//                                     updateTicketActivity);
//
//                                 // Schedule communication for WhatsApp
//                                 var crmCommunicationScheduleEntity = new CrmCommunicationScheduleEntity
//                                 {
//                                     ContactBookId = contactBookId,
//                                     ContactId = contactStatus?.ContactPersonId,
//                                     OrganizationId = contactStatus?.OrganizationId,
//                                     TicketId = ticketId,
//                                     CommunicationType = "WHATSAPP",
//                                     CommunicationDetail = requestMobileNo,
//                                     ActivityTypeId = "NOT_ASSIGN",
//                                     ActivityStatusId = "WORK_PENDING",
//                                     ScheduleCreateBy = "e7a18059-73ca-4254-aea9-69a199afb819",
//                                     ScheduleCreateDate = DateTime.Now,
//                                     ScheduleStatus = "PENDING",
//                                     LedgerId = null
//                                 };
//                                 await applicationDbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session,
//                                     crmCommunicationScheduleEntity);
//
//                                 await session.CommitTransactionAsync();
//                             }
//
//                         }
//                         catch (Exception ex)
//                         {
//                             await session.AbortTransactionAsync();
//                             // Log the exception if necessary
//                         }
//                     }
//                 }
//             }
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             throw;
//         }
//     }
// }


using System.Net.Http.Headers;
using Ivt.Hangfire.Domain.Entity.Ticket;
using Ivt.Hangfire.Interface;
using Ivt.Hangfire.Models;
using MongoDB.Driver;
using Newtonsoft.Json;
using TicketRecQuestMobileNo = Ivt.Hangfire.Models.TicketRecQuestMobileNo;

namespace Ivt.Hangfire.Features;

public class CreateSupportTicket
{
    private readonly TimeZoneInfo _indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

    public async Task CreateIvrTicket(ICrMDbContext applicationDbContext)
    {
        try
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            DateTime apiStartTime = GetLatestActivityLogTime(applicationDbContext);
            DateTime istTime = TimeZoneInfo.ConvertTimeFromUtc(apiStartTime.ToUniversalTime(), _indiaTimeZone);

            using (HttpClient httpClient = InitializeHttpClient())
            {
                HttpResponseMessage response = await FetchCallLogsAsync(httpClient, istTime);
                if (response.IsSuccessStatusCode)
                {
                    await ProcessResponseAsync(response, applicationDbContext, client);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private DateTime GetLatestActivityLogTime(ICrMDbContext applicationDbContext)
    {
        return applicationDbContext.CrmIvrApiLogDataEntity
            .AsQueryable()
            .OrderByDescending(x => x.ActivityLogTime)
            .Select(x => x.ActivityLogTime)
            .FirstOrDefault();
    }

    private HttpClient InitializeHttpClient()
    {
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("channel", "Basic");
        httpClient.DefaultRequestHeaders.Add("x-api-key", "FCuHkpmxisQGVM0nMjLc85CwXc8pckE1camKBSS0");
        httpClient.DefaultRequestHeaders.Add("Authorization", "20062e6b-b025-4bee-889a-fb85c160d742");
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        httpClient.DefaultRequestHeaders.Add("cache-control", "no-cache");
        return httpClient;
    }

    private async Task<HttpResponseMessage> FetchCallLogsAsync(HttpClient httpClient, DateTime istTime)
    {
        return await httpClient.GetAsync(
            $"https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time={istTime}&end_time={DateTime.Now}&limit=200"
        );
    }

    private async Task ProcessResponseAsync(HttpResponseMessage response, ICrMDbContext applicationDbContext, MongoClient client)
    {
        var responses = await response.Content.ReadAsStringAsync();
        Response? objExam = JsonConvert.DeserializeObject<Response>(responses);
        if (objExam != null)
        {
            var ticketRecQuestMobileNo = ExtractUniqueMobileNumbers(objExam);
            await LogApiCallAsync(applicationDbContext, ticketRecQuestMobileNo.Count);

            foreach (var ivrMobileNo in ticketRecQuestMobileNo)
            {
                await ProcessMobileNumberAsync(applicationDbContext, client, ivrMobileNo);
            }
        }
    }

    private List<TicketRecQuestMobileNo> ExtractUniqueMobileNumbers(Response objExam)
    {
        return objExam.objects
            .Select(x => new TicketRecQuestMobileNo { MobileNo = x.customer_number })
            .DistinctBy(x => x.MobileNo)
            .ToList();
    }

    private async Task LogApiCallAsync(ICrMDbContext applicationDbContext, int uniqueMobileNoCount)
    {
        var crmIvrApiLogDataEntity = new CrmIvrApiLogDataEntity
        {
            ActivityLogId = Guid.NewGuid().ToString(),
            ActivityLogTime = DateTime.Now,
            RequestMobileNo = 0,
            UniqueMobileNo = uniqueMobileNoCount,
            NoOffTicket = 0,
            SessionId = 0,
            SessionStartTime = DateTime.UtcNow,
            SessionEndTime = DateTime.Now
        };
        await applicationDbContext.CrmIvrApiLogDataEntity.InsertOneAsync(crmIvrApiLogDataEntity);
    }

    private async Task ProcessMobileNumberAsync(ICrMDbContext applicationDbContext, MongoClient client, TicketRecQuestMobileNo ivrMobileNo)
    {
        var session = await client.StartSessionAsync();
        string? systemSessionId = session.ServerSession.Id[0].ToString()?.Replace("UuidStandard:", "");
        session.StartTransaction();

        try
        {
            string requestMobileNo = NormalizeMobileNumber(ivrMobileNo.MobileNo);
            var contactStatus = await GetContactStatusAsync(applicationDbContext, requestMobileNo);

            if (contactStatus?.SpamStatus != "YES")
            {
                var priorityStatus = await GetPriorityStatusAsync(applicationDbContext, requestMobileNo);
                string contactBookId = await GetOrCreateContactBookIdAsync(applicationDbContext, session, contactStatus, requestMobileNo, systemSessionId);
                if (priorityStatus != null)
                {
                    string ticketId = await GetOrCreateTicketIdAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus.SupportStatus);
                    await CreateActivityAndCommunicationAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,priorityStatus.SupportStatus);

                }
                else
                {
                    string ticketId = await GetOrCreateTicketIdAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,"");
                    await CreateActivityAndCommunicationAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId, ticketId,"");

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

    private async Task<CrmMstContactBookEntity?> GetContactStatusAsync(ICrMDbContext applicationDbContext, string requestMobileNo)
    {
        return await applicationDbContext.CrmMstContactBookEntity
            .Find(x => x.CommunicationDetail == requestMobileNo)
            .FirstOrDefaultAsync();
    }
    private async Task<CrmSupportPriorityEntity?> GetPriorityStatusAsync(ICrMDbContext applicationDbContext, string requestMobileNo)
    {
        try
        {
            return await applicationDbContext.CrmSupportPriorityEntity
                .Find(x => x.MobileNo == requestMobileNo && x.PrioritySupportStartDateTime <= DateTime.Now && x.PrioritySupportEndDateTime >= DateTime.Now && x.SupportStatus == "ACTIVE")
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    private async Task<string> GetOrCreateContactBookIdAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId)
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
            await applicationDbContext.CrmMstContactBookEntity.InsertOneAsync(session, crmMstContactBookEntity);
            return contactBookId;
        }
        return contactStatus.ContactBookId;
    }

    private async Task<string> GetOrCreateTicketIdAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
    {
        var ticketStatus = await applicationDbContext.CrmSupportTicketEntity
            .Find(x => x.ContactBookId == contactBookId &&
                       x.LastActivityStatusId != "TICKET_CLOSE" &&
                       x.LastActivityStatusId != "TICKET_SOLVED")
            .ToListAsync();
        
        if (ticketStatus.Count == 0)
        {
            return await CreateNewTicketAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
        }
        else
        {
            string ticketId = string.Empty;
            foreach (var ticket in ticketStatus)
            {
                ticketId = ticket.TicketId;
                if (ticket.LastActivityTypeId != "FOR_AMC" || ticket.LastActivityTypeId != "DEVELOPMENT_ISSUE")
                {
                    await UpdateExistingTicketAsync(applicationDbContext, session, ticket.TicketId,priorityStatus);
                    ticketId= ticket.TicketId;
                }
                else
                {
                    var amcTicketStatus = await applicationDbContext.CrmSupportTicketEntity
                        .Find(x => x.ContactBookId == contactBookId &&
                                   x.LastActivityStatusId != "TICKET_CLOSE" &&
                                   x.LastActivityStatusId != "TICKET_SOLVED" && x.LastActivityTypeId != "FOR_AMC")
                        .FirstOrDefaultAsync();
                    if (amcTicketStatus == null)
                    {
                        ticketId=await CreateNewTicketAsync(applicationDbContext, session, contactBookId, contactStatus, requestMobileNo, systemSessionId,priorityStatus);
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

    private async Task<string> CreateNewTicketAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId,string priorityStatus)
    {
        var ticketPrefix = await applicationDbContext.CrmSupportPrefixEntity
            .Find(x => true)
            .FirstOrDefaultAsync();

        string ticketNo = string.Empty;
        if (ticketPrefix != null)
        {
            ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
            var filterPrefix = Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-");
            var updatePrefix = Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1);
            await applicationDbContext.CrmSupportPrefixEntity.UpdateOneAsync(session, filterPrefix, updatePrefix);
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
        await applicationDbContext.CrmSupportTicketEntity.InsertOneAsync(session, crmSupportTicket);
        return ticketId;
    }

    private async Task UpdateExistingTicketAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string ticketId,string priorityStatus)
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
        await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicketNotAssigned, updateTicketActivityNotAssigned);
    }

    private async Task CreateActivityAndCommunicationAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string contactBookId, CrmMstContactBookEntity? contactStatus, string requestMobileNo, string? systemSessionId, string ticketId,string priorityStatus)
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
        await applicationDbContext.CrmActivityEntity.InsertOneAsync(session, crmSuptActivity);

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
        await applicationDbContext.CrmCommunicationEntity.InsertOneAsync(session, crmCommunicationEntity);

        var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
        var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId);
        await applicationDbContext.CrmSupportTicketEntity.UpdateOneAsync(session, filterTicket, updateTicketActivity);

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
        await applicationDbContext.CrmCommunicationScheduleEntity.InsertOneAsync(session, crmCommunicationScheduleEntity);
    }
}
