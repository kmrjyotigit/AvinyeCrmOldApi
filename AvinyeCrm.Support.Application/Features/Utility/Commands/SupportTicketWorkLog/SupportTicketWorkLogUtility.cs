// // // using System.Globalization;
// // // using AvinyeCrm.Support.Application.Shared.Interface;
// // // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // // using MongoDB.Driver;
// // //
// // // namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog
// // // {
// // //     public class SupportTicketWorkLogUtilityCommand
// // //     {
// // //         public async Task<string> CreateUpdateTicketWorkLog(ICrMDbContext applicationDbContext,string ticketId,string userId,string activityTypeId,string activityStatusId,string activityType,int closeStatus,IClientSessionHandle session,CancellationToken cancellationToken,string sessionId)
// // //         {
// // //             string? workLogStatus = applicationDbContext.UserWorkLog
// // //                 .AsQueryable().FirstOrDefault(x => x.UserId == userId && x.TicketId == ticketId)
// // //                 ?.TicketId;
// // //             var filterTicketLog =
// // //                 Builders<CrmSupportTicketLog>.Filter.Where(x => x.TicketId==ticketId && x.ActivityEndTme==null);
// // //             var updateTicketLog = Builders<CrmSupportTicketLog>.Update
// // //                 .Set(x => x.ActivityEndTme, DateTime.Now);
// // //             await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session,filterTicketLog, updateTicketLog, cancellationToken: cancellationToken);
// // //             CrmSupportTicketLog crmSupportTicketLog = new CrmSupportTicketLog
// // //             {
// // //                 TicketId = ticketId,
// // //                 UserId = userId,
// // //                 ActivityType = activityType,
// // //                 ActivityStartTime = DateTime.Now,
// // //                 LastActivityTypeId = activityTypeId,
// // //                 LastActivityStatusId = activityStatusId,
// // //                 ActivityEndTme = DateTime.Now,
// // //                 ActivitySessionId = sessionId
// // //             };
// // //             await applicationDbContext.CrmSupportTicketLog.InsertOneAsync(session,crmSupportTicketLog, cancellationToken: cancellationToken);
// // //              if (closeStatus == 1)
// // //              {
// // //                  await CreateUpdateUserWorkLog(applicationDbContext, ticketId, userId, activityTypeId, activityStatusId,session,cancellationToken,sessionId,
// // //                      "WORK_END");
// // //              }
// // //              return "OK";
// // //
// // //         }
// // //
// // //         public async Task<string> CreateUpdateUserWorkLog(ICrMDbContext applicationDbContext,string ticketId,string userId,string activityTypeId,string activityStatusId,IClientSessionHandle session,CancellationToken cancellationToken,string sessionId,string activityType="WORK_START")
// // //         {
// // //             string? workLogStatus = applicationDbContext.UserWorkLog
// // //                 .AsQueryable().FirstOrDefault(x => x.UserId == userId && x.TicketId == ticketId)
// // //                 ?.TicketId;
// // //                 UserWorkLog userWorkLog = new UserWorkLog();
// // //                 userWorkLog.UserId = userId;
// // //                 userWorkLog.ActivityType = activityType;
// // //                 if (activityType == "WORK_END")
// // //                 {
// // //                     userWorkLog.ActivityEndTme = DateTime.Now;
// // //                 }
// // //                 userWorkLog.ActivityStartTime = DateTime.Now;
// // //                 userWorkLog.TicketId = ticketId;
// // //                 userWorkLog.LastActivityStatusId = activityStatusId;
// // //                 // "7ae26c34-4546-4dd5-76ba-785ea0280eae";
// // //                 userWorkLog.LastActivityTypeId = activityTypeId;
// // //                 // "7ae26c34-4567-4de5-79a3-678ea0281abc";
// // //                 userWorkLog.ActivitySessionId = sessionId;
// // //                 await applicationDbContext.UserWorkLog.InsertOneAsync(session,userWorkLog, cancellationToken: cancellationToken);
// // //                 if (activityType != "WORK_END")
// // //                 {
// // //                     var filterTicketLogH =
// // //                         Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == ticketId);
// // //                     var updateTicketLogH = Builders<CrmSupportTicketEntity>.Update
// // //                         .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
// // //                         .Set(x => x.TicketCurrentWorkingBy, userId)
// // //                         .Set(x => x.TicketCurrentWorkingDateTimeStart, DateTime.Now);
// // //                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,filterTicketLogH, updateTicketLogH, cancellationToken: cancellationToken);
// // //                 }
// // //                 else
// // //                 {
// // //                     var filterTicketLogH =
// // //                         Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == ticketId);
// // //                     var updateTicketLogH = Builders<CrmSupportTicketEntity>.Update
// // //                         .Set(x => x.TicketCurrentWorkingStatus, "")
// // //                         .Set(x => x.TicketCurrentWorkingBy, userId)
// // //                         .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now);
// // //                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,filterTicketLogH, updateTicketLogH, cancellationToken: cancellationToken);
// // //                     var supportTicketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
// // //                         .Where(x => x.TicketId == ticketId).Select(x =>
// // //                             new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
// // //                         .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart).FirstOrDefault();
// // //                     TimeSpan? t = DateTime.Now - supportTicketDetail?.TicketCurrentWorkingDateTimeStart;
// // //                     var noOffMinut = 0;
// // //                     if (supportTicketDetail != null && supportTicketDetail.SupportDuration != 0)
// // //                     {
// // //                         noOffMinut += supportTicketDetail.SupportDuration;
// // //                     }
// // //                     if (t is { Hours: > 0 })
// // //                     {
// // //                         noOffMinut += t.Value.Hours / 60;
// // //                     }
// // //
// // //                     if (t != null) noOffMinut += t.Value.Minutes;
// // //                     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId==ticketId);
// // //                     var updateTicket = Builders<CrmSupportTicketEntity>.Update
// // //                         .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
// // //                         .Set(x=>x.SupportDuration,Convert.ToInt16(noOffMinut));
// // //                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicket, cancellationToken: cancellationToken);
// // //
// // //                 }
// // //
// // //                 return "OK";
// // //         }
// // //
// // //     }
// // // }
// // //
// // //
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// // using MongoDB.Driver;
// //
// // namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog
// // {
// //     public class SupportTicketWorkLogUtilityCommand
// //     {
// //         public async Task<string> CreateUpdateTicketWorkLog(
// //             ICrMDbContext applicationDbContext,
// //             string ticketId,
// //             string userId,
// //             string activityTypeId,
// //             string activityStatusId,
// //             string activityType,
// //             int closeStatus,
// //             IClientSessionHandle session,
// //             CancellationToken cancellationToken,
// //             string sessionId)
// //         {
// //             var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Where(x => x.TicketId == ticketId && x.ActivityEndTme == null);
// //             var updateTicketLog = Builders<CrmSupportTicketLog>.Update.Set(x => x.ActivityEndTme, DateTime.Now);
// //             await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog, updateTicketLog, cancellationToken: cancellationToken);
// //
// //             var crmSupportTicketLog = new CrmSupportTicketLog
// //             {
// //                 TicketId = ticketId,
// //                 UserId = userId,
// //                 ActivityType = activityType,
// //                 ActivityStartTime = DateTime.Now,
// //                 LastActivityTypeId = activityTypeId,
// //                 LastActivityStatusId = activityStatusId,
// //                 ActivityEndTme = DateTime.Now,
// //                 ActivitySessionId = sessionId
// //             };
// //             await applicationDbContext.CrmSupportTicketLog.InsertOneAsync(session, crmSupportTicketLog, cancellationToken: cancellationToken);
// //
// //             if (closeStatus == 1)
// //             {
// //                 await CreateUpdateUserWorkLog(applicationDbContext, ticketId, userId, activityTypeId, activityStatusId, session, cancellationToken, sessionId, "WORK_END");
// //             }
// //
// //             return "OK";
// //         }
// //
// //         public async Task<string> CreateUpdateUserWorkLog(
// //             ICrMDbContext applicationDbContext,
// //             string ticketId,
// //             string userId,
// //             string activityTypeId,
// //             string activityStatusId,
// //             IClientSessionHandle session,
// //             CancellationToken cancellationToken,
// //             string sessionId,
// //             string activityType = "WORK_START")
// //         {
// //             var now = DateTime.Now;
// //
// //             var userWorkLog = new UserWorkLog
// //             {
// //                 UserId = userId,
// //                 ActivityType = activityType,
// //                 TicketId = ticketId,
// //                 ActivityStartTime = now,
// //                 LastActivityStatusId = activityStatusId,
// //                 LastActivityTypeId = activityTypeId,
// //                 ActivitySessionId = sessionId,
// //                 ActivityEndTme = activityType == "WORK_END" ? now : (DateTime?)null
// //             };
// //
// //             await applicationDbContext.UserWorkLog.InsertOneAsync(session, userWorkLog, cancellationToken: cancellationToken);
// //
// //             var ticketFilter = Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == ticketId);
// //             var updateDefinition = activityType == "WORK_END"
// //                 ? Builders<CrmSupportTicketEntity>.Update
// //                     .Set(x => x.TicketCurrentWorkingStatus, "")
// //                     .Set(x => x.TicketCurrentWorkingBy, userId)
// //                     .Set(x => x.TicketCurrentWorkingDateTimeEnd, now)
// //                 : Builders<CrmSupportTicketEntity>.Update
// //                     .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
// //                     .Set(x => x.TicketCurrentWorkingBy, userId)
// //                     .Set(x => x.TicketCurrentWorkingDateTimeStart, now);
// //
// //             await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, ticketFilter, updateDefinition, cancellationToken: cancellationToken);
// //
// //             if (activityType == "WORK_END")
// //             {
// //                 var supportTicketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
// //                     .Where(x => x.TicketId == ticketId)
// //                     .Select(x => new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
// //                     .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart)
// //                     .FirstOrDefault();
// //
// //                 var supportDuration = CalculateSupportDuration(now, supportTicketDetail);
// //
// //                 var updateTicket = Builders<CrmSupportTicketEntity>.Update
// //                     .Set(x => x.TicketCurrentWorkingDateTimeEnd, now)
// //                     .Set(x => x.SupportDuration, supportDuration);
// //
// //                 await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, ticketFilter, updateTicket, cancellationToken: cancellationToken);
// //             }
// //
// //             return "OK";
// //         }
// //
// //         private int CalculateSupportDuration(DateTime endTime, dynamic supportTicketDetail)
// //         {
// //             if (supportTicketDetail == null || supportTicketDetail.SupportDuration == 0)
// //                 return 0;
// //
// //             var duration = endTime - supportTicketDetail.TicketCurrentWorkingDateTimeStart;
// //             var totalMinutes = supportTicketDetail.SupportDuration;
// //
// //             if (duration != null)
// //             {
// //                 totalMinutes += (int)duration.Value.TotalMinutes;
// //             }
// //
// //             return totalMinutes;
// //         }
// //     }
// // }
//
//
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog
// {
//     public class SupportTicketWorkLogUtilityCommand
//     {
//         public async Task<string> CreateUpdateTicketWorkLog(
//             ICrMDbContext applicationDbContext,
//             string ticketId,
//             string userId,
//             string activityTypeId,
//             string activityStatusId,
//             string activityType,
//             int closeStatus,
//             IClientSessionHandle session,
//             CancellationToken cancellationToken,
//             string sessionId)
//         {
//             var now = DateTime.Now;
//             var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Where(x => x.TicketId == ticketId && x.ActivityEndTme == null);
//             var updateTicketLog = Builders<CrmSupportTicketLog>.Update.Set(x => x.ActivityEndTme, now);
//             await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog, updateTicketLog, cancellationToken: cancellationToken);
//
//             var crmSupportTicketLog = new CrmSupportTicketLog
//             {
//                 TicketId = ticketId,
//                 UserId = userId,
//                 ActivityType = activityType,
//                 ActivityStartTime = now,
//                 LastActivityTypeId = activityTypeId,
//                 LastActivityStatusId = activityStatusId,
//                 ActivityEndTme = now,
//                 ActivitySessionId = sessionId
//             };
//             await applicationDbContext.CrmSupportTicketLog.InsertOneAsync(session, crmSupportTicketLog, cancellationToken: cancellationToken);
//
//             if (closeStatus == 1)
//             {
//                 await CreateUpdateUserWorkLog(applicationDbContext, ticketId, userId, activityTypeId, activityStatusId, session, cancellationToken, sessionId, "WORK_END");
//             }
//
//             return "OK";
//         }
//
//         public async Task<string> CreateUpdateUserWorkLog(
//             ICrMDbContext applicationDbContext,
//             string ticketId,
//             string userId,
//             string activityTypeId,
//             string activityStatusId,
//             IClientSessionHandle session,
//             CancellationToken cancellationToken,
//             string sessionId,
//             string activityType = "WORK_START")
//         {
//             var now = DateTime.Now;
//             var userWorkLog = new UserWorkLog
//             {
//                 UserId = userId,
//                 ActivityType = activityType,
//                 TicketId = ticketId,
//                 ActivityStartTime = now,
//                 LastActivityStatusId = activityStatusId,
//                 LastActivityTypeId = activityTypeId,
//                 ActivitySessionId = sessionId,
//                 ActivityEndTme = activityType == "WORK_END" ? now : (DateTime?)null
//             };
//             await applicationDbContext.UserWorkLog.InsertOneAsync(session, userWorkLog, cancellationToken: cancellationToken);
//
//             var ticketFilter = Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == ticketId);
//             var updateDefinition = GetTicketUpdateDefinition(activityType, userId, now);
//
//             await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, ticketFilter, updateDefinition, cancellationToken: cancellationToken);
//
//             if (activityType == "WORK_END")
//             {
//                 var supportTicketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
//                     .Where(x => x.TicketId == ticketId)
//                     .Select(x => new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
//                     .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart)
//                     .FirstOrDefault();
//
//                 var supportDuration = CalculateSupportDuration(now, supportTicketDetail);
//
//                 var updateTicket = Builders<CrmSupportTicketEntity>.Update
//                     .Set(x => x.TicketCurrentWorkingDateTimeEnd, now)
//                     .Set(x => x.SupportDuration, supportDuration);
//
//                 await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, ticketFilter, updateTicket, cancellationToken: cancellationToken);
//             }
//
//             return "OK";
//         }
//
//         private UpdateDefinition<CrmSupportTicketEntity> GetTicketUpdateDefinition(string activityType, string userId, DateTime now)
//         {
//             return activityType == "WORK_END"
//                 ? Builders<CrmSupportTicketEntity>.Update
//                     .Set(x => x.TicketCurrentWorkingStatus, "")
//                     .Set(x => x.TicketCurrentWorkingBy, userId)
//                     .Set(x => x.TicketCurrentWorkingDateTimeEnd, now)
//                 : Builders<CrmSupportTicketEntity>.Update
//                     .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
//                     .Set(x => x.TicketCurrentWorkingBy, userId)
//                     .Set(x => x.TicketCurrentWorkingDateTimeStart, now);
//         }
//
//         private int CalculateSupportDuration(DateTime endTime, dynamic supportTicketDetail)
//         {
//             if (supportTicketDetail == null)
//                 return 0;
//
//             var duration = endTime - supportTicketDetail.TicketCurrentWorkingDateTimeStart;
//             var totalMinutes = supportTicketDetail.SupportDuration;
//
//             if (duration != null)
//             {
//                 totalMinutes += (int)duration.Value.TotalMinutes;
//             }
//
//             return totalMinutes;
//         }
//     }
// }

