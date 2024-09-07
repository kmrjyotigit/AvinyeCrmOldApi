// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketMapping;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TicketTransfer;
//
// public class CreateTicketTransferCommand :IRequest<ApiResponse<string>>
// {
//     public required string TicketId  { get; set; }
//     public required  string TicketTransferTo { get; set; }
//     public  string? ContactBookId { get; set; }
//     public string? TransferReason { get; set; }
//     public string?Priority { get; set; }
//     public string?Remarks { get; set; }
//     public string?ModifiedBy { get; set; }
//     public string?SessionId { get; set; }
//     internal class CreateTicketTransferCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateTicketTransferCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateTicketTransferCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
//                 SystemSessionDetail systemSessionDetails = new SystemSessionDetail();
//                 systemSessionDetails =
//                     systemCheck.CheckSystemSession(applicationDbContext, request.ModifiedBy, request.SessionId);
//                 if ( systemSessionDetails != null)
//                 {
//                     if (string.IsNullOrEmpty(request.ContactBookId))
//                     {
//                         string? ContactBookId = applicationDbContext.CrmSupportTicket.AsQueryable()
//                             .Where(x => x.TicketId == request.TicketId).Select(x => x.ContactBookId).FirstOrDefault();
//                         request.ContactBookId = ContactBookId;
//                     }
//
//                     var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//                     var activityId = await supportTicketAddActivityCommand.CreateActivity(applicationDbContext, request.ContactBookId, "CONTACT_ID",
//                         request.TicketId, "WORK_START", "TICKET_TRANSFER", "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails);
//
//                     var contactBookDetail = applicationDbContext.CrmMstContactBook
//                         .AsQueryable().FirstOrDefault(x => x.ContactBookId == request.ContactBookId);
//                     var activityId = Guid.NewGuid().ToString();
//                     CrmActivityEntity crmSuptActivity = new CrmActivityEntity
//                     {
//                         ActivityId = activityId,
//                         TicketId = request.TicketId,
//                         LastActivityStatusId = "WORK_START",
//                         LastActivityTypeId = "TICKET_TRANSFER",
//                         ContactBookId = request.ContactBookId,
//                         SystemSessionId = "",
//                         OrganizationId = contactBookDetail?.OrganizationId,
//                         ContactPersonId = contactBookDetail?.ContactPersonId,
//                         OrganizationName = contactBookDetail.OrganizationName,
//                         ContactPersonName = contactBookDetail.ContactPersonName,
//                         ContactNo = contactBookDetail.CommunicationDetail,
//                         ActivitySourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
//                         LastActivityDateTime = DateTime.Now,
//                         CreatedBy = request.ModifiedBy,
//                         CreatedOn = DateTime.Now,
//                         ChildOrganizationId = null,
//                         ActivityRemarks = request.Remarks
//                     };
//                     await applicationDbContext.CrmActivity
//                         .InsertOneAsync(session, crmSuptActivity, cancellationToken: cancellationToken)
//                         .ConfigureAwait(false);
//                     SupportTicketUserMappingCommand supportTicketUserMappingCommand =
//                         new SupportTicketUserMappingCommand();
//                     await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, request.TicketId,
//                         request.TicketTransferTo, "SYSTEM", "Self Transfer",
//                         request.ModifiedBy, request.Priority, session, cancellationToken, "","WORK_START","TICKET_TRANSFER",systemSessionDetails,"TICKET_TRANSFER",request.TransferReason);
//                     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
//                     var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.LastActivityById, request.ModifiedBy)
//                         .Set(x => x.LastActivityReferenceId, activityId)
//                         .Set(x => x.TicketCurrentWorkingStatus, null)
//                         .Set(x => x.LastActivityDateTime, DateTime.Now)
//                         .Set(x => x.LastActivityStatusId, "WORK_START")
//                         .Set(x => x.LastActivitySessionId, request.SessionId)
//                         .Set(x => x.LastActivityTypeId, "TICKET_TRANSFER");
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
//                         updateTicketActivity,
//                         cancellationToken: cancellationToken);
//                     SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand =
//                         new SupportTicketWorkLogUtilityCommand();
//                     await supportTicketWorkLogUtilityCommand.TicketWorkLog(applicationDbContext, request.ModifiedBy,
//                         "TICKET", request.TicketId, "WORK_END",
//                         "WORK_TICKET_TRANSFER", "TICKET_TRANSFER", "WORK_START", session,
//                         cancellationToken,systemSessionDetails);
//                     // await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext,
//                     //     request.TicketId,
//                     //     request.modifiedBy,
//                     //     "TICKET_TRANSFER","WORK_START",
//                     //     "ACTIVITY_SUBMIT", 1, session, cancellationToken,request.SessionId);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(activityId,
//                         "Save","Record Save successfully", "SUCCESS");
//                 }
//                 else
//                 {
//                     return new ApiResponse<string>(request.SessionId,"SESSION",
//                         "Session Expire", "SESSION_EXPIRE");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 return new ApiResponse<string>(ex.Message, "ERROR",ex.Message,"ERROR");
//             }
//         }
//     }
// }
//

