// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.Audit;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
//
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.SkipTicket
// {
//     public class CreateSkipTicketCommand : IRequest<ApiResponse<string>>
//     {
//         public string?ContactBookId { get; set; }
//         public required string TicketId { get; set; }
//         public required string SkipReason { get; set; }
//         public required string SkipRemarks { get; set; }
//         public required string CreatedBy { get; set; }
//         public required string SessionId { get; set; }
//         public DateTime? CreatedOn { get; set; } = DateTime.Now;
//
//         internal class CreateSkipTicketCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper, IHub sentryHub)
//             : IRequestHandler<CreateSkipTicketCommand, ApiResponse<string>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IHub _sentryHub = sentryHub;
//             public async Task<ApiResponse<string>> Handle(CreateSkipTicketCommand request, CancellationToken cancellationToken)
//             {
//                 var startSession = new DatabaseSession(applicationDbContext);
//                 var session =await startSession.StartDatabaseSession(cancellationToken);
//                 var childSpan = sentryHub.GetSpan()?.StartChild("SKIP_TICKET");
//                 var auditService = new AuditService(applicationDbContext,session);
//                 try
//                 {
//                     var systemSessionDetails = new SystemSettingsSessionCheckUtility()
//                         .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//                     if (string.IsNullOrEmpty(request.ContactBookId))
//                     {
//                         request.ContactBookId = applicationDbContext.CrmSupportTicket.AsQueryable()
//                             .Where(x => x.TicketId == request.TicketId)
//                             .Select(x => x.ContactBookId).FirstOrDefault();
//                     }
//                     var contactBookDetail = applicationDbContext.CrmMstContactBook
//                         .AsQueryable().FirstOrDefault(x => x.ContactBookId == request.ContactBookId);
//
//                     var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//                     var activityId = await supportTicketAddActivityCommand.CreateActivity(applicationDbContext,request.ContactBookId, "CONTACT_ID",
//                         request.TicketId, "WORK_PENDING", "TICKET_SKIP", "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails);
//
//
//
//
//
//
//
//
//                     var workLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
//
//
//
//
//
//                         await workLogUtilityCommand.TicketWorkLog(applicationDbContext, request.CreatedBy,
//                             "TICKET", request.TicketId, "WORK_END",
//                             "WORK_SKIP", "WORK_PENDING", "TICKET_SKIP", session,
//                             cancellationToken,systemSessionDetails);
//                         //await workLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext, request.TicketId, request.CreatedBy, "TICKET_SHORT_ACTIVITY", "SKIP", "TICKET_SKIP", 1, session, cancellationToken, request.SessionId);
//                        // string activityId = Guid.NewGuid().ToString();
//
//                         CrmActivityEntity crmActivityEntity = new CrmActivityEntity
//                         {
//                             ActivityId = activityId,
//                             TicketId = request.TicketId,
//                             LastActivityTypeId = "TICKET_SKIP",
//                             LastActivityStatusId = "WORK_PENDING",
//                             LastActivityById = request.CreatedBy,
//                             LastModifiedBy = request.CreatedBy,
//                             ContactBookId = request.ContactBookId,
//                             ActivitySourceId = "WEB_APP",
//                             ActivityRemarks = request.SkipRemarks,
//                             OrganizationId = contactBookDetail.OrganizationId,
//                             ContactPersonId = contactBookDetail.ContactPersonId,
//                             ContactPersonName = contactBookDetail!.ContactPersonName,
//                             OrganizationName = contactBookDetail.OrganizationName,
//                             ActivityMainCategoryId = "SUPPORT",
//                             LastActivityDateTime = DateTime.Now,
//                             CreatedBy = request.CreatedBy,
//                             CreatedOn = DateTime.Now,
//                             SessionId = request.SessionId,
//                             ContactNo = contactBookDetail.CommunicationDetail,
//                             ContactPersonOther = "",
//                             ChildOrganizationId="",
//                             LastActivityReason = request.SkipReason
//                         };
//                         await applicationDbContext.CrmActivity
//                             .InsertOneAsync(session, crmActivityEntity, cancellationToken: cancellationToken)
//                             .ConfigureAwait(false);
//                         var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
//                         var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                             .Set(x => x.LastActivityById, request.CreatedBy)
//                             .Set(x => x.LastActivityReferenceId, activityId)
//                             .Set(x => x.LastActivityDateTime, DateTime.Now)
//                             .Set(x => x.LastActivityStatusId, "WORK_START")
//                             .Set(x => x.TicketCurrentWorkingStatus, null)
//                             .Set(x => x.LastActivitySessionId, request.SessionId)
//                             .Set(x => x.LastActivityTypeId, "TICKET_SKIP");
//                         await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
//                             updateTicketActivity,
//                             cancellationToken: cancellationToken);
//                         var filterMyTicket = Builders<CrmSupportTicketUserMappingEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
//                         var updateMyTicket = Builders<CrmSupportTicketUserMappingEntity>.Update
//                             .Set(x => x.LastActivitySessionId, request.SessionId);
//                         await applicationDbContext.CrmSupportTicketUserMapping.UpdateOneAsync(session, filterMyTicket,
//                             updateMyTicket, cancellationToken: cancellationToken);
//                         await session.CommitTransactionAsync(cancellationToken);
//
//
//                     return new ApiResponse<string>("","SAVE","Ticket created successfully","SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ex.Message, "Error",ex.Message,"ERROR");
//                 }
//             }
//         }
//     }
// }



