// // using AutoMapper;
// // using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
// // using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketMapping;
// // using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// // using AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest;
// // using AvinyeCrm.Support.Application.Features.Utility.Other;
// // using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactBook;
// // using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// // using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// // using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// // using AvinyeCrm.Support.Application.Shared.Interface;
// // using AvinyeCrm.Support.Application.Wrappers;
// // using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// // using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// // using AvinyeCrm.Support.Domain.model;
// // using MediatR;
// // using MongoDB.Driver;
// // using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
// //
// // namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.ShortActivity;
// //
// // public class CreateTicketShortActivityCommand :IRequest<ApiResponse<string>>
// // {
// //     public required string TicketId { get; set; }
// //     public string? OrganizationId  { get; set; } = "";
// //     public string? ContactId { get; set; } = "";
// //     public required string? ChildOrganizationId { get; set; }
// //     public string?ContactPersonOther { get; set; }
// //     public string?ActivityTypeId { get; set; }
// //     public string?ActivityRemarks { get; set; }
// //     public string?MobileNoTo { get; set; }
// //     public DateTime? ReminderDateTime { get; set; }
// //     public byte? IsActive { get; set; } = 1;
// //     public byte? IsDeleted { get; set; } = 0;
// //     public string? CreatedBy { get; set; }
// //     public string?SessionId { get; set; }
// //     internal class CreateTicketShortActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
// //         : IRequestHandler<CreateTicketShortActivityCommand, ApiResponse<string>>
// //     {
// //         public async Task<ApiResponse<string>> Handle(CreateTicketShortActivityCommand request, CancellationToken cancellationToken)
// //         {
// //             var client = new MongoClient(applicationDbContext.ConnectionStrings);
// //             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
// //             session.StartTransaction();
// //             try
// //             {
// //                 SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
// //                 var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy!, request.SessionId!);
// //                 if (systemSessionDetails != null)
// //                 {
// //                     var employeeDetail = applicationDbContext.MstSystemUser
// //                         .AsQueryable().First(x => x.UserId == request.CreatedBy);
// //
// //                     var activityId = Guid.NewGuid().ToString();
// //                     string callLogId = Guid.NewGuid().ToString();
// //                     ActivityStatusManage activityStatusManage = new ActivityStatusManage();
// //                     string activityStatusId =
// //                         activityStatusManage.ActivityStatusCreateAccordingToActivityType(request.ActivityTypeId!);
// //                     string contactPersonName;
// //                     string? contactBookId = string.Empty;
// //                     string? contactNo = string.Empty;
// //                     var ticketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
// //                         .Where(x => x.TicketId == request.TicketId).Select(s=> new{ s.ContactBookId,s.ContactNo}).FirstOrDefault();
// //                     if (ticketDetail != null)
// //                     {
// //                         contactBookId = ticketDetail.ContactBookId;
// //                         contactNo = ticketDetail.ContactNo;
// //                     }
// //                     var contactBookDetail = new List<ContactBookDetail>
// //                     {
// //                         new ContactBookDetail
// //                         {
// //                             ContactPerson = request.ContactId != null ? new CrmMstContactPersonUtility().GetContactPerson(request.ContactId, applicationDbContext) : null,
// //                             OrganizationName = request.OrganizationId != null ? new CrmMstOrganizationUtility().GetOrganizationName(request.OrganizationId, applicationDbContext) : null
// //                         }
// //                     };
// //                     if (string.IsNullOrEmpty(contactBookDetail[0].OrganizationName))
// //                     {
// //                         contactBookDetail = null;
// //                         if (string.IsNullOrEmpty(request.ContactId) && !string.IsNullOrEmpty(contactBookId))
// //                         {
// //                             contactBookDetail = new CrmMstContactBookUtility().GetContactBookDetail(request.ContactId, applicationDbContext);
// //                         }
// //                     }
// //                     string? s = contactBookDetail?[0].ContactPerson;
// //                     // string ticketCurrentStatusId = "";
// //                     CrmActivityEntity crmActivityEntity = new CrmActivityEntity
// //                     {
// //                         ActivityId = activityId,
// //                         TicketId = request.TicketId,
// //                         LastActivityTypeId = request.ActivityTypeId,
// //                         LastActivityStatusId = activityStatusId,
// //                         LastActivityById = request.CreatedBy,
// //                         LastModifiedBy = request.CreatedBy,
// //                         ContactBookId = contactBookId,
// //                         ActivitySourceId = "WEB_APP",
// //                         ActivityRemarks = request.ActivityRemarks,
// //                         OrganizationId = request.OrganizationId,
// //                         ContactPersonId = request.ContactId,
// //                         ContactPersonName = contactBookDetail?[0].ContactPerson,
// //                         OrganizationName = contactBookDetail?[0].OrganizationName,
// //                         ActivityMainCategoryId = "SUPPORT",
// //                         LastActivityDateTime = DateTime.Now,
// //                         CreatedBy = request.CreatedBy,
// //                         CreatedOn = DateTime.Now,
// //                         SessionId = request.SessionId,
// //                         ContactNo = request.MobileNoTo,
// //                         CompanyCode = systemSessionDetails.CompanyCode,
// //                         BranchCode = systemSessionDetails.BranchCode,
// //                         LocationCode = systemSessionDetails.LocationCode,
// //                         NodeCode = systemSessionDetails.NodeCode,
// //                         FinancialYearId = systemSessionDetails.FinancialYearId,
// //                         ContactPersonOther = request.ContactPersonOther,
// //                         ChildOrganizationId=request.ChildOrganizationId,
// //                     };
// //                     await applicationDbContext.CrmActivity
// //                         .InsertOneAsync(session, crmActivityEntity, cancellationToken: cancellationToken)
// //                         .ConfigureAwait(false);
// //                     string communicationId = Guid.NewGuid().ToString();
// //                     CrmCommunicationEntity crmCommunicationEntity = new CrmCommunicationEntity
// //                     {
// //                         CommunicationId = communicationId,
// //                         CommunicationCategory = "",
// //                         ActivityId = activityId,
// //                         TicketId = request.TicketId,
// //                         MobileEmailTo = employeeDetail.MobileNo,
// //                         MobileEmailFrom = request.MobileNoTo,
// //                         CommunicationTime = DateTime.Now,
// //                         ContactPersonTo = employeeDetail.FirstName,
// //                         ContactPersonFrom = "",
// //                         CommunicationType = "CALL",
// //                         CommunicationStatus = "null"
// //                     };
// //                     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
// //                     var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
// //                         .Set(x => x.LastActivityById, request.CreatedBy)
// //                         .Set(x => x.LastActivityReferenceId, activityId)
// //                         .Set(x => x.LastActivityDateTime, DateTime.Now)
// //                         .Set(x => x.LastActivityStatusId, activityStatusId)
// //                         .Set(x => x.OrganizationId, request.OrganizationId)
// //                         .Set(x => x.ContactPersonId, request.ContactId)
// //                         .Set(x => x.LastActivityTypeId, request.ActivityTypeId)
// //                         .Set(x => x.TicketCurrentWorkingStatus, null)
// //                         .Set(x => x.LastActivitySessionId, request.SessionId);
// //                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
// //                         updateTicketActivity,
// //                         cancellationToken: cancellationToken);
// //
// //                     await LogTicketWork(request, session, cancellationToken,activityStatusId,systemSessionDetails);
// //                     await UpdateSupportTicketCounter(request, session, cancellationToken);
// //                     await SendMessageRequest(applicationDbContext, request, contactBookId, activityStatusId, contactNo, session, cancellationToken);
// //                     await session.CommitTransactionAsync(cancellationToken).ConfigureAwait(false);
// //                     return new ApiResponse<string>(crmActivityEntity.ActivityId.ToString(),"Activity Saved",
// //                         "Record Save successfully","SUCCESS");
// //                 }
// //                 else
// //                 {
// //                     return new ApiResponse<string>(request.SessionId,"SESSION",
// //                         "Session is expire", "SESSION_EXPIRE");
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 await session.AbortTransactionAsync(cancellationToken);
// //                 return new ApiResponse<string>(ex.Message,"Error", ex.Message,"ERROR");
// //             }
// //         }
// //         private async Task LogTicketWork(CreateTicketShortActivityCommand request, IClientSessionHandle session, CancellationToken cancellationToken,string activityStatusId,SystemSessionDetail systemSessionDetail)
// //         {
// //             var workLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
// //             if (request.CreatedBy != null)
// //             {
// //                 SupportTicketUserMappingCommand supportTicketUserMappingCommand =
// //                     new SupportTicketUserMappingCommand();
// //                 await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext,request.TicketId,
// //                     request.CreatedBy, "SYSTEM", "Self Transfer",
// //                     request.CreatedBy, "NOTHING", session,cancellationToken,"",activityStatusId,request.ActivityTypeId,systemSessionDetail,"SYSTEM_TRANSFER",systemSessionDetail.SessionId);
// //                 await workLogUtilityCommand.TicketWorkLog(applicationDbContext, request.CreatedBy,
// //                     "TICKET", request.TicketId, "WORK_END",
// //                     "WORK_SHORT_ACTIVITY", activityStatusId, request.ActivityTypeId, session,
// //                     cancellationToken,systemSessionDetail);
// //                 //await workLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext, request.TicketId, request.CreatedBy, "TICKET_SHORT_ACTIVITY", "SUBMIT", "SHORT_ACTIVITY_SUBMIT", 1, session, cancellationToken, request.SessionId);
// //             }
// //         }
// //
// //         private async Task UpdateSupportTicketCounter(CreateTicketShortActivityCommand request, IClientSessionHandle session, CancellationToken cancellationToken)
// //         {
// //             var counterUpdateUtility = new SupportTicketCounterUpdateUtility();
// //             await counterUpdateUtility.UpdateCounterAccordingActivityType(applicationDbContext, request.TicketId, request.ActivityTypeId, session, cancellationToken);
// //         }
// //
// //         private async Task SendMessageRequest(ICrMDbContext applicationDbContext, CreateTicketShortActivityCommand request, string? contactBookId, string activityStatusId, string? contactNo, IClientSessionHandle session, CancellationToken cancellationToken)
// //         {
// //             var messageRequestCommand = new MessageRequestCommand();
// //             messageRequestCommand.CreateMessageRequest(applicationDbContext, contactBookId, request.TicketId, request.ActivityTypeId, activityStatusId, contactNo, "WHATSAPP", request.CreatedBy, session, cancellationToken);
// //         }
// //     }
// // }
// //
//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketMapping;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest;
// using AvinyeCrm.Support.Application.Features.Utility.Other;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactBook;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.model;
// using MediatR;
// using MongoDB.Driver;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.ShortActivity;
//
// public class CreateTicketShortActivityCommand :IRequest<ApiResponse<string>>
// {
//     public required string TicketId { get; set; }
//     public string? OrganizationId  { get; set; } = "";
//     public string? ContactId { get; set; } = "";
//     public required string? ChildOrganizationId { get; set; }
//     public string?ContactPersonOther { get; set; }
//     public string?ActivityTypeId { get; set; }
//     public string?ActivityRemarks { get; set; }
//     public string?MobileNoTo { get; set; }
//     public DateTime? ReminderDateTime { get; set; }
//     public byte? IsActive { get; set; } = 1;
//     public byte? IsDeleted { get; set; } = 0;
//     public string? CreatedBy { get; set; }
//     public string?SessionId { get; set; }
//     internal class CreateTicketShortActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateTicketShortActivityCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateTicketShortActivityCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
//                 var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy!, request.SessionId!);
//                 if (systemSessionDetails != null)
//                 {
//                     var employeeDetail = applicationDbContext.MstSystemUser
//                         .AsQueryable().First(x => x.UserId == request.CreatedBy);
//
//                     var activityId = Guid.NewGuid().ToString();
//                     string callLogId = Guid.NewGuid().ToString();
//                     ActivityStatusManage activityStatusManage = new ActivityStatusManage();
//                     string activityStatusId =
//                         activityStatusManage.ActivityStatusCreateAccordingToActivityType(request.ActivityTypeId!);
//                     string contactPersonName;
//                     string? contactBookId = string.Empty;
//                     string? contactNo = string.Empty;
//                     var ticketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
//                         .Where(x => x.TicketId == request.TicketId).Select(s=> new{ s.ContactBookId,s.ContactNo}).FirstOrDefault();
//                     if (ticketDetail != null)
//                     {
//                         contactBookId = ticketDetail.ContactBookId;
//                         contactNo = ticketDetail.ContactNo;
//                     }
//                     var contactBookDetail = new List<ContactBookDetail>
//                     {
//                         new ContactBookDetail
//                         {
//                             ContactPerson = request.ContactId != null ? new CrmMstContactPersonUtility().GetContactPerson(request.ContactId, applicationDbContext) : null,
//                             OrganizationName = request.OrganizationId != null ? new CrmMstOrganizationUtility().GetOrganizationName(request.OrganizationId, applicationDbContext) : null
//                         }
//                     };
//                     if (string.IsNullOrEmpty(contactBookDetail[0].OrganizationName))
//                     {
//                         contactBookDetail = null;
//                         if (string.IsNullOrEmpty(request.ContactId) && !string.IsNullOrEmpty(contactBookId))
//                         {
//                             contactBookDetail = new CrmMstContactBookUtility().GetContactBookDetail(request.ContactId, applicationDbContext);
//                         }
//                     }
//                     string? s = contactBookDetail?[0].ContactPerson;
//                     // string ticketCurrentStatusId = "";
//                     CrmActivityEntity crmActivityEntity = new CrmActivityEntity
//                     {
//                         ActivityId = activityId,
//                         TicketId = request.TicketId,
//                         LastActivityTypeId = request.ActivityTypeId,
//                         LastActivityStatusId = activityStatusId,
//                         LastActivityById = request.CreatedBy,
//                         LastModifiedBy = request.CreatedBy,
//                         ContactBookId = contactBookId,
//                         ActivitySourceId = "WEB_APP",
//                         ActivityRemarks = request.ActivityRemarks,
//                         OrganizationId = request.OrganizationId,
//                         ContactPersonId = request.ContactId,
//                         ContactPersonName = contactBookDetail?[0].ContactPerson,
//                         OrganizationName = contactBookDetail?[0].OrganizationName,
//                         ActivityMainCategoryId = "SUPPORT",
//                         LastActivityDateTime = DateTime.Now,
//                         CreatedBy = request.CreatedBy,
//                         CreatedOn = DateTime.Now,
//                         SessionId = request.SessionId,
//                         ContactNo = request.MobileNoTo,
//                         CompanyCode = systemSessionDetails.CompanyCode,
//                         BranchCode = systemSessionDetails.BranchCode,
//                         LocationCode = systemSessionDetails.LocationCode,
//                         NodeCode = systemSessionDetails.NodeCode,
//                         FinancialYearId = systemSessionDetails.FinancialYearId,
//                         ContactPersonOther = request.ContactPersonOther,
//                         ChildOrganizationId=request.ChildOrganizationId,
//                     };
//                     await applicationDbContext.CrmActivity
//                         .InsertOneAsync(session, crmActivityEntity, cancellationToken: cancellationToken)
//                         .ConfigureAwait(false);
//
//                     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
//                     var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.OrganizationId, request.OrganizationId)
//                         .Set(x => x.ContactPersonId, request.ContactId);
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
//                         updateTicketActivity,
//                         cancellationToken: cancellationToken);
//
//                     var counterUpdateUtility = new SupportTicketCounterUpdateUtility();
//                     await counterUpdateUtility.UpdateCounterAccordingActivityType(applicationDbContext, request.TicketId, request.ActivityTypeId, session, cancellationToken);
//
//                     var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
//                     await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.TicketId,request.CreatedBy, "SELF_TRANSFER", "",request.CreatedBy, "NORMAL", activityStatusId,request.ActivityTypeId, "SELF_TRANSFER", "");
//
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.CreatedBy, "WORK_END",request.TicketId,activityStatusId, request.ActivityTypeId, activityStatusId,request.ActivityTypeId);
//
//                     var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                     await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.CreatedBy, "WORK_END",request.TicketId);
//
//                     var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
//                     await supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.CreatedBy, activityId, activityStatusId,request.ActivityTypeId, systemSessionDetails.SessionId, request.TicketId);
//
//                     await SendMessageRequest(applicationDbContext, request, contactBookId, activityStatusId, contactNo, session, cancellationToken);
//                     await session.CommitTransactionAsync(cancellationToken).ConfigureAwait(false);
//                     return new ApiResponse<string>(crmActivityEntity.ActivityId.ToString(),"Activity Saved",
//                         "Record Save successfully","SUCCESS");
//                 }
//                 else
//                 {
//                     return new ApiResponse<string>(request.SessionId,"SESSION",
//                         "Session is expire", "SESSION_EXPIRE");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 return new ApiResponse<string>(ex.Message,"Error", ex.Message,"ERROR");
//             }
//         }
//
//
//
//         private async Task SendMessageRequest(ICrMDbContext applicationDbContext, CreateTicketShortActivityCommand request, string? contactBookId, string activityStatusId, string? contactNo, IClientSessionHandle session, CancellationToken cancellationToken)
//         {
//             var messageRequestCommand = new MessageRequestCommand();
//             messageRequestCommand.CreateMessageRequest(applicationDbContext, contactBookId, request.TicketId, request.ActivityTypeId, activityStatusId, contactNo, "WHATSAPP", request.CreatedBy, session, cancellationToken);
//         }
//     }
// }
//


