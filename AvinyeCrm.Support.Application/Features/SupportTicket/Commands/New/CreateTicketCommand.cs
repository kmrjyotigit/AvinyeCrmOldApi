//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonFunction;
// using AvinyeCrm.Support.Application.Features.Utility.Audit;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketMapping;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using Microsoft.EntityFrameworkCore;
// using MongoDB.Driver;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.New
// {
//     public class CreateNewTicketCommand : IRequest<ApiResponse<string>>
//     {
//         public required string ContactNo { get; set; }
//         public required string CreatedBy { get; set; }
//         public required string SessionId { get; set; }
//
//         internal class CreateNewTicketCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper, IHub sentryHub)
//             : IRequestHandler<CreateNewTicketCommand, ApiResponse<string>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IHub _sentryHub = sentryHub;
//             public async Task<ApiResponse<string>> Handle(CreateNewTicketCommand request, CancellationToken cancellationToken)
//             {
//                 var startSession = new DatabaseSession(applicationDbContext);
//                 var session =await startSession.StartDatabaseSession(cancellationToken);
//                 var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TRADE");
//                 CommonFUnction commonFUnction = new CommonFUnction();
//                 try
//                 {
//                     var systemSessionDetails = new SystemSettingsSessionCheckUtility()
//                         .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//                     string requestMobileNo = commonFUnction.GetNormalizedMobileNo(request.ContactNo);
//
//                     var contactStatus = await applicationDbContext.CrmMstContactBook
//                         .Find(x => x.CommunicationDetail == requestMobileNo)
//                         .FirstOrDefaultAsync(cancellationToken);
//                     string contactBookId = contactStatus?.ContactBookId ?? await CreateContactBook(requestMobileNo, session, cancellationToken,request.CreatedBy);
//
//                     var ticketStatus = await applicationDbContext.CrmSupportTicket
//                         .Find(x => x.ContactBookId == contactBookId && x.TicketStatus != 0)
//                         .FirstOrDefaultAsync(cancellationToken);
//                     string ticketId = ticketStatus?.TicketId ?? await CreateNewTicket(contactBookId, contactStatus, requestMobileNo, session, cancellationToken,request.CreatedBy,systemSessionDetails);
//                     if (ticketStatus != null)
//                     {
//                         return new ApiResponse<string>(ticketId,"SAVE","Ticket All ready exist","TICKET_FOUND");
//                     }
//
//                     SupportTicketAddActivityCommand  supportTicketAddActivityCommand=new SupportTicketAddActivityCommand();
//                     string activityId = string.Empty;
//                     activityId=  await supportTicketAddActivityCommand.CreateActivity(applicationDbContext,contactBookId,"CONTACT_ID",
//                         ticketId,"WORK_PENDING","NOT_ASSIGN","SYSTEM_WEB_APP",session,cancellationToken,systemSessionDetails);
//
//                     SupportTicketLastActivityUpdateCommand supportTicketLastActivityUpdateCommand =
//                         new SupportTicketLastActivityUpdateCommand();
//                      await  supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session,
//                         cancellationToken, systemSessionDetails,
//                         request.CreatedBy, activityId, "WORK_PENDING", "NOT_ASSIGN",
//                         systemSessionDetails.SessionId, ticketId);
//                      SupportTicketUserMappingCommand supportTicketUserMappingCommand =
//                          new SupportTicketUserMappingCommand();
//                      await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session,
//                          cancellationToken, systemSessionDetails,
//                          ticketId, request.CreatedBy, "SELF_TRANSFER", "", request.CreatedBy, "NORMAL", "WORK_PENDING",
//                          "NOT_ASSIGN", "SELF_TRANSFER", "");
//                      SupportTicketWorkLogCommand supportTicketWorkLog = new SupportTicketWorkLogCommand();
//                      await supportTicketWorkLog.TicketWorkLog(applicationDbContext, session, cancellationToken,
//                          systemSessionDetails,
//                          request.CreatedBy, "WORK_START", ticketId, "WORK_PENDING", "NOT_ASSIGN", "WORK_PENDING",
//                          "NOT_ASSIGN");
//                      SupportTicketWorkingStatusUpdateCommand supportTicketWorkingStatusUpdateCommand =
//                          new SupportTicketWorkingStatusUpdateCommand();
//                      supportTicketWorkingStatusUpdateCommand.TicketWorkLog(applicationDbContext, session,
//                          cancellationToken, systemSessionDetails,
//                          request.CreatedBy, "WORK_START", ticketId);
//
//                     await session.CommitTransactionAsync(cancellationToken);
//                     // SupportTicketUserMappingCommand supportTicketUserMappingCommand =
//                     //     new SupportTicketUserMappingCommand();
//                     // await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, ticketId,
//                     //    request.CreatedBy, "SYSTEM", "Self Transfer",
//                     //     request.CreatedBy, "NOTHING", session,cancellationToken,"","WORK_START","NOT_ASSIGN");
//                     //
//                     // SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand =
//                     //     new SupportTicketWorkLogUtilityCommand();
//                     // await supportTicketWorkLogUtilityCommand.TicketWorkLog(applicationDbContext, request.CreatedBy,
//                     //     "TICKET", ticketId, "WORK_START",
//                     //     "WORK_START", "NOT_ASSIGN","WORK_PENDING", session,
//                     //     cancellationToken,systemSessionDetails);
//                     // await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ticketId,"SAVE","Ticket created successfully","SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ex.Message, "Error",ex.Message,"ERROR");
//                 }
//             }
//
//             private async Task<string> CreateContactBook(string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
//             {
//                 var contactBookId = Guid.NewGuid().ToString();
//                 var contactBookEntity = new CrmMstContactBookEntity
//                 {
//                     ContactBookId = contactBookId,
//                     CommunicationDetail = mobileNo,
//                     CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
//                     CreatedBy = createdBy,
//                     CreatedOn = DateTime.Now
//                 };
//                 await applicationDbContext.CrmMstContactBook.InsertOneAsync(session, contactBookEntity, cancellationToken: cancellationToken);
//                 return contactBookId;
//             }
//
//             private async Task<string> CreateNewTicket(string contactBookId, CrmMstContactBookEntity contactStatus, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy,SystemSessionDetail systemSessionDetails)
//             {
//                 var ticketPrefix = await applicationDbContext.CrmSupportPrefix
//                     .Find(_ => true)
//                     .FirstOrDefaultAsync(cancellationToken);
//                 string ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
//                 await applicationDbContext.CrmSupportPrefix.UpdateOneAsync(session,
//                     Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-"),
//                     Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1),
//                     new UpdateOptions(),
//                     cancellationToken);
//                 var ticketId = Guid.NewGuid().ToString();
//                 var ticket = new CrmSupportTicketEntity
//                 {
//                     TicketId = ticketId,
//                     UserTicketCode = ticketNo,
//                     TicketCreateDate = DateTime.Now,
//                     TicketCreateById = createdBy,
//                     LastActivityStatusId = "WORK_PENDING",
//                     LastActivityTypeId = "NOT_ASSIGN",
//                     LastActivityDateTime = DateTime.Now,
//                     LastActivityById = createdBy,
//                     ContactBookId = contactBookId,
//                     OrganizationId = contactStatus?.OrganizationId,
//                     ContactPersonId = contactStatus?.ContactPersonId,
//                     OrganizationName = contactStatus?.OrganizationName,
//                     ContactPersonName = contactStatus?.ContactPersonName,
//                     ContactNo = mobileNo,
//                     CreatedBy = createdBy,
//                     CreatedOn = DateTime.Now,
//                     TicketCreateSource = "WEBAPP_EXECUTIVE",
//                     CompanyCode = systemSessionDetails.CompanyCode,
//                     LocationCode = systemSessionDetails.LocationCode,
//                     BranchCode = systemSessionDetails.BranchCode,
//                     NodeCode = systemSessionDetails.NodeCode,
//                     SessionId = systemSessionDetails.SessionId,
//                     LastActivitySessionId = systemSessionDetails.SessionId,
//                     FinancialYearId = systemSessionDetails.FinancialYearId,
//                     TicketOwner = null,
//                     TicketTransferReferenceId = null,
//
//                 };
//                 await applicationDbContext.CrmSupportTicket.InsertOneAsync(session, ticket, cancellationToken: cancellationToken);
//                 return ticketId;
//             }
//             // private async Task UpdateExistingTicket(string ticketId, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
//             // {
//             //     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,
//             //         Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId),
//             //         Builders<CrmSupportTicketEntity>.Update
//             //             .Set(x => x.LastActivityById, createdBy)
//             //             .Set(x => x.LastActivityStatusId, "WORK_PENDING")
//             //             .Set(x => x.LastActivityTypeId, "NOT_ASSIGN")
//             //             .Set(x => x.LastActivityDateTime, DateTime.Now),
//             //         new UpdateOptions(),
//             //         cancellationToken);
//             // }
//             // private async Task<string> CreateActivity(string ticketId, string contactBookId, CrmMstContactBookEntity contactStatus, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
//             // {
//             //     var activityId = Guid.NewGuid().ToString();
//             //     var activity = new CrmActivityEntity
//             //     {
//             //         ActivityId = activityId,
//             //         TicketId = ticketId,
//             //         LastActivityStatusId = "WORK_PENDING",
//             //         LastActivityTypeId = "NOT_ASSIGN",
//             //         ContactBookId = contactBookId,
//             //         OrganizationId = contactStatus?.OrganizationId,
//             //         ContactPersonId = contactStatus?.ContactPersonId,
//             //         OrganizationName = contactStatus?.OrganizationName,
//             //         ContactPersonName = contactStatus?.ContactPersonName,
//             //         ContactNo = mobileNo,
//             //         ActivitySourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
//             //         LastActivityDateTime = DateTime.Now,
//             //         CreatedBy = createdBy,
//             //         CreatedOn = DateTime.Now,
//             //         ChildOrganizationId = null,
//             //     };
//             //     await applicationDbContext.CrmActivity.InsertOneAsync(session, activity, cancellationToken: cancellationToken);
//             //     return activityId;
//             // }
//             // private async Task CreateCommunication(string activityId, string ticketId, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
//             // {
//             //     var communication = new CrmCommunicationEntity
//             //     {
//             //         CommunicationId = Guid.NewGuid()
//             //             .ToString(),
//             //         ActivityId = activityId,
//             //         TicketId = ticketId,
//             //         // CommunicationSourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
//             //         // CommunicationDateTime = DateTime.Now,
//             //         // CommunicationDetail = mobileNo,
//             //         CreatedBy = createdBy,
//             //         CreatedOn = DateTime.Now,
//             //         CommunicationCategory = null,
//             //         MobileEmailTo = null,
//             //         MobileEmailFrom = null,
//             //         CommunicationTime = default,
//             //         ContactPersonTo = null,
//             //         ContactPersonFrom = null,
//             //         CommunicationType = null,
//             //         CommunicationStatus = null,
//             //     };
//             //     await applicationDbContext.CrmCommunication.InsertOneAsync(session, communication, cancellationToken: cancellationToken);
//             // }
//         }
//     }
// }
//
//