//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.Audit;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using MediatR;
// using MongoDB.Driver;
//
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.SkipTicket
// {
//     public class CreateSkipTicketCommand : IRequest<ApiResponse<string>>
//     {
//         public string?ContactBookId { get; set; }
//         public required string TicketId { get; set; }
//         public required string SkipReason { get; set; }
//         public required string SkipRemarks { get; set; }
//         public required string CreatedBy { get; set; }
//         public required string SessionId { get; set; }
//         public DateTime? CreatedOn { get; set; } = DateTime.Now;
//
//         internal class CreateSkipTicketCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper, IHub sentryHub)
//             : IRequestHandler<CreateSkipTicketCommand, ApiResponse<string>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IHub _sentryHub = sentryHub;
//             public async Task<ApiResponse<string>> Handle(CreateSkipTicketCommand request, CancellationToken cancellationToken)
//             {
//                 var startSession = new DatabaseSession(applicationDbContext);
//                 var session =await startSession.StartDatabaseSession(cancellationToken);
//                 var childSpan = sentryHub.GetSpan()?.StartChild("SKIP_TICKET");
//                 var auditService = new AuditService(applicationDbContext,session);
//                 try
//                 {
//                     var systemSessionDetails = new SystemSettingsSessionCheckUtility()
//                         .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//                     if (string.IsNullOrEmpty(request.ContactBookId))
//                     {
//                         request.ContactBookId = applicationDbContext.CrmSupportTicket.AsQueryable()
//                             .Where(x => x.TicketId == request.TicketId)
//                             .Select(x => x.ContactBookId).FirstOrDefault();
//                     }
//                     var contactBookDetail = applicationDbContext.CrmMstContactBook
//                         .AsQueryable().FirstOrDefault(x => x.ContactBookId == request.ContactBookId);
//
//                     var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//                     var activityId = await supportTicketAddActivityCommand.CreateActivity(applicationDbContext,request.ContactBookId, "CONTACT_ID",
//                         request.TicketId, "WORK_PENDING", "TICKET_SKIP", "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails,request.SkipReason,request.SkipRemarks);
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, "WORK_END", request.TicketId,"WORK_PENDING","TICKET_SKIP","WORK_PENDING","TICKET_SKIP");
//
//                     var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                     await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, "WORK_END", request.TicketId);
//
//                     var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
//                     await supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, activityId,"WORK_PENDING","TICKET_SKIP", systemSessionDetails.SessionId, request.TicketId);
//
//                     await session.CommitTransactionAsync(cancellationToken);
//
//                     return new ApiResponse<string>("","SAVE","Ticket created successfully","SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     childSpan?.Finish(SpanStatus.InternalError);
//                     return new ApiResponse<string>(ex.Message, "Error",ex.Message,"ERROR");
//                 }
//             }
//         }
//     }
// }
//
//