//
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog
// {
//     public class SupportTicketWorkLogUtilityCommand
//     {
//
//         public async Task<string>  TicketWorkLog(ICrMDbContext applicationDbContext,string userId,string activityType,string ticketId,string activityStatusId,
//          string  activityTypeId,string ticketActivityStatusId,string ticketActivityTypeId,string ticketLogSessionId, IClientSessionHandle session,
//          CancellationToken cancellationToken)
//         {
//             try
//             {
//                 if (ticketLogSessionId == "")
//                 {
//                     UserWorkLogEntity userWorkLog = new UserWorkLogEntity
//                     {
//                         UserId = userId,
//                         ActivityType = activityType,
//                         ActivityStartTime = DateTime.Now,
//                         TicketId = ticketId,
//                         StartActivityStatusId = activityStatusId,
//                         StartActivityTypeId = activityTypeId,
//                         StartTicketActivityStatusId = ticketActivityStatusId,
//                         StartTicketActivityTypeId = ticketActivityTypeId,
//                         ActivitySessionId = ticketLogSessionId
//                     };
//                     await applicationDbContext.UserWorkLog.InsertOneAsync(session,userWorkLog,cancellationToken: cancellationToken);
//                 }
//                 else
//                 {
//                     var filter = Builders<UserWorkLogEntity>.Filter.Eq(x => x.ActivitySessionId,ticketLogSessionId);
//                     var updateWorkLog = Builders<UserWorkLogEntity>.Update
//                         .Set(x => x.EndActivityStatusId, activityStatusId)
//                         .Set(x => x.EndActivityTypeId, activityTypeId)
//                         .Set(x => x.StartTicketActivityStatusId, activityStatusId)
//                         .Set(x => x.StartActivityTypeId, activityTypeId)
//                         .Set(x => x.ActivityEndTme, DateTime.Now);
//                     await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filter,
//                         updateWorkLog,
//                         cancellationToken: cancellationToken);
//                 }
//             }
//             catch (Exception e)
//             {
//                 return null;
//             }
//         }
//
//         //
//         //
//         // public async Task<string> CreateUpdateTicketWorkLog(
//         //     ICrMDbContext applicationDbContext,
//         //     string ticketId,
//         //     string userId,
//         //     string activityTypeId,
//         //     string activityStatusId,
//         //     string activityType,
//         //     int closeStatus,
//         //     IClientSessionHandle session,
//         //     CancellationToken cancellationToken,
//         //     string sessionId)
//         // {
//         //     var now = DateTime.UtcNow;
//         //     // Update the current open ticket log
//         //     var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Eq(x => x.TicketId, ticketId) & Builders<CrmSupportTicketLog>.Filter.Eq(x => x.ActivityEndTme, null);
//         //     var updateTicketLog = Builders<CrmSupportTicketLog>.Update.Set(x => x.ActivityEndTme, now);
//         //     await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog, updateTicketLog, cancellationToken: cancellationToken);
//         //
//         //     // Create a new support ticket log entry
//         //     var crmSupportTicketLog = new CrmSupportTicketLog
//         //     {
//         //         TicketId = ticketId,
//         //         UserId = userId,
//         //         ActivityType = activityType,
//         //         ActivityStartTime = now,
//         //         LastActivityTypeId = activityTypeId,
//         //         LastActivityStatusId = activityStatusId,
//         //         ActivityEndTme = now,
//         //         ActivitySessionId = sessionId
//         //     };
//         //     await applicationDbContext.CrmSupportTicketLog.InsertOneAsync(session, crmSupportTicketLog, cancellationToken: cancellationToken);
//         //
//         //     if (closeStatus == 1)
//         //     {
//         //         await CreateUpdateUserWorkLog(applicationDbContext, ticketId, userId, activityTypeId, activityStatusId, session, cancellationToken, sessionId, "WORK_END");
//         //     }
//         //
//         //     return "OK";
//         // }
//         //
//         // public async Task<string> CreateUpdateUserWorkLog(
//         //     ICrMDbContext applicationDbContext,
//         //     string ticketId,
//         //     string userId,
//         //     string activityTypeId,
//         //     string activityStatusId,
//         //     IClientSessionHandle session,
//         //     CancellationToken cancellationToken,
//         //     string sessionId,
//         //     string activityType = "WORK_START")
//         // {
//         //     var now = DateTime.UtcNow;
//         //
//         //     // Create a new user work log entry
//         //     var userWorkLog = new UserWorkLog
//         //     {
//         //         UserId = userId,
//         //         ActivityType = activityType,
//         //         TicketId = ticketId,
//         //         ActivityStartTime = now,
//         //         LastActivityStatusId = activityStatusId,
//         //         LastActivityTypeId = activityTypeId,
//         //         ActivitySessionId = sessionId,
//         //         ActivityEndTme = activityType == "WORK_END" ? now : (DateTime?)null
//         //     };
//         //     await applicationDbContext.UserWorkLog.InsertOneAsync(session, userWorkLog, cancellationToken: cancellationToken);
//         //
//         //     // Update the corresponding ticket entity
//         //     var ticketFilter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
//         //     var updateDefinition = GetTicketUpdateDefinition(activityType, userId, now);
//         //     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, ticketFilter, updateDefinition, cancellationToken: cancellationToken);
//         //
//         //     if (activityType == "WORK_END")
//         //     {
//         //         // Update ticket with end time and calculate support duration
//         //         var supportTicketDetail = await applicationDbContext.CrmSupportTicket.AsQueryable()
//         //             .Where(x => x.TicketId == ticketId)
//         //             .Select(x => new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
//         //             .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart)
//         //             .FirstOrDefaultAsync(cancellationToken);
//         //
//         //         var supportDuration = CalculateSupportDuration(now, supportTicketDetail);
//         //
//         //         var updateTicket = Builders<CrmSupportTicketEntity>.Update
//         //             .Set(x => x.TicketCurrentWorkingDateTimeEnd, now)
//         //             .Set(x => x.SupportDuration, supportDuration);
//         //
//         //         await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, ticketFilter, updateTicket, cancellationToken: cancellationToken);
//         //     }
//         //
//         //     return "OK";
//         // }
//         //
//         // private UpdateDefinition<CrmSupportTicketEntity> GetTicketUpdateDefinition(string activityType, string userId, DateTime now)
//         // {
//         //     if (activityType == "WORK_END")
//         //     {
//         //         return Builders<CrmSupportTicketEntity>.Update
//         //             .Set(x => x.TicketCurrentWorkingStatus, "")
//         //             .Set(x => x.TicketCurrentWorkingBy, userId)
//         //             .Set(x => x.TicketCurrentWorkingDateTimeEnd, now);
//         //     }
//         //     else
//         //     {
//         //         return Builders<CrmSupportTicketEntity>.Update
//         //             .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
//         //             .Set(x => x.TicketCurrentWorkingBy, userId)
//         //             .Set(x => x.TicketCurrentWorkingDateTimeStart, now);
//         //     }
//         // }
//         //
//         // private int CalculateSupportDuration(DateTime endTime, dynamic supportTicketDetail)
//         // {
//         //     if (supportTicketDetail == null)
//         //         return 0;
//         //
//         //     var duration = endTime - supportTicketDetail.TicketCurrentWorkingDateTimeStart;
//         //     var totalMinutes = supportTicketDetail.SupportDuration;
//         //
//         //     if (duration != null)
//         //     {
//         //         totalMinutes += (int)duration.TotalMinutes;
//         //     }
//         //
//         //     return totalMinutes;
//         // }
//     }
//
//
// }