using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
using AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest;
using AvinyeCrm.Support.Application.Features.Utility.Other;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactBook;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.model;
using MediatR;
using MongoDB.Driver;
using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.ShortActivity;

public class CreateTicketShortActivityCommand : IRequest<ApiResponse<string>>
{
    public required string TicketId { get; set; }
    public string? OrganizationId { get; set; } = "";
    public string? ContactId { get; set; } = "";
    public required string? ChildOrganizationId { get; set; }
    public string? ContactPersonOther { get; set; }
    public string? ActivityTypeId { get; set; }
    public string? ActivityRemarks { get; set; }
    public string? MobileNoTo { get; set; }
    public DateTime? ReminderDateTime { get; set; }
    public byte? IsActive { get; set; } = 1;
    public byte? IsDeleted { get; set; } = 0;
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
    public string? Email { get; set; }
    public string? WorkLogUniqId { get; set; }
    internal class CreateTicketShortActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateTicketShortActivityCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(CreateTicketShortActivityCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_TICKET");
            session.StartTransaction();
            try
            {
                var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                    .CheckSystemSession(applicationDbContext, request.CreatedBy!, request.SessionId!);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session is expired", "SESSION_EXPIRE");
                }

                var employeeDetail = applicationDbContext.MstSystemUser
                    .AsQueryable().FirstOrDefault(x => x.UserId == request.CreatedBy);

                if (employeeDetail == null)
                {
                    return new ApiResponse<string>("Employee Not Found", "Error", "Employee detail not found", "ERROR");
                }

                var activityId = Guid.NewGuid().ToString();
                var activityStatusId = new ActivityStatusManage()
                    .ActivityStatusCreateAccordingToActivityType(request.ActivityTypeId!);

                var ticketDetail = applicationDbContext.CrmSupportTicket.AsQueryable()
                    .Where(x => x.TicketId == request.TicketId)
                    .Select(s => new { s.ContactBookId, s.ContactNo })
                    .FirstOrDefault();

                if (ticketDetail == null)
                {
                    return new ApiResponse<string>("Ticket Not Found", "Error", "Ticket detail not found", "ERROR");
                }

                var contactBookDetail = GetContactBookDetail(request, ticketDetail.ContactBookId);
                var crmActivityEntity = CreateCrmActivityEntity(request, systemSessionDetails, activityId, activityStatusId, ticketDetail, contactBookDetail);

                await applicationDbContext.CrmActivity.InsertOneAsync(session, crmActivityEntity, cancellationToken: cancellationToken).ConfigureAwait(false);

                await UpdateTicketDetail(request, session, cancellationToken);

                await new SupportTicketCounterUpdateUtility().UpdateCounterAccordingActivityType(applicationDbContext, request.TicketId, request.ActivityTypeId, session, cancellationToken);

                await ExecuteSupportTicketCommands(request, systemSessionDetails, activityId, activityStatusId, session, cancellationToken);

                await SendMessageRequest(applicationDbContext, request, ticketDetail.ContactBookId, activityStatusId, ticketDetail.ContactNo, session, cancellationToken);
                await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(applicationDbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,request.ActivityTypeId,activityStatusId,"SHORT_ACTIVITY",ticketDetail.ContactBookId,request.ContactId,request.OrganizationId,request.ChildOrganizationId,activityId);
                await session.CommitTransactionAsync(cancellationToken).ConfigureAwait(false);

                return new ApiResponse<string>(crmActivityEntity.ActivityId.ToString(), "Activity Saved", "Record saved successfully", "SUCCESS");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.InternalError);
                return new ApiResponse<string>(ex.Message, "Error", ex.Message, "ERROR");
            }
        }

        private List<ContactBookDetail>? GetContactBookDetail(CreateTicketShortActivityCommand request, string? contactBookId)
        {
            if (string.IsNullOrEmpty(request.OrganizationId) && string.IsNullOrEmpty(request.ContactId) && !string.IsNullOrEmpty(contactBookId))
            {
                return new CrmMstContactBookUtility().GetContactBookDetail(request.ContactId, applicationDbContext);
            }

            return new List<ContactBookDetail>
            {
                new ContactBookDetail
                {
                    ContactPerson = request.ContactId != null ? new CrmMstContactPersonUtility().GetContactPerson(request.ContactId, applicationDbContext) : null,
                    OrganizationName = request.OrganizationId != null ? new CrmMstOrganizationUtility().GetOrganizationName(request.OrganizationId, applicationDbContext) : null
                }
            };
        }

        private CrmActivityEntity CreateCrmActivityEntity(CreateTicketShortActivityCommand request, SystemSessionDetail systemSessionDetails, string activityId, string activityStatusId, dynamic ticketDetail, List<ContactBookDetail>? contactBookDetail)
        {
            return new CrmActivityEntity
            {
                ActivityId = activityId,
                TicketId = request.TicketId,
                LastActivityTypeId = request.ActivityTypeId,
                LastActivityStatusId = activityStatusId,
                LastActivityById = request.CreatedBy,
                LastModifiedBy = request.CreatedBy,
                ContactBookId = ticketDetail.ContactBookId,
                ActivitySourceId = "WEB_APP",
                ActivityRemarks = request.ActivityRemarks,
                OrganizationId = request.OrganizationId,
                ContactPersonId = request.ContactId,
                ContactPersonName = contactBookDetail?[0].ContactPerson,
                OrganizationName = contactBookDetail?[0].OrganizationName,
                ActivityMainCategoryId = "SUPPORT",
                LastActivityDateTime = DateTime.Now,
                CreatedBy = request.CreatedBy,
                CreatedOn = DateTime.Now,
                SessionId = request.SessionId,
                ContactNo = request.MobileNoTo,
                CompanyCode = systemSessionDetails.CompanyCode,
                BranchCode = systemSessionDetails.BranchCode,
                LocationCode = systemSessionDetails.LocationCode,
                NodeCode = systemSessionDetails.NodeCode,
                FinancialYearId = systemSessionDetails.FinancialYearId,
                ContactPersonOther = request.ContactPersonOther,
                ChildOrganizationId = request.ChildOrganizationId,
            };
        }

        private async Task UpdateTicketDetail(CreateTicketShortActivityCommand request, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
            var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
                .Set(x => x.OrganizationId, request.OrganizationId)
                .Set(x => x.ContactPersonId, request.ContactId);
            await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicketActivity, cancellationToken: cancellationToken);
        }

        private async Task ExecuteSupportTicketCommands(CreateTicketShortActivityCommand request, SystemSessionDetail systemSessionDetails, string activityId, string activityStatusId, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
            await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails, request.TicketId, request.CreatedBy, "SELF_TRANSFER", "", request.CreatedBy, "NORMAL", activityStatusId, request.ActivityTypeId, "SELF_TRANSFER", "SELF_TRANSFER");

            var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
            await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, "WORK_END", request.TicketId, activityStatusId, request.ActivityTypeId, activityStatusId, request.ActivityTypeId);

            var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
            await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, "WORK_END", request.TicketId);

            var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
            await supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, activityId, activityStatusId, request.ActivityTypeId, systemSessionDetails.SessionId, request.TicketId);
        }

        private async Task SendMessageRequest(ICrMDbContext applicationDbContext, CreateTicketShortActivityCommand request, string? contactBookId, string activityStatusId, string? contactNo, IClientSessionHandle session, CancellationToken cancellationToken)
         {
             var messageRequestCommand = new MessageRequestCommand();
             messageRequestCommand.CreateMessageRequest(applicationDbContext, contactBookId, request.TicketId, request.ActivityTypeId, activityStatusId, contactNo, "WHATSAPP", request.CreatedBy, session, cancellationToken);
         }
    }
}
