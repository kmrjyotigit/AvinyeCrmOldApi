// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketMapping;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Workend;
//
// public class CreateWorkEndActivityCommand :IRequest<ApiResponse<string>>
// {
//
//     public required string TicketId { get; set; }
//     public required string UserId { get; set; }
//     public required string SessionId { get; set; }
//     public string WorkEndType { get; set; } = "NOTHING";
//     internal class CreateWorkEndActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateWorkEndActivityCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateWorkEndActivityCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 // var filterUserLog = Builders<UserWorkLog>.Filter.Where(x => x.TicketId==request.TicketId && x.UserId==request.UserId);
//                 // var updateUserLog = Builders<UserWorkLog>.Update
//                 //     .Set(x => x.ActivityEndTme, DateTime.Now);
//                 // await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filterUserLog, updateUserLog,
//                 //     cancellationToken: cancellationToken);
//                 var systemCheck = new CheckUserSession();
//                 var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.UserId, request.SessionId);
//
//                 if (systemSessionDetails == null)
//                 {
//                     return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                 }
//
//                 if (request.WorkEndType == "CLOSED_WORK")
//                 {
//                     var filterTicket =
//                         Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == request.TicketId);
//                     var updateTicket = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
//                         // .Set(x => x.SupportDuration, Convert.ToInt16(noOffMinut))
//                         .Set(x => x.TicketCurrentWorkingStatus, null);
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicket,
//                         cancellationToken: cancellationToken);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.TicketId.ToString(),
//                         "SAVE", "Record Save", "SUCCESS");
//                 }
//                 else
//                 {
//                     var supportTicketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
//                         .Where(x => x.TicketId == request.TicketId).Select(x =>
//                             new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
//                         .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart).FirstOrDefault();
//                     // TimeSpan? t = DateTime.Now - supportTicketDetail?.TicketCurrentWorkingDateTimeStart;
//                     // int noOffMinut = 0;
//                     // if (supportTicketDetail != null && supportTicketDetail.SupportDuration != 0)
//                     // {
//                     //     noOffMinut += supportTicketDetail.SupportDuration;
//                     // }
//                     // if (t is { Hours: > 0 })
//                     // {
//                     //     noOffMinut += t.Value.Hours / 60;
//                     // }
//                     // noOffMinut += t.Value.Minutes;
//                     var filterTicket =
//                         Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == request.TicketId);
//                     var updateTicket = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
//                         // .Set(x => x.SupportDuration, Convert.ToInt16(noOffMinut))
//                         .Set(x => x.TicketCurrentWorkingStatus, null);
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicket,
//                         cancellationToken: cancellationToken);
//
//
//
//                     var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Where(x =>
//                         x.TicketId == request.TicketId && x.UserId == request.UserId);
//                     var updateTicketLog = Builders<CrmSupportTicketLog>.Update
//                         .Set(x => x.ActivityEndTme, DateTime.Now);
//                     await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog,
//                         updateTicketLog,
//                         cancellationToken: cancellationToken);
//
//
//                     MessageRequestCommand messageRequestCommand = new MessageRequestCommand();
//                     var ticketMaster = applicationDbContext.CrmSupportTicket
//                         .AsQueryable().FirstOrDefault(x => x.TicketId == request.TicketId);
//                     string activityTypeId = string.Empty;
//                     if (ticketMaster.LastActivityStatusId == "PARTIALLY_SOLVED")
//                     {
//                         activityTypeId = "PARTIALLY_SOLVED";
//                     }
//                     else
//                     {
//                         activityTypeId = ticketMaster.LastActivityTypeId;
//                     }
//
//                     messageRequestCommand.CreateMessageRequest(applicationDbContext, ticketMaster.ContactBookId,
//                         request.TicketId, activityTypeId, ticketMaster.LastActivityStatusId, ticketMaster.ContactNo,
//                         "WHATSAPP",
//                         request.UserId, session, cancellationToken);
//                     SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand =
//                         new SupportTicketWorkLogUtilityCommand();
//                     await supportTicketWorkLogUtilityCommand.TicketWorkLog(applicationDbContext, request.UserId,
//                         "TICKET", request.TicketId, "WORK_END",
//                         "WORK_END", ticketMaster.LastActivityStatusId, activityTypeId, session,
//                         cancellationToken, systemSessionDetails);
//                     SupportTicketUserMappingCommand supportTicketUserMappingCommand =
//                         new SupportTicketUserMappingCommand();
//                     await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, request.TicketId,
//                         request.UserId, "SYSTEM", "Self Transfer",
//                         request.UserId, "NOTHING", session, cancellationToken, "", ticketMaster.LastActivityStatusId,
//                         activityTypeId, systemSessionDetails, "SYSTEM_TRANSFER",systemSessionDetails.SessionId);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.TicketId.ToString(),
//                         "SAVE", "Record Save", "SUCCESS");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 return new ApiResponse<string>(ex.Message, "Error");
//             }
//         }
//     }
// }
//