using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog
{
    public class SupportTicketWorkLogUtilityCommand
    {
        public async Task<string> TicketWorkLog(ICrMDbContext applicationDbContext, string userId, string activityType,
            string ticketId, string activityStatusId,
            string activityTypeId, string ticketActivityStatusId, string ticketActivityTypeId,
            IClientSessionHandle session,
            CancellationToken cancellationToken,SystemSessionDetail systemSessionDetails)
        {
            try
            {
                // // var activitySessionId = applicationDbContext.UserWorkLog.AsQueryable().Where(x => x.TicketId == ticketId
                // //     && x.ActivityEndTme == null).Select(x => x.ActivitySessionId).FirstOrDefault();
                // var activitySessionId = applicationDbContext.UserWorkLog.AsQueryable().Where(x => x.TicketId == ticketId
                //    ).Select(x => x.ActivitySessionId).FirstOrDefault();
                // if (string.IsNullOrEmpty(activitySessionId))
                // {
                //     if (!string.IsNullOrEmpty(ticketId))
                //     {
                //         var filter =
                //             Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                //         var updateTicket = Builders<CrmSupportTicketEntity>.Update
                //             .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
                //             .Set(x => x.TicketCurrentWorkingDateTimeStart, DateTime.Now)
                //             .Set(x => x.TicketCurrentWorkingBy, userId);
                //
                //         await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, updateTicket,
                //             cancellationToken: cancellationToken);
                //     }
                //     string ticketLogSessionId = Guid.NewGuid().ToString();
                //     UserWorkLogEntity userWorkLog = new UserWorkLogEntity
                //     {
                //         UserId = userId,
                //         ActivityType = activityType,
                //         ActivityStartTime = DateTime.Now,
                //         TicketId = ticketId,
                //         StartActivityStatusId = activityStatusId,
                //         StartActivityTypeId = activityTypeId,
                //         StartTicketActivityStatusId = ticketActivityStatusId,
                //         StartTicketActivityTypeId = ticketActivityTypeId,
                //         ActivitySessionId = ticketLogSessionId,
                //         CreatedBy = systemSessionDetails.UserId,
                //         CreatedOn = DateTime.Now,
                //         CompanyCode = systemSessionDetails.CompanyCode,
                //         LocationCode = systemSessionDetails.LocationCode,
                //         BranchCode = systemSessionDetails.BranchCode,
                //         NodeCode = systemSessionDetails.NodeCode,
                //         SessionId = systemSessionDetails.SessionId,
                //         FinancialYearId = systemSessionDetails.FinancialYearId,
                //
                //     };
                //     await applicationDbContext.UserWorkLog.InsertOneAsync(session, userWorkLog,
                //         cancellationToken: cancellationToken);
                // }
                // else
                // {
                //     var filter = Builders<UserWorkLogEntity>.Filter.Eq(x => x.ActivitySessionId, activitySessionId);
                //     var updateWorkLog = Builders<UserWorkLogEntity>.Update
                //         .Set(x => x.EndActivityStatusId, activityStatusId)
                //         .Set(x => x.EndActivityTypeId, activityTypeId)
                //         .Set(x => x.EndTicketActivityStatusId, ticketActivityStatusId)
                //         .Set(x => x.EndTicketActivityTypeId, ticketActivityTypeId)
                //         .Set(x => x.ActivityEndTme, DateTime.Now)
                //         .Set(x => x.LastModifiedBy, systemSessionDetails.UserId)
                //         .Set(x => x.LastModifiedOn, DateTime.Now);
                //     await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filter,
                //         updateWorkLog,
                //         cancellationToken: cancellationToken);
                //     if (!string.IsNullOrEmpty(ticketId))
                //     {
                //         var filterDel =
                //             Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
                //         var updateTicketDel = Builders<CrmSupportTicketEntity>.Update
                //             .Set(x => x.TicketCurrentWorkingStatus, null)
                //             .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
                //             .Set(x => x.TicketCurrentWorkingBy, userId);
                //
                //         await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterDel, updateTicketDel,
                //             cancellationToken: cancellationToken);
                //     }
                // }

                return "OK";
            }
            catch (Exception e)
            {
                return null;
            }
        }

    }
}