//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonFunction;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
// using SupportTicketUserMappingCommand = AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands.SupportTicketUserMappingCommand;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.New
// {
//     public class CreateNewTicketCommand : IRequest<ApiResponse<string>>
//     {
//         public required string ContactNo { get; set; }
//         public required string CreatedBy { get; set; }
//         public required string SessionId { get; set; }
//         public required string ValidationStatus { get; set; }
//         public string? OldTicketId { get; set; }
//
//         internal class CreateNewTicketCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper, IHub sentryHub)
//             : IRequestHandler<CreateNewTicketCommand, ApiResponse<string>>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<ApiResponse<string>> Handle(CreateNewTicketCommand request, CancellationToken cancellationToken)
//             {
//                 var startSession = new DatabaseSession(applicationDbContext);
//                 var session = await startSession.StartDatabaseSession(cancellationToken);
//                 var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_TICKET");
//                 var commonFunction = new CommonFUnction();
//                 try
//                 {
//                     var systemSessionDetails = new SystemSettingsSessionCheckUtility()
//                         .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//                     string requestMobileNo = commonFunction.GetNormalizedMobileNo(request.ContactNo);
//
//                     var contactStatus = await applicationDbContext.CrmMstContactBook
//                         .Find(x => x.CommunicationDetail == requestMobileNo)
//                         .FirstOrDefaultAsync(cancellationToken);
//                     string contactBookId = contactStatus?.ContactBookId ?? await CreateContactBook(requestMobileNo, session, cancellationToken, request.CreatedBy);
//                     var ticketStatus = applicationDbContext.CrmSupportTicket.AsQueryable()
//                         .Where(x => x.ContactBookId == contactStatus.ContactBookId)
//                         .FirstOrDefault(x => x.LastActivityStatusId != "TICKET_CLOSE" && x.LastActivityStatusId != "TICKET_SOLVED");
//
//                     if (request.ValidationStatus == "VALIDATE")
//                     {
//                         if (ticketStatus != null)
//                         {
//                             return new ApiResponse<string>(ticketStatus.TicketId, "SAVE", "Ticket Already Exists", "TICKET_FOUND");
//                         }
//                     }
//
//
//
//                     var ticketId = await CreateNewTicket(contactBookId, contactStatus, requestMobileNo, session, cancellationToken, request.CreatedBy, systemSessionDetails);
//
//                     await HandleSupportTicketActivities(contactBookId, ticketId, session, cancellationToken, systemSessionDetails, request.CreatedBy);
//
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ticketId, "SAVE", "Ticket Created Successfully", "SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     childSpan?.Finish(SpanStatus.InternalError);
//                     return new ApiResponse<string>(ex.Message, "Error", ex.Message, "ERROR");
//                 }
//             }
//
//             private async Task<string> CreateContactBook(string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken, string createdBy)
//             {
//                 var contactBookId = Guid.NewGuid().ToString();
//                 var contactBookEntity = new CrmMstContactBookEntity
//                 {
//                     ContactBookId = contactBookId,
//                     CommunicationDetail = mobileNo,
//                     CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
//                     CreatedBy = createdBy,
//                     CreatedOn = DateTime.Now
//                 };
//                 await applicationDbContext.CrmMstContactBook.InsertOneAsync(session, contactBookEntity, cancellationToken: cancellationToken);
//                 return contactBookId;
//             }
//
//             private async Task<string> CreateNewTicket(string contactBookId, CrmMstContactBookEntity contactStatus, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken, string createdBy, SystemSessionDetail systemSessionDetails)
//             {
//                 var ticketPrefix = await applicationDbContext.CrmSupportPrefix
//                     .Find(_ => true)
//                     .FirstOrDefaultAsync(cancellationToken);
//                 string ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
//                 await applicationDbContext.CrmSupportPrefix.UpdateOneAsync(session,
//                     Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-"),
//                     Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1),
//                     new UpdateOptions(),
//                     cancellationToken);
//                 var ticketId = Guid.NewGuid().ToString();
//                 var ticket = new CrmSupportTicketEntity
//                 {
//                     TicketId = ticketId,
//                     UserTicketCode = ticketNo,
//                     TicketCreateDate = DateTime.Now,
//                     TicketCreateById = createdBy,
//                     LastActivityStatusId = "WORK_PENDING",
//                     LastActivityTypeId = "NOT_ASSIGN",
//                     LastActivityDateTime = DateTime.Now,
//                     LastActivityById = createdBy,
//                     ContactBookId = contactBookId,
//                     OrganizationId = contactStatus?.OrganizationId,
//                     ContactPersonId = contactStatus?.ContactPersonId,
//                     OrganizationName = contactStatus?.OrganizationName,
//                     ContactPersonName = contactStatus?.ContactPersonName,
//                     ContactNo = mobileNo,
//                     CreatedBy = createdBy,
//                     CreatedOn = DateTime.Now,
//                     TicketCreateSource = "WEBAPP_EXECUTIVE",
//                     CompanyCode = systemSessionDetails.CompanyCode,
//                     LocationCode = systemSessionDetails.LocationCode,
//                     BranchCode = systemSessionDetails.BranchCode,
//                     NodeCode = systemSessionDetails.NodeCode,
//                     SessionId = systemSessionDetails.SessionId,
//                     LastActivitySessionId = systemSessionDetails.SessionId,
//                     FinancialYearId = systemSessionDetails.FinancialYearId,
//                     TicketOwner = null,
//                     TicketTransferReferenceId = null,
//                 };
//                 await applicationDbContext.CrmSupportTicket.InsertOneAsync(session, ticket, cancellationToken: cancellationToken);
//                 return ticketId;
//             }
//
//             private async Task HandleSupportTicketActivities(string contactBookId, string ticketId, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails, string createdBy)
//             {
//                 var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//                 var activityId = await supportTicketAddActivityCommand.CreateActivity(applicationDbContext, contactBookId, "CONTACT_ID",
//                     ticketId, "WORK_PENDING", "NOT_ASSIGN", "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails);
//
//                 var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
//                 await supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                     createdBy, activityId, "WORK_PENDING", "NOT_ASSIGN", systemSessionDetails.SessionId, ticketId);
//
//                 var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
//                 await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                     ticketId, createdBy, "SELF_TRANSFER", "", createdBy, "NORMAL", "WORK_PENDING", "NOT_ASSIGN", "SELF_TRANSFER", "SELF_TRANSFER");
//
//                 var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                 await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                     createdBy, "WORK_START", ticketId, "WORK_PENDING", "NOT_ASSIGN", "WORK_PENDING", "NOT_ASSIGN");
//
//                 var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                 await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                     createdBy, "WORK_START", ticketId);
//             }
//         }
//     }
// }