//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Workend;
//
// public class CreateWorkEndActivityCommand :IRequest<ApiResponse<string>>
// {
//
//     public required string TicketId { get; set; }
//     public required string UserId { get; set; }
//     public required string SessionId { get; set; }
//     public string WorkEndType { get; set; } = "NOTHING";
//     internal class CreateWorkEndActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateWorkEndActivityCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateWorkEndActivityCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 // var filterUserLog = Builders<UserWorkLog>.Filter.Where(x => x.TicketId==request.TicketId && x.UserId==request.UserId);
//                 // var updateUserLog = Builders<UserWorkLog>.Update
//                 //     .Set(x => x.ActivityEndTme, DateTime.Now);
//                 // await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filterUserLog, updateUserLog,
//                 //     cancellationToken: cancellationToken);
//                 var systemCheck = new CheckUserSession();
//                 var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.UserId, request.SessionId);
//
//                 if (systemSessionDetails == null)
//                 {
//                     return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                 }
//
//                 if (request.WorkEndType == "CLOSED_WORK")
//                 {
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(
//                         applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_END", request.TicketId, "WORK_END",
//                         "TICKET_TRANSFER", "WORK_END", "TICKET_CLOSED");
//                     var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                     await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(
//                         applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_END", request.TicketId);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.TicketId.ToString(),
//                         "SAVE", "Record Save", "SUCCESS");
//                 }
//                 else
//                 {
//                     var supportTicketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
//                         .Where(x => x.TicketId == request.TicketId).Select(x =>
//                             new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
//                         .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart).FirstOrDefault();
//                     // TimeSpan? t = DateTime.Now - supportTicketDetail?.TicketCurrentWorkingDateTimeStart;
//                     // int noOffMinut = 0;
//                     // if (supportTicketDetail != null && supportTicketDetail.SupportDuration != 0)
//                     // {
//                     //     noOffMinut += supportTicketDetail.SupportDuration;
//                     // }
//                     // if (t is { Hours: > 0 })
//                     // {
//                     //     noOffMinut += t.Value.Hours / 60;
//                     // }
//                     // noOffMinut += t.Value.Minutes;
//                     var filterTicket =
//                         Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == request.TicketId);
//                     var updateTicket = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
//                         // .Set(x => x.SupportDuration, Convert.ToInt16(noOffMinut))
//                         .Set(x => x.TicketCurrentWorkingStatus, null);
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicket,
//                         cancellationToken: cancellationToken);
//
//
//
//                     var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Where(x =>
//                         x.TicketId == request.TicketId && x.UserId == request.UserId);
//                     var updateTicketLog = Builders<CrmSupportTicketLog>.Update
//                         .Set(x => x.ActivityEndTme, DateTime.Now);
//                     await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog,
//                         updateTicketLog,
//                         cancellationToken: cancellationToken);
//
//
//                     MessageRequestCommand messageRequestCommand = new MessageRequestCommand();
//                     var ticketMaster = applicationDbContext.CrmSupportTicket
//                         .AsQueryable().FirstOrDefault(x => x.TicketId == request.TicketId);
//                     string activityTypeId = string.Empty;
//                     if (ticketMaster.LastActivityStatusId == "PARTIALLY_SOLVED")
//                     {
//                         activityTypeId = "PARTIALLY_SOLVED";
//                     }
//                     else
//                     {
//                         activityTypeId = ticketMaster.LastActivityTypeId;
//                     }
//
//                     messageRequestCommand.CreateMessageRequest(applicationDbContext, ticketMaster.ContactBookId,
//                         request.TicketId, activityTypeId, ticketMaster.LastActivityStatusId, ticketMaster.ContactNo,
//                         "WHATSAPP",
//                         request.UserId, session, cancellationToken);
//
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(
//                         applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_END", request.TicketId, "WORK_END",
//                         "TICKET_CLOSED", "WORK_END", "TICKET_CLOSED");
//
//                     var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                     await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(
//                         applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_END", request.TicketId);
//
//                     var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
//                     await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.TicketId, request.UserId, "SELF_TRANSFER", "", request.UserId, "NORMAL", ticketMaster.LastActivityStatusId, activityTypeId, "SELF_TRANSFER", "");
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.TicketId.ToString(),
//                         "SAVE", "Record Save", "SUCCESS");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 return new ApiResponse<string>(ex.Message, "Error");
//             }
//         }
//     }
// }
//


using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest;
using AvinyeCrm.Support.Application.Features.Utility.Other;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Workend
{
    public class CreateWorkEndActivityCommand : IRequest<ApiResponse<string>>
    {
        public required string TicketId { get; set; }
        public required string UserId { get; set; }
        public required string SessionId { get; set; }
        public string WorkEndType { get; set; } = "NOTHING";
        public string? WorkLogUniqId { get; set; }
    }

    internal class CreateWorkEndActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateWorkEndActivityCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(CreateWorkEndActivityCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();

            try
            {
                var systemSessionDetails = GetSystemSessionDetails(request.UserId, request.SessionId);

                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }

                if (request.WorkEndType == "CLOSED_WORK")
                {
                    await HandleClosedWork(session, request, systemSessionDetails, cancellationToken);
                }
                else
                {
                    await HandleDefaultWork(session, request, systemSessionDetails, cancellationToken);
                }

                await session.CommitTransactionAsync(cancellationToken);
                return new ApiResponse<string>(request.TicketId, "SAVE", "Record Save", "SUCCESS");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "Error");
            }
        }

        private SystemSessionDetail GetSystemSessionDetails(string userId, string sessionId)
        {
            var systemCheck = new CheckUserSession();
            return systemCheck.CheckUserSystemSession(applicationDbContext, userId, sessionId);
        }

        private async Task HandleClosedWork(IClientSessionHandle session, CreateWorkEndActivityCommand request, SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
        {
            var workLogCommand = new SupportTicketWorkLogCommand();
            await workLogCommand.TicketWorkLog(
                applicationDbContext, session, cancellationToken, systemSessionDetails,
                request.UserId, "WORK_END", request.TicketId, "WORK_END",
                "TICKET_TRANSFER", "WORK_END", "TICKET_CLOSED");

            var statusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
            await statusUpdateCommand.UpdateTicketStatus(
                applicationDbContext, session, cancellationToken, systemSessionDetails,
                request.UserId, "WORK_END", request.TicketId);
            await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(applicationDbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,"WORK_END","WORK_END","CLOSE_ACTIVITY","","","","","");
        }

        private async Task HandleDefaultWork(IClientSessionHandle session, CreateWorkEndActivityCommand request, SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
        {
            var supportTicketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
                .Where(x => x.TicketId == request.TicketId)
                .Select(x => new { x.TicketCurrentWorkingDateTimeStart, x.SupportDuration })
                .OrderByDescending(x => x.TicketCurrentWorkingDateTimeStart)
                .FirstOrDefault();

            var activityStatusManage = new ActivityStatusManage();
            var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
            var ticketDetail = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
                .Where(x => x.TicketId == request.TicketId);
            string ticketActivityStatusId = string.Empty;

                ticketActivityStatusId= activityStatusManage.SystemStatusActivityStatusCreateAccordingToActivityTypeWithProblem(request.TicketId,
                     applicationDbContext);
                // if (!string.IsNullOrEmpty(ticketActivityStatusId))
                // {
                //
                // }
                if (!string.IsNullOrEmpty(ticketActivityStatusId))
                {
                    await supportTicketLastActivityUpdateCommand.TicketLastSystemActivity(applicationDbContext, session,
                        cancellationToken, systemSessionDetails,
                        ticketActivityStatusId, systemSessionDetails.SessionId, request.TicketId);
                }

                var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Where(x => x.TicketId == request.TicketId);
            var updateTicket = Builders<CrmSupportTicketEntity>.Update
                .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
                .Set(x => x.TicketCurrentWorkingStatus, null);
            await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicket, cancellationToken: cancellationToken);
            var filterTicketLog = Builders<CrmSupportTicketLog>.Filter.Where(x => x.TicketId == request.TicketId && x.UserId == request.UserId);
            var updateTicketLog = Builders<CrmSupportTicketLog>.Update.Set(x => x.ActivityEndTme, DateTime.Now);
            await applicationDbContext.CrmSupportTicketLog.UpdateOneAsync(session, filterTicketLog, updateTicketLog, cancellationToken: cancellationToken);
            await SendMessageRequest(request, session, cancellationToken);
            var workLogCommand = new SupportTicketWorkLogCommand();
            await workLogCommand.TicketWorkLog(
                applicationDbContext, session, cancellationToken, systemSessionDetails,
                request.UserId, "WORK_END", request.TicketId, "WORK_END",
                "TICKET_CLOSED", "WORK_END", "TICKET_CLOSED");
            var statusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
            await statusUpdateCommand.UpdateTicketStatus(
                applicationDbContext, session, cancellationToken, systemSessionDetails,
                request.UserId, "WORK_END", request.TicketId);
            var userMappingCommand = new SupportTicketUserMappingCommand();
            await userMappingCommand.CreateTicketMapping(
                applicationDbContext, session, cancellationToken, systemSessionDetails,
                request.TicketId, request.UserId, "SELF_TRANSFER", "", request.UserId, "NORMAL",
                await GetActivityStatus(request.TicketId), await GetActivityType(request.TicketId), "SELF_TRANSFER", "");
            await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(applicationDbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,"WORK_END","WORK_END","CLOSE_ACTIVITY","","","","","");
        }

        private async Task<string> GetActivityStatus(string ticketId)
        {
            var ticketMaster = applicationDbContext.CrmSupportTicket.AsQueryable()
                .FirstOrDefault(x => x.TicketId == ticketId);
            return ticketMaster?.LastActivityStatusId ?? string.Empty;
        }

        private async Task<string> GetActivityType(string ticketId)
        {
            var ticketMaster = applicationDbContext.CrmSupportTicket.AsQueryable()
                .FirstOrDefault(x => x.TicketId == ticketId);
            return ticketMaster?.LastActivityTypeId ?? string.Empty;
        }

        private async Task SendMessageRequest(CreateWorkEndActivityCommand request, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var messageRequestCommand = new MessageRequestCommand();
            var ticketMaster = applicationDbContext.CrmSupportTicket.AsQueryable()
                .FirstOrDefault(x => x.TicketId == request.TicketId);
            string activityTypeId = ticketMaster.LastActivityStatusId == "PARTIALLY_SOLVED"
                ? "PARTIALLY_SOLVED"
                : ticketMaster.LastActivityTypeId;

             messageRequestCommand.CreateMessageRequest(
                applicationDbContext, ticketMaster.ContactBookId, request.TicketId, activityTypeId,
                ticketMaster.LastActivityStatusId, ticketMaster.ContactNo, "WHATSAPP",
                request.UserId, session, cancellationToken);
        }
    }
}
