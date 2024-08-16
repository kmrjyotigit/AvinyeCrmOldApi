using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Support.ServiceAndSale.Software.NewTicket.Commands
{
    public class CreateNewTicketCommand : IRequest<ApiResponse<string>>
    {
        public required string ContactNo { get; set; }
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }
        internal class CreateNewTicketCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper, IHub sentryHub)
            : IRequestHandler<CreateNewTicketCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IHub _sentryHub = sentryHub;
            public async Task<ApiResponse<string>> Handle(CreateNewTicketCommand request, CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session =await startSession.StartDatabaseSession(cancellationToken);
                var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TRADE");
                var auditService = new AuditService(applicationDbContext,session);
                try
                {
                    var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                        .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }
                    string requestMobileNo = GetNormalizedMobileNo(request.ContactNo);
                    var contactStatus = await applicationDbContext.CrmMstContactBook
                        .Find(x => x.CommunicationDetail == requestMobileNo)
                        .FirstOrDefaultAsync(cancellationToken);
                    string contactBookId = contactStatus?.ContactBookId ?? await CreateContactBook(requestMobileNo, session, cancellationToken,request.CreatedBy);
                    var ticketStatus = await applicationDbContext.CrmSupportTicket
                        .Find(x => x.ContactBookId == contactBookId && x.TicketStatus != 0)
                        .FirstOrDefaultAsync(cancellationToken);
                    string ticketId = ticketStatus?.TicketId ?? await CreateNewTicket(contactBookId, contactStatus, requestMobileNo, session, cancellationToken,request.CreatedBy,systemSessionDetails);
                    if (ticketStatus != null)
                    {
                        return new ApiResponse<string>(ticketId,"SAVE","Ticket All ready exist","TICKET_FOUND");
                       // await UpdateExistingTicket(ticketId, session, cancellationToken,request.CreatedBy);
                    }
                    var activityId = await CreateActivity(ticketId, contactBookId, contactStatus, requestMobileNo, session, cancellationToken,request.CreatedBy);
                    await CreateCommunication(activityId, ticketId, requestMobileNo, session, cancellationToken,request.CreatedBy);
                    await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,
                        Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId),
                        Builders<CrmSupportTicketEntity>.Update.Set(x => x.LastActivityReferenceId, activityId),
                        new UpdateOptions(),
                        cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(ticketId,"SAVE","Ticket created successfully","SUCCESS");
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(ex.Message, "Error",ex.Message,"ERROR");
                }
            }
            private string GetNormalizedMobileNo(string mobileNo)
            {
                return mobileNo.Length switch
                {
                    12 => mobileNo.Substring(2, 10),
                    13 => mobileNo.Substring(3, 10),
                    _ => mobileNo,
                };
            }
            private async Task<string> CreateContactBook(string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
            {
                var contactBookId = Guid.NewGuid().ToString();
                var contactBookEntity = new CrmMstContactBookEntity
                {
                    ContactBookId = contactBookId,
                    CommunicationDetail = mobileNo,
                    CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now
                };
                await applicationDbContext.CrmMstContactBook.InsertOneAsync(session, contactBookEntity, cancellationToken: cancellationToken);
                return contactBookId;
            }

            private async Task<string> CreateNewTicket(string contactBookId, CrmMstContactBookEntity contactStatus, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy,SystemSessionDetail systemSessionDetails)
            {
                var ticketPrefix = await applicationDbContext.CrmSupportPrefix
                    .Find(_ => true)
                    .FirstOrDefaultAsync(cancellationToken);
                string ticketNo = ticketPrefix.TicketPrefix + (ticketPrefix.TicketNo + 1);
                await applicationDbContext.CrmSupportPrefix.UpdateOneAsync(session,
                    Builders<CrmSupportPrefixEntity>.Filter.Eq(x => x.TicketPrefix, "XST-"),
                    Builders<CrmSupportPrefixEntity>.Update.Set(x => x.TicketNo, ticketPrefix.TicketNo + 1),
                    new UpdateOptions(),
                    cancellationToken);
                var ticketId = Guid.NewGuid().ToString();
                var ticket = new CrmSupportTicketEntity
                {
                    TicketId = ticketId,
                    UserTicketCode = ticketNo,
                    TicketCreateDate = DateTime.Now,
                    TicketCreateById = createdBy,
                    LastActivityStatusId = "WORK_PENDING",
                    LastActivityTypeId = "NOT_ASSIGN",
                    LastActivityDateTime = DateTime.Now,
                    LastActivityById = createdBy,
                    ContactBookId = contactBookId,
                    OrganizationId = contactStatus?.OrganizationId,
                    ContactPersonId = contactStatus?.ContactPersonId,
                    OrganizationName = contactStatus?.OrganizationName,
                    ContactPersonName = contactStatus?.ContactPersonName,
                    ContactNo = mobileNo,
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now,
                    TicketCreateSource="WEBAPP_EXECUTIVE",
                    CompanyCode = systemSessionDetails.CompanyCode,
                    LocationCode = systemSessionDetails.LocationCode,
                    BranchCode = systemSessionDetails.BranchCode,
                    NodeCode = systemSessionDetails.NodeCode,
                    SessionId = systemSessionDetails.SessionId,
                    LastActivitySessionId = systemSessionDetails.SessionId,
                    FinancialYearId = systemSessionDetails.FinancialYearId
                };
                await applicationDbContext.CrmSupportTicket.InsertOneAsync(session, ticket, cancellationToken: cancellationToken);
                return ticketId;
            }
            private async Task UpdateExistingTicket(string ticketId, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
            {
                await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session,
                    Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId),
                    Builders<CrmSupportTicketEntity>.Update
                        .Set(x => x.LastActivityById, createdBy)
                        .Set(x => x.LastActivityStatusId, "WORK_PENDING")
                        .Set(x => x.LastActivityTypeId, "NOT_ASSIGN")
                        .Set(x => x.LastActivityDateTime, DateTime.Now),
                    new UpdateOptions(),
                    cancellationToken);
            }
            private async Task<string> CreateActivity(string ticketId, string contactBookId, CrmMstContactBookEntity contactStatus, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
            {
                var activityId = Guid.NewGuid().ToString();
                var activity = new CrmActivityEntity
                {
                    ActivityId = activityId,
                    TicketId = ticketId,
                    LastActivityStatusId = "WORK_PENDING",
                    LastActivityTypeId = "NOT_ASSIGN",
                    ContactBookId = contactBookId,
                    OrganizationId = contactStatus?.OrganizationId,
                    ContactPersonId = contactStatus?.ContactPersonId,
                    OrganizationName = contactStatus?.OrganizationName,
                    ContactPersonName = contactStatus?.ContactPersonName,
                    ContactNo = mobileNo,
                    ActivitySourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
                    LastActivityDateTime = DateTime.Now,
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now,
                    ChildOrganizationId = null,
                };
                await applicationDbContext.CrmActivity.InsertOneAsync(session, activity, cancellationToken: cancellationToken);
                return activityId;
            }
            private async Task CreateCommunication(string activityId, string ticketId, string mobileNo, IClientSessionHandle session, CancellationToken cancellationToken,string createdBy)
            {
                var communication = new CrmCommunicationEntity
                {
                    CommunicationId = Guid.NewGuid()
                        .ToString(),
                    ActivityId = activityId,
                    TicketId = ticketId,
                    // CommunicationSourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
                    // CommunicationDateTime = DateTime.Now,
                    // CommunicationDetail = mobileNo,
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.Now,
                    CommunicationCategory = null,
                    MobileEmailTo = null,
                    MobileEmailFrom = null,
                    CommunicationTime = default,
                    ContactPersonTo = null,
                    ContactPersonFrom = null,
                    CommunicationType = null,
                    CommunicationStatus = null,
                };
                await applicationDbContext.CrmCommunication.InsertOneAsync(session, communication, cancellationToken: cancellationToken);
            }
        }
    }
}