using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonFunction;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Utilities;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;


namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.New
{
    public class CreateNewTicketCommand : IRequest<ApiResponse<string>>
    {
        public required string ContactNo { get; set; }
        public required string CreatedBy { get; set; }
        public required string SessionId { get; set; }
        public required string ValidationStatus { get; set; }
        public string? OldTicketId { get; set; }

        internal class CreateNewTicketCommandHandler : IRequestHandler<CreateNewTicketCommand, ApiResponse<string>>
        {
            private readonly ICrMDbContext _applicationDbContext;
            private readonly IMapper _mapper;
            private readonly IHub _sentryHub;
            private string _mobileNo = string.Empty;

            public CreateNewTicketCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper, IHub sentryHub)
            {
                _applicationDbContext = applicationDbContext;
                _mapper = mapper;
                _sentryHub = sentryHub;
            }

            public async Task<ApiResponse<string>> Handle(CreateNewTicketCommand request,
                CancellationToken cancellationToken)
            {
                using var session =
                    await new DatabaseSession(_applicationDbContext).StartDatabaseSession(cancellationToken);
                var childSpan = _sentryHub.GetSpan()?.StartChild("CREATE_TICKET");
                var commonFunction = new CommonFUnction();
                StringUtilities stringUtilities = new StringUtilities();
                try
                {
                    _mobileNo = stringUtilities.ReplaceAllWhiteSpace(request.ContactNo);

                    var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                         .CheckSystemSession(_applicationDbContext, request.CreatedBy, request.SessionId);
                     if (systemSessionDetails == null)
                     {
                         return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                     }

                    var requestMobileNo = commonFunction.GetNormalizedMobileNo(_mobileNo);

                    var contactStatus = await _applicationDbContext.CrmMstContactBook
                        .Find(x => x.CommunicationDetail == requestMobileNo)
                        .FirstOrDefaultAsync(cancellationToken);

                    var contactBookId = contactStatus?.ContactBookId
                                        ?? await CreateContactBookAsync(requestMobileNo, session, request.CreatedBy,
                                            cancellationToken);

                    // var existingTicket = await _applicationDbContext.CrmSupportTicket
                    //     .AsQueryable()
                    //     .Where(x => x.ContactBookId == contactBookId)
                    //     .FirstOrDefaultAsync(
                    //         x => x.LastActivityStatusId != "TICKET_CLOSE" && x.LastActivityStatusId != "TICKET_SOLVED",
                    //         cancellationToken);
                    var existingTicket = await _applicationDbContext.CrmSupportTicket
                        .Find(x => x.ContactBookId == contactBookId && x.LastActivityStatusId != "TICKET_CLOSE"  && x.LastActivityStatusId != "TICKET_SOLVED")
                        .FirstOrDefaultAsync(cancellationToken);


                    // var existingTicket = _applicationDbContext.CrmSupportTicket
                    //     .Where(x => x.ContactBookId == contactBookId
                    //                 && x.LastActivityStatusId != "TICKET_CLOSE"
                    //                 && x.LastActivityStatusId != "TICKET_SOLVED")
                    //     .FirstOrDefault();

                    if (request.ValidationStatus == "VALIDATE" && existingTicket != null)
                    {
                        return new ApiResponse<string>(existingTicket.TicketId, "SAVE", "Ticket Already Exists",
                            "TICKET_FOUND");
                    }

                    var ticketId = await CreateNewTicketAsync(contactBookId, contactStatus, requestMobileNo, session,
                        request.CreatedBy, systemSessionDetails, cancellationToken);
                    await HandleSupportTicketActivitiesAsync(contactBookId, ticketId, session, request.CreatedBy,
                        systemSessionDetails, cancellationToken);

                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(ticketId, "SAVE", "Ticket Created Successfully", "SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    childSpan?.Finish(SpanStatus.InternalError);
                    return new ApiResponse<string>(ex.Message, "Error", ex.Message, "ERROR");
                }
            }

            private async Task<string> CreateContactBookAsync(string mobileNo, IClientSessionHandle session,
                string createdBy, CancellationToken cancellationToken)
            {
                var contactBookId = Guid.NewGuid().ToString();
                StringUtilities stringUtilities = new StringUtilities();
                var contactBookEntity = new CrmMstContactBookEntity
                {
                    ContactBookId = contactBookId,
                    CommunicationDetail = stringUtilities.ReplaceAllWhiteSpace(mobileNo),
                    CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now
                };
                await _applicationDbContext.CrmMstContactBook.InsertOneAsync(session, contactBookEntity,
                    cancellationToken: cancellationToken);
                return contactBookId;
            }

            private async Task<string> CreateNewTicketAsync(string contactBookId, CrmMstContactBookEntity contactStatus,
                string mobileNo, IClientSessionHandle session, string createdBy,
                SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
            {
                StringUtilities stringUtilities = new StringUtilities();
                var ticketPrefix = await _applicationDbContext.CrmSupportPrefix
                    .Find(_ => true)
                    .FirstOrDefaultAsync(cancellationToken);

                string ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
                await _applicationDbContext.CrmSupportPrefix.UpdateOneAsync(session,
                    Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-"),
                    Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1),
                    new UpdateOptions(), cancellationToken);

                var ticketId = Guid.NewGuid().ToString();
                var ticket = new CrmSupportTicketEntity
                {
                    TicketId = ticketId,
                    UserTicketCode = ticketNo,
                    TicketCreateDate = DateTime.Now,
                    TicketCreateById = createdBy,
                    LastActivitySystemStatusId = "WORK_PENDING",
                    LastActivityTypeId = "NOT_ASSIGN",
                    LastActivityStatusId = "WORK_PENDING",
                    LastActivitySystemTypeId = "NOT_ASSIGN",
                    LastActivityDateTime = DateTime.Now,
                    LastActivityById = createdBy,
                    ContactBookId = contactBookId,
                    OrganizationId = contactStatus?.OrganizationId,
                    ContactPersonId = contactStatus?.ContactPersonId,
                    OrganizationName = contactStatus?.OrganizationName,
                    ContactPersonName = contactStatus?.ContactPersonName,
                    ContactNo = stringUtilities.ReplaceAllWhiteSpace(mobileNo),
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now,
                    TicketCreateSource = "WEBAPP_EXECUTIVE",
                    CompanyCode = systemSessionDetails.CompanyCode,
                    LocationCode = systemSessionDetails.LocationCode,
                    BranchCode = systemSessionDetails.BranchCode,
                    NodeCode = systemSessionDetails.NodeCode,
                    SessionId = systemSessionDetails.SessionId,
                    LastActivitySessionId = systemSessionDetails.SessionId,
                    FinancialYearId = systemSessionDetails.FinancialYearId,
                    TicketOwner = null,
                    TicketTransferReferenceId = null,
                    IndexDateTime = DateTime.Now,
                };

                await _applicationDbContext.CrmSupportTicket.InsertOneAsync(session, ticket,
                    cancellationToken: cancellationToken);
                return ticketId;
            }

            private async Task HandleSupportTicketActivitiesAsync(string contactBookId, string ticketId,
                IClientSessionHandle session, string createdBy, SystemSessionDetail systemSessionDetails,
                CancellationToken cancellationToken)
            {
                var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
                var activityId = await supportTicketAddActivityCommand.CreateActivity(_applicationDbContext,
                    contactBookId, "CONTACT_ID",
                    ticketId, "WORK_PENDING", "NOT_ASSIGN", "SYSTEM_WEB_APP", session, cancellationToken,
                    systemSessionDetails);

                var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
                await supportTicketLastActivityUpdateCommand.TicketLastActivity(_applicationDbContext, session,
                    cancellationToken, systemSessionDetails,
                    createdBy, activityId, "WORK_PENDING", "NOT_ASSIGN", systemSessionDetails.SessionId, ticketId);

                var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
                await supportTicketUserMappingCommand.CreateTicketMapping(_applicationDbContext, session,
                    cancellationToken, systemSessionDetails,
                    ticketId, createdBy, "SELF_TRANSFER", "", createdBy, "NORMAL", "WORK_PENDING", "NOT_ASSIGN",
                    "SELF_TRANSFER", "SELF_TRANSFER");

                var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
                await supportTicketWorkLogCommand.TicketWorkLog(_applicationDbContext, session, cancellationToken,
                    systemSessionDetails,
                    createdBy, "WORK_START", ticketId, "WORK_PENDING", "NOT_ASSIGN", "WORK_PENDING", "NOT_ASSIGN");

                var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
                await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(_applicationDbContext, session,
                    cancellationToken, systemSessionDetails,
                    createdBy, "WORK_START", ticketId);
            }
        }
    }
}