using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.SkipTicket
{
    public class CreateSkipTicketCommand : IRequest<ApiResponse<string>>
    {
        public string? ContactBookId { get; set; }
        public required string TicketId { get; set; }
        public required string SkipReason { get; set; }
        public required string SkipRemarks { get; set; }
        public required string CreatedBy { get; set; }
        public required string SessionId { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.Now;
        public string? WorkLogUniqId { get; set; }
        internal class CreateSkipTicketCommandHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            IHub sentryHub)
            : IRequestHandler<CreateSkipTicketCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<string>> Handle(CreateSkipTicketCommand request, CancellationToken cancellationToken)
            {
                using var session = await new DatabaseSession(applicationDbContext).StartDatabaseSession(cancellationToken);
                var childSpan = sentryHub.GetSpan()?.StartChild("SKIP_TICKET");
                var auditService = new AuditService(applicationDbContext, session);

                try
                {
                    var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                        .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }

                    if (string.IsNullOrEmpty(request.ContactBookId))
                    {
                        request.ContactBookId = applicationDbContext.CrmSupportTicket.AsQueryable()
                            .Where(x => x.TicketId == request.TicketId)
                            .Select(x => x.ContactBookId)
                            .FirstOrDefault();
                    }

                    var contactBookDetail = applicationDbContext.CrmMstContactBook
                        .AsQueryable()
                        .FirstOrDefault(x => x.ContactBookId == request.ContactBookId);
                    var ticketLastStatus =  applicationDbContext.CrmSupportTicket.AsQueryable()
                        .Where(x => x.TicketId == request.TicketId).Select(x => x.LastActivityTypeId).
                        FirstOrDefault();


                    var activityId = await new SupportTicketAddActivityCommand().CreateActivity(
                        applicationDbContext, request.ContactBookId, "CONTACT_ID", request.TicketId,
                        "WORK_PENDING", "TICKET_SKIP", "SYSTEM_WEB_APP", session, cancellationToken,
                        systemSessionDetails, request.SkipReason, request.SkipRemarks);
                    await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(applicationDbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,"TICKET_SKIP","WORK_PENDING","SHORT_ACTIVITY",request.ContactBookId,"","","",activityId);
                    var commands = new (Func<Task> Action, string Description)[]
                    {
                        (async () => await new SupportTicketWorkLogCommand().TicketWorkLog(
                            applicationDbContext, session, cancellationToken, systemSessionDetails,
                            request.CreatedBy, "WORK_END", request.TicketId, "WORK_PENDING", "TICKET_SKIP",
                            "WORK_PENDING", "TICKET_SKIP"), "Support Ticket Work Log"),

                        (async () => await new SupportTicketWorkingStatusUpdateCommand().UpdateTicketStatus(
                            applicationDbContext, session, cancellationToken, systemSessionDetails,
                            request.CreatedBy, "WORK_END", request.TicketId), "Update Ticket Status"),

                        (async () => await new SupportTicketLastActivityUpdateCommand().TicketLastActivity(
                            applicationDbContext, session, cancellationToken, systemSessionDetails,
                            request.CreatedBy, activityId, "WORK_PENDING", "TICKET_SKIP",
                            systemSessionDetails.SessionId, request.TicketId), "Update Last Activity")
                    };

                    foreach (var (action, description) in commands)
                    {
                        await action();
                    }

                    if (ticketLastStatus == "HIGH_PRIORITY")
                    {
                        var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
                        await  supportTicketLastActivityUpdateCommand.TicketLastActivity(
                            applicationDbContext, session, cancellationToken, systemSessionDetails,
                            request.CreatedBy, activityId, "WORK_PENDING", "HIGH_PRIORITY",
                            systemSessionDetails.SessionId, request.TicketId);
                    }
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>("", "SAVE", "Ticket created successfully", "SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    childSpan?.Finish(SpanStatus.InternalError);
                    return new ApiResponse<string>(ex.Message, "Error", ex.Message, "ERROR");
                }
            }
        }
    }
}