//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using MediatR;
// using MongoDB.Driver;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TicketTransfer;
//
// public class CreateTicketTransferCommand :IRequest<ApiResponse<string>>
// {
//     public required string TicketId  { get; set; }
//     public required  string TicketTransferTo { get; set; }
//     public  string? ContactBookId { get; set; }
//     public required string TransferReason { get; set; }
//     public string?Priority { get; set; }
//     public string?Remarks { get; set; }
//     public string?ModifiedBy { get; set; }
//     public string?SessionId { get; set; }
//     internal class CreateTicketTransferCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateTicketTransferCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateTicketTransferCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
//                 SystemSessionDetail systemSessionDetails = new SystemSessionDetail();
//                 systemSessionDetails =
//                     systemCheck.CheckSystemSession(applicationDbContext, request.ModifiedBy, request.SessionId);
//                 if ( systemSessionDetails != null)
//                 {
//                     if (string.IsNullOrEmpty(request.ContactBookId))
//                     {
//                         string? ContactBookId = applicationDbContext.CrmSupportTicket.AsQueryable()
//                             .Where(x => x.TicketId == request.TicketId).Select(x => x.ContactBookId).FirstOrDefault();
//                         request.ContactBookId = ContactBookId;
//                     }
//
//                     var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//                     var activityId = await supportTicketAddActivityCommand.CreateActivity(applicationDbContext, request.ContactBookId, "CONTACT_ID",
//                         request.TicketId, "WORK_START", "TICKET_TRANSFER", "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails,request.TransferReason);
//
//                     var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
//                     await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.TicketId,request.TicketTransferTo, "TRANSFER",request.Remarks,request.ModifiedBy,request.Priority, "WORK_START", "TICKET_TRANSFER", "SELF_TRANSFER", "");
//
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails, request.ModifiedBy, "WORK_END", request.TicketId,"WORK_START","TICKET_TRANSFER","WORK_START","TICKET_TRANSFER");
//
//
//
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(activityId,
//                         "Save","Record Save successfully", "SUCCESS");
//                 }
//                 else
//                 {
//                     return new ApiResponse<string>(request.SessionId,"SESSION",
//                         "Session Expire", "SESSION_EXPIRE");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 return new ApiResponse<string>(ex.Message, "ERROR",ex.Message,"ERROR");
//             }
//         }
//     }
// }
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using MediatR;
// using MongoDB.Driver;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TicketTransfer;
//
// public class CreateTicketTransferCommand : IRequest<ApiResponse<string>>
// {
//     public required string TicketId { get; set; }
//     public required string TicketTransferTo { get; set; }
//     public string? ContactBookId { get; set; }
//     public required string TransferReason { get; set; }
//     public string? Priority { get; set; }
//     public string? Remarks { get; set; }
//     public string? ModifiedBy { get; set; }
//     public string? SessionId { get; set; }
//
//     internal class CreateTicketTransferCommandHandler : IRequestHandler<CreateTicketTransferCommand, ApiResponse<string>>
//     {
//         private readonly ICrMDbContext _applicationDbContext;
//         private readonly IMapper _mapper;
//
//         public CreateTicketTransferCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         {
//             _applicationDbContext = applicationDbContext;
//             _mapper = mapper;
//         }
//
//         public async Task<ApiResponse<string>> Handle(CreateTicketTransferCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(_applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//
//             try
//             {
//                 var systemSessionDetails = CheckSystemSession(request.ModifiedBy, request.SessionId);
//                 if (systemSessionDetails == null)
//                 {
//                     return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expire", "SESSION_EXPIRE");
//                 }
//
//                 request.ContactBookId ??= GetContactBookId(request.TicketId);
//
//                 var activityId = await CreateActivityAsync(request, session, cancellationToken, systemSessionDetails);
//                 await CreateTicketMappingAsync(request, session, cancellationToken, systemSessionDetails);
//                 await CreateTicketWorkLogAsync(request, session, cancellationToken, systemSessionDetails);
//                 var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                 await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(_applicationDbContext, session, cancellationToken, systemSessionDetails, request.ModifiedBy, "WORK_END", request.TicketId);
//
//                 var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
//                 await supportTicketLastActivityUpdateCommand.TicketLastActivity(_applicationDbContext, session, cancellationToken, systemSessionDetails, request.ModifiedBy, activityId,"WORK_START","TICKET_TRANSFER", systemSessionDetails.SessionId, request.TicketId);
//
//
//                 await session.CommitTransactionAsync(cancellationToken);
//
//                 return new ApiResponse<string>(activityId, "Save", "Record Save successfully", "SUCCESS");
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 // Log the exception
//                 return new ApiResponse<string>(ex.Message, "ERROR", ex.Message, "ERROR");
//             }
//         }
//
//         private SystemSessionDetail CheckSystemSession(string? modifiedBy, string? sessionId)
//         {
//             var systemCheck = new SystemSettingsSessionCheckUtility();
//             return systemCheck.CheckSystemSession(_applicationDbContext, modifiedBy, sessionId);
//         }
//
//         private string? GetContactBookId(string ticketId)
//         {
//             return _applicationDbContext.CrmSupportTicket.AsQueryable()
//                 .Where(x => x.TicketId == ticketId)
//                 .Select(x => x.ContactBookId)
//                 .FirstOrDefault();
//         }
//
//         private async Task<string> CreateActivityAsync(CreateTicketTransferCommand request, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails)
//         {
//             var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//             return await supportTicketAddActivityCommand.CreateActivity(
//                 _applicationDbContext, request.ContactBookId, "CONTACT_ID",
//                 request.TicketId, "WORK_START", "TICKET_TRANSFER", "SYSTEM_WEB_APP",
//                 session, cancellationToken, systemSessionDetails, request.TransferReason);
//         }
//
//         private async Task CreateTicketMappingAsync(CreateTicketTransferCommand request, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails)
//         {
//             var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
//             await supportTicketUserMappingCommand.CreateTicketMapping(
//                 _applicationDbContext, session, cancellationToken, systemSessionDetails,
//                 request.TicketId, request.TicketTransferTo, "TRANSFER", request.Remarks,
//                 request.ModifiedBy, request.Priority, "WORK_START", "TICKET_TRANSFER",
//                 "SELF_TRANSFER", "");
//         }
//
//         private async Task CreateTicketWorkLogAsync(CreateTicketTransferCommand request, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails)
//         {
//             var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//             await supportTicketWorkLogCommand.TicketWorkLog(
//                 _applicationDbContext, session, cancellationToken, systemSessionDetails,
//                 request.ModifiedBy, "WORK_END", request.TicketId, "WORK_START",
//                 "TICKET_TRANSFER", "WORK_START", "TICKET_TRANSFER");
//         }
//     }
// }


using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TicketTransfer
{
    public class CreateTicketTransferCommand : IRequest<ApiResponse<string>>
    {
        public required string TicketId { get; set; }
        public required string TicketTransferTo { get; set; }
        public string? ContactBookId { get; set; }
        public required string TransferReason { get; set; }
        public string? TransferSystemCode { get; set; } = "TICKET_TRANSFER";
        public string? Priority { get; set; }
        public string? Remarks { get; set; }
        public string? ModifiedBy { get; set; }
        public string? SessionId { get; set; }
public string? WorkLogUniqId { get; set; }
        internal class CreateTicketTransferCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
            : IRequestHandler<CreateTicketTransferCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<string>> Handle(CreateTicketTransferCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                var childSpan = sentryHub.GetSpan()?.StartChild("TRANSFER_TICKET");
                try
                {
                    var systemSessionDetails = CheckSystemSession(request.ModifiedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }

                    var workingStatus = applicationDbContext.CrmSupportTicket
                        .AsQueryable()
                        .FirstOrDefault(x => x.TicketId == request.TicketId && x.TicketCurrentWorkingStatus == "WORKING" && x.TicketCurrentWorkingBy!=request.ModifiedBy);
                    if (workingStatus != null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "ALREADY_WORKING");
                    }

                    request.ContactBookId ??= GetContactBookId(request.TicketId);

                    var activityId = await CreateActivityAsync(request, session, cancellationToken, systemSessionDetails);
                    await CreateTicketMappingAndLogAsync(request, session, cancellationToken, systemSessionDetails, activityId);
                    if (request.ModifiedBy != request.TicketTransferTo)
                    {
                        await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(
                            applicationDbContext, session, cancellationToken, systemSessionDetails,
                            request.WorkLogUniqId, request.TicketId, "TICKET_TRANSFER", "WORK_START", "SHORT_ACTIVITY",
                            request.ContactBookId, request.ContactBookId, "", "", activityId);
                    }

                    await session.CommitTransactionAsync(cancellationToken);

                    return new ApiResponse<string>(activityId, "Save", "Record saved successfully", "SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    childSpan?.Finish(SpanStatus.InternalError);
                    return new ApiResponse<string>(ex.Message, "ERROR", ex.Message, "ERROR");
                }
            }

            private SystemSessionDetail CheckSystemSession(string? modifiedBy, string? sessionId)
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                return systemCheck.CheckSystemSession(applicationDbContext, modifiedBy, sessionId);
            }

            private string? GetContactBookId(string ticketId)
            {
                return applicationDbContext.CrmSupportTicket.AsQueryable()
                    .Where(x => x.TicketId == ticketId)
                    .Select(x => x.ContactBookId)
                    .FirstOrDefault();
            }

            private async Task<string> CreateActivityAsync(CreateTicketTransferCommand request, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails)
            {
                var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();

                var ticketTransferTo = applicationDbContext.MstSystemUser
                    .AsQueryable().FirstOrDefault(x => x.UserId == request.TicketTransferTo)
                    ?.FirstName;
                var ticketTransferFrom = applicationDbContext.MstSystemUser
                    .AsQueryable().FirstOrDefault(x => x.UserId == request.ModifiedBy)
                    ?.FirstName;

                string _Message=string.Empty;
                if (request.TicketTransferTo == request.ModifiedBy)
                {

                    _Message = "Self Transfer by " + ticketTransferTo;

                }
                else
                {
                    if (!string.IsNullOrEmpty(request.TransferReason))
                    {
                        _Message = "Ticket Transfer to " + ticketTransferTo + " by " + ticketTransferFrom + " :" +
                                   request.TransferReason;
                    }
                    else
                    {
                        _Message = "Ticket Transfer to " + ticketTransferTo + " by " + ticketTransferFrom + " :" +
                                   request.TransferReason;
                    }
                }


                return await supportTicketAddActivityCommand.CreateActivity(
                    applicationDbContext, request.ContactBookId, "CONTACT_ID",
                    request.TicketId, "WORK_START", "TICKET_TRANSFER", "SYSTEM_WEB_APP",
                    session, cancellationToken, systemSessionDetails, request.TransferReason,_Message);
            }

            private async Task CreateTicketMappingAndLogAsync(CreateTicketTransferCommand request, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails, string activityId)
            {
                var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
                await supportTicketUserMappingCommand.CreateTicketMapping(
                    applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.TicketId, request.TicketTransferTo, "TRANSFER", request.Remarks,
                    request.ModifiedBy, request.Priority, "WORK_START", "TICKET_TRANSFER",
                   request.TransferSystemCode, request.TransferReason);

                var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
                await supportTicketWorkLogCommand.TicketWorkLog(
                    applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.ModifiedBy, "WORK_END", request.TicketId, "WORK_START",
                    "TICKET_TRANSFER", "WORK_START", "TICKET_TRANSFER");

                var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
                await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(
                    applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.ModifiedBy, "WORK_END", request.TicketId);

                var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
                await supportTicketLastActivityUpdateCommand.TicketLastActivity(
                    applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.ModifiedBy, activityId, "WORK_START", "TICKET_TRANSFER", systemSessionDetails.SessionId, request.TicketId);
            }
        }
    }
}
