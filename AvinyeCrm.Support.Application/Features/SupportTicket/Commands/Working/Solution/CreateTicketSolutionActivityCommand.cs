// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.Other;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Working.Solution;
//
// public class CreateTicketSolutionActivityCommand :IRequest<ApiResponse<string>>
// {
//     public required string ?TicketIssueId { get; set; }
//     public  required string? TicketId  { get; set; }
//     public required string? ContactId { get; set; }
//     public string?KnowledgeBaseCategoryId { get; set; }
//     public string?KnowledgeBaseCategory { get; set; }
//     public string?KnowledgeBaseId { get; set; }
//     public string?KnowledgeBase { get; set; }
//     public string?SolutionProvideId { get; set; }
//     public string?SolutionProvide { get; set; }
//     public string?IsChargeable { get; set; }
//     public decimal?Amount { get; set; }
//     public string?SelfDiagnosticStatus { get; set; }
//     public string?SelfDiagnosticReferenceId { get; set; }
//     public string?TicketSolutionCreateBy { get; set; }
//     public string?ActivityTypeId { get; set; }
//     public string?ContactBookId { get; set; }
//     public byte? IsActive { get; set; } = 1;
//     public string? CreatedBy { get; set; }
//     public string?SessionId { get; set; }
//     public string?ContactPersonOther { get; set; }
//
//     internal class CreateTicketSolutionActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateTicketSolutionActivityCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateTicketSolutionActivityCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
//                 SystemSessionDetail systemSessionDetails = new SystemSessionDetail();
//                 systemSessionDetails =
//                     systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                 if (systemSessionDetails != null)
//                 {
//                     var contactTo = applicationDbContext.CrmMstContact.AsQueryable()
//                         .Where(x => x.ContactId == request.ContactId)
//                         .Select(x => x.FirstName).FirstOrDefault();
//                     var organizationId = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
//                         .Where(x => x.TicketIssueId == request.TicketIssueId)
//                         .Select(x => x.OrganizationId).FirstOrDefault();
//                     var childOrganizationId = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
//                         .Where(x => x.TicketIssueId == request.TicketIssueId)
//                         .Select(x => x.ChildOrganizationId).FirstOrDefault();
//                     var activityId = Guid.NewGuid().ToString();
//                     CrmSupportTicketSolutionEntity crmSupportTicketSolutionEntity = new CrmSupportTicketSolutionEntity
//                     {
//                         TicketId = request.TicketId,
//                         ActivityId = activityId,
//                         ContactId = request.ContactId,
//                         KnowledgeBaseCategoryId = request.KnowledgeBaseCategoryId,
//                         KnowledgeBaseCategory = request.KnowledgeBaseCategory,
//                         KnowledgeBaseId = request.KnowledgeBaseId,
//                         KnowledgeBase = request.KnowledgeBase,
//                         SolutionProvideId = request.SolutionProvideId,
//                         SolutionProvide = request.SolutionProvide,
//                         IsChargeable = request.IsChargeable,
//                         Amount = request.Amount,
//                         SelfDiagnosticStatus = request.SelfDiagnosticStatus,
//                         SelfDiagnosticReferenceId = request.SelfDiagnosticReferenceId,
//                         TicketSolutionCreateDate = DateTime.Now,
//                         TicketSolutionCreateBy = request.TicketSolutionCreateBy,
//                         LastActivityById = request.ActivityTypeId,
//                         TicketIssueId = request.TicketIssueId,
//                         IsActive = request.IsActive,
//                         CreatedBy = request.CreatedBy,
//                         CreatedOn = DateTime.Now,
//                         CompanyCode = systemSessionDetails.CompanyCode,
//                         LocationCode = systemSessionDetails.LocationCode,
//                         BranchCode = systemSessionDetails.BranchCode,
//                         NodeCode = systemSessionDetails.NodeCode,
//                         FinancialYearId = systemSessionDetails.FinancialYearId,
//                         SessionId = request.SessionId,
//                         TicketSolutionId = Guid.NewGuid()
//                             .ToString(),
//                         ContactPersonOther = request.ContactPersonOther,
//                         TicketCreateSource = "WEBAPP_SYSTEM"
//                     };
//                     await applicationDbContext.CrmSupportTicketSolution.InsertOneAsync(session,
//                         crmSupportTicketSolutionEntity, cancellationToken: cancellationToken).ConfigureAwait(false);
//                     string communicationId = Guid.NewGuid().ToString();
//                     CrmCommunicationEntity crmCommunicationEntity = new CrmCommunicationEntity
//                     {
//                         CommunicationId = communicationId,
//                         CommunicationCategory = "",
//                         ActivityId = activityId,
//                         TicketId = request.TicketId,
//                         MobileEmailTo = "",
//                         MobileEmailFrom = "",
//                         CommunicationTime = DateTime.Now,
//                         ContactPersonTo = "",
//                         ContactPersonFrom = "",
//                         CommunicationType = "Call",
//                         CommunicationStatus = "null"
//                     };
//                     await applicationDbContext.CrmCommunication
//                         .InsertOneAsync(session, crmCommunicationEntity, cancellationToken: cancellationToken)
//                         .ConfigureAwait(false);
//                     ActivityStatusManage activityStatusManage = new ActivityStatusManage();
//                     string activityStatusId =
//                         activityStatusManage.ActivityStatusCreateAccordingToActivityType(request.ActivityTypeId);
//                     var filterWorkIssue =
//                         Builders<CrmSupportTicketIssueEntity>.Filter.Eq(x => x.TicketIssueId, request.TicketIssueId);
//                     var updateFilterIssue = Builders<CrmSupportTicketIssueEntity>.Update
//                         .Set(x => x.ContactId, request.ContactId)
//                         .Set(x => x.KnowledgeBaseCategoryId, request.KnowledgeBaseCategoryId)
//                         .Set(x => x.KnowledgeBase, request.KnowledgeBaseCategory)
//                         .Set(x => x.KnowledgeBaseId, request.KnowledgeBaseId)
//                         .Set(x => x.KnowledgeBase, request.KnowledgeBase)
//                         .Set(x => x.SolutionProvideId, request.SolutionProvideId)
//                         .Set(x => x.SolutionProvide, request.SolutionProvide)
//                         .Set(x => x.IsChargeable, request.IsChargeable)
//                         .Set(x => x.Amount, request.Amount)
//                         .Set(x => x.LastActivityTypeId, request.ActivityTypeId)
//                         .Set(x => x.LastActivityStatusId, activityStatusId);
//                     await applicationDbContext.CrmSupportTicketIssue.UpdateOneAsync(session, filterWorkIssue,
//                         updateFilterIssue,
//                         cancellationToken: cancellationToken);
//                     string ticketActivityStatusId =
//                         activityStatusManage.ActivityStatusCreateAccordingToActivityTypeWithProblem(request.TicketId,
//                             request.ActivityTypeId, applicationDbContext);
//                     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
//                     var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.LastActivityById, request.CreatedBy)
//                         .Set(x => x.LastActivityReferenceId, activityId)
//                         .Set(x => x.LastActivityDateTime, DateTime.Now)
//                         .Set(x => x.LastActivityStatusId, ticketActivityStatusId)
//                         .Set(x => x.LastActivitySessionId, request.SessionId)
//                         .Set(x => x.LastActivityTypeId, request.ActivityTypeId);
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
//                         updateTicketActivity,
//                         cancellationToken: cancellationToken);
//                     CrmActivityEntity crmActivityEntity = new CrmActivityEntity
//                     {
//                         ActivityId = activityId,
//                         TicketId = request.TicketId,
//                         LastActivityTypeId = request.ActivityTypeId,
//                         LastActivityStatusId = activityStatusId,
//                         ContactBookId = request.ContactBookId,
//                         ActivityRemarks = request.KnowledgeBase,
//                         OrganizationId = organizationId,
//                         ContactPersonId = request.ContactId,
//                         ChildOrganizationId = childOrganizationId,
//                         ActivityMainCategoryId = "SUPPORT",
//                         ActivitySourceId = "WEB_APP",
//                         IsActive = request.IsActive,
//                         CreatedBy = request.CreatedBy,
//                         CreatedOn = DateTime.Now,
//                         CompanyCode = systemSessionDetails.CompanyCode,
//                         LocationCode = systemSessionDetails.LocationCode,
//                         BranchCode = systemSessionDetails.BranchCode,
//                         NodeCode = systemSessionDetails.NodeCode,
//                         FinancialYearId = systemSessionDetails.FinancialYearId,
//                         SessionId = request.SessionId,
//                         LastActivityDateTime = DateTime.Now,
//                         LastActivityById = request.ContactId,
//                         ContactNo = null,
//                         OrganizationName = null,
//                         ContactPersonOther = request.ContactPersonOther
//
//                     };
//                     await applicationDbContext.CrmActivity
//                         .InsertOneAsync(session, crmActivityEntity, cancellationToken: cancellationToken)
//                         .ConfigureAwait(false);
//
//
//                     SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand =
//                         new SupportTicketWorkLogUtilityCommand();
//                     var supportTicketCounterUpdateUtility =
//                         new SupportTicketCounterUpdateUtility();
//                     await supportTicketCounterUpdateUtility.UpdateCounterAccordingActivityType(applicationDbContext,
//                         request.TicketId, request.ActivityTypeId, session, cancellationToken);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(crmActivityEntity.ActivityId.ToString(),
//                         "Save","Record Save successfully","SUCCESS");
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
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
// using AvinyeCrm.Support.Application.Features.Utility.Other;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Working.Solution;
//
// public class CreateTicketSolutionActivityCommand :IRequest<ApiResponse<string>>
// {
//     public required string ?TicketIssueId { get; set; }
//     public  required string? TicketId  { get; set; }
//     public required string? ContactId { get; set; }
//     public string?KnowledgeBaseCategoryId { get; set; }
//     public string?KnowledgeBaseCategory { get; set; }
//     public string?KnowledgeBaseId { get; set; }
//     public string?KnowledgeBase { get; set; }
//     public string?SolutionProvideId { get; set; }
//     public string?SolutionProvide { get; set; }
//     public string?IsChargeable { get; set; }
//     public decimal?Amount { get; set; }
//     public string?SelfDiagnosticStatus { get; set; }
//     public string?SelfDiagnosticReferenceId { get; set; }
//     public string?TicketSolutionCreateBy { get; set; }
//     public string?ActivityTypeId { get; set; }
//     public string?ContactBookId { get; set; }
//     public byte? IsActive { get; set; } = 1;
//     public string? CreatedBy { get; set; }
//     public string?SessionId { get; set; }
//     public string?ContactPersonOther { get; set; }
//
//     internal class CreateTicketSolutionActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//         : IRequestHandler<CreateTicketSolutionActivityCommand, ApiResponse<string>>
//     {
//         public async Task<ApiResponse<string>> Handle(CreateTicketSolutionActivityCommand request, CancellationToken cancellationToken)
//         {
//             var client = new MongoClient(applicationDbContext.ConnectionStrings);
//             var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//             session.StartTransaction();
//             try
//             {
//                 SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
//                 SystemSessionDetail systemSessionDetails = new SystemSessionDetail();
//                 systemSessionDetails =
//                     systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                 if (systemSessionDetails != null)
//                 {
//                     var contactTo = applicationDbContext.CrmMstContact.AsQueryable()
//                         .Where(x => x.ContactId == request.ContactId)
//                         .Select(x => x.FirstName).FirstOrDefault();
//                     var organizationId = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
//                         .Where(x => x.TicketIssueId == request.TicketIssueId)
//                         .Select(x => x.OrganizationId).FirstOrDefault();
//                     var childOrganizationId = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
//                         .Where(x => x.TicketIssueId == request.TicketIssueId)
//                         .Select(x => x.ChildOrganizationId).FirstOrDefault();
//                     var activityId = Guid.NewGuid().ToString();
//                     ActivityStatusManage activityStatusManage = new ActivityStatusManage();
//                     string activityStatusId =
//                         activityStatusManage.ActivityStatusCreateAccordingToActivityType(request.ActivityTypeId);
//                     CrmSupportTicketSolutionEntity crmSupportTicketSolutionEntity = new CrmSupportTicketSolutionEntity
//                     {
//                         TicketId = request.TicketId,
//                         ActivityId = activityId,
//                         ContactId = request.ContactId,
//                         KnowledgeBaseCategoryId = request.KnowledgeBaseCategoryId,
//                         KnowledgeBaseCategory = request.KnowledgeBaseCategory,
//                         KnowledgeBaseId = request.KnowledgeBaseId,
//                         KnowledgeBase = request.KnowledgeBase,
//                         SolutionProvideId = request.SolutionProvideId,
//                         SolutionProvide = request.SolutionProvide,
//                         IsChargeable = request.IsChargeable,
//                         Amount = request.Amount,
//                         SelfDiagnosticStatus = request.SelfDiagnosticStatus,
//                         SelfDiagnosticReferenceId = request.SelfDiagnosticReferenceId,
//                         TicketSolutionCreateDate = DateTime.Now,
//                         TicketSolutionCreateBy = request.TicketSolutionCreateBy,
//                         LastActivityById = request.CreatedBy,
//                         LastActivityDateTime = DateTime.Now,
//                         LastActivityStatusId = activityStatusId,
//                         LastActivityTypeId = request.ActivityTypeId,
//
//                         TicketIssueId = request.TicketIssueId,
//                         IsActive = request.IsActive,
//                         CreatedBy = request.CreatedBy,
//                         CreatedOn = DateTime.Now,
//                         CompanyCode = systemSessionDetails.CompanyCode,
//                         LocationCode = systemSessionDetails.LocationCode,
//                         BranchCode = systemSessionDetails.BranchCode,
//                         NodeCode = systemSessionDetails.NodeCode,
//                         FinancialYearId = systemSessionDetails.FinancialYearId,
//                         SessionId = request.SessionId,
//                         TicketSolutionId = Guid.NewGuid()
//                             .ToString(),
//                         ContactPersonOther = request.ContactPersonOther,
//                         TicketCreateSource = "WEBAPP_SYSTEM"
//                     };
//                     await applicationDbContext.CrmSupportTicketSolution.InsertOneAsync(session,
//                         crmSupportTicketSolutionEntity, cancellationToken: cancellationToken).ConfigureAwait(false);
//
//
//
//                     var filterWorkIssue =
//                         Builders<CrmSupportTicketIssueEntity>.Filter.Eq(x => x.TicketIssueId, request.TicketIssueId);
//                     var updateFilterIssue = Builders<CrmSupportTicketIssueEntity>.Update
//                         .Set(x => x.ContactId, request.ContactId)
//                         .Set(x => x.KnowledgeBaseCategoryId, request.KnowledgeBaseCategoryId)
//                         .Set(x => x.KnowledgeBase, request.KnowledgeBaseCategory)
//                         .Set(x => x.KnowledgeBaseId, request.KnowledgeBaseId)
//                         .Set(x => x.KnowledgeBase, request.KnowledgeBase)
//                         .Set(x => x.SolutionProvideId, request.SolutionProvideId)
//                         .Set(x => x.SolutionProvide, request.SolutionProvide)
//                         .Set(x => x.IsChargeable, request.IsChargeable)
//                         .Set(x => x.Amount, request.Amount)
//                         .Set(x => x.LastActivityTypeId, request.ActivityTypeId)
//                         .Set(x => x.LastActivityStatusId, activityStatusId);
//                     await applicationDbContext.CrmSupportTicketIssue.UpdateOneAsync(session, filterWorkIssue,
//                         updateFilterIssue,
//                         cancellationToken: cancellationToken);
//                     string ticketActivityStatusId =
//                         activityStatusManage.ActivityStatusCreateAccordingToActivityTypeWithProblem(request.TicketId,
//                             request.ActivityTypeId, applicationDbContext);
//                     // if (ticketActivityStatusId is "TICKET_SOLVED" or "PARTIALLY_SOLVED" or "SOLVED")
//                     // {
//                     //     request.ActivityTypeId = ticketActivityStatusId;
//                     // }
//                     var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
//                     var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
//                         .Set(x => x.LastActivityById, request.CreatedBy)
//                         .Set(x => x.LastActivityReferenceId, activityId)
//                         .Set(x => x.LastActivityDateTime, DateTime.Now)
//                         .Set(x => x.LastActivityStatusId, ticketActivityStatusId)
//                         .Set(x => x.LastActivitySessionId, request.SessionId)
//                         .Set(x => x.LastActivityTypeId, request.ActivityTypeId);
//                     await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
//                         updateTicketActivity,
//                         cancellationToken: cancellationToken);
//
//                     var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
//                     await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails, request.TicketId, request.CreatedBy, "SELF_TRANSFER", "", request.CreatedBy, "NORMAL", activityStatusId, request.ActivityTypeId, "SELF_TRANSFER", "SELF_TRANSFER");
//
//                     var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
//                     await supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.CreatedBy, activityId, ticketActivityStatusId, request.ActivityTypeId, systemSessionDetails.SessionId, request.TicketId);
//
//                     var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
//                     activityId = await supportTicketAddActivityCommand.CreateActivity(applicationDbContext, request.ContactBookId, "CONTACT_ID",
//                         request.TicketId,activityStatusId,request.ActivityTypeId, "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails);
//
//
//                     var supportTicketCounterUpdateUtility =
//                         new SupportTicketCounterUpdateUtility();
//                     await supportTicketCounterUpdateUtility.UpdateCounterAccordingActivityType(applicationDbContext,
//                         request.TicketId, request.ActivityTypeId, session, cancellationToken);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(activityId,
//                         "Save","Record Save successfully","SUCCESS");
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


using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
using AvinyeCrm.Support.Application.Features.Utility.Other;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Working.Solution;

public class CreateTicketSolutionActivityCommand : IRequest<ApiResponse<string>>
{
    public required string? TicketIssueId { get; set; }
    public required string? TicketId { get; set; }
    public required string? ContactId { get; set; }
    public string? KnowledgeBaseCategoryId { get; set; }
    public string? KnowledgeBaseCategory { get; set; }
    public string? KnowledgeBaseId { get; set; }
    public string? KnowledgeBase { get; set; }
    public string? SolutionProvideId { get; set; }
    public string? SolutionProvide { get; set; }
    public string? IsChargeable { get; set; }
    public decimal? Amount { get; set; }
    public string? SelfDiagnosticStatus { get; set; }
    public string? SelfDiagnosticReferenceId { get; set; }
    public string? TicketSolutionCreateBy { get; set; }
    public string? ActivityTypeId { get; set; }
    public string? ContactBookId { get; set; }
    public byte? IsActive { get; set; } = 1;
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
    public string? ContactPersonOther { get; set; }
    public string? WorkLogUniqId { get; set; }

    internal class CreateTicketSolutionActivityCommandHandler(ICrMDbContext dbContext, IMapper mapper)
        : IRequestHandler<CreateTicketSolutionActivityCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(CreateTicketSolutionActivityCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(dbContext.ConnectionStrings);
            using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();

            try
            {
                var systemSessionDetails = await ValidateSession(request.CreatedBy, request.SessionId, cancellationToken);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }

                var activityId = Guid.NewGuid().ToString();
                var activityStatusId = GetActivityStatusId(request.ActivityTypeId);
                var contactBook = dbContext.CrmSupportTicket.AsQueryable()
                    .Where(x => x.TicketId == request.TicketId)
                    .Select(x =>new{ x.ContactBookId,x.OrganizationId,x.ContactPersonId})
                    .FirstOrDefault();
                await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(dbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,request.ActivityTypeId,activityStatusId,"PROBLEM_DETAILS",contactBook.ContactBookId,request.ContactId,contactBook.OrganizationId,"",activityId);
                await InsertSolutionActivityAsync(request, systemSessionDetails, activityId, activityStatusId, session, cancellationToken);
                await UpdateTicketIssueAsync(request, activityStatusId, session, cancellationToken);
                await UpdateSupportTicketAsync(request, activityId, activityStatusId, session, cancellationToken);
                await HandleRelatedCommandsAsync(request, systemSessionDetails, activityId, activityStatusId, session, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);

                return new ApiResponse<string>(activityId, "Save", "Record Saved Successfully", "SUCCESS");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "ERROR", ex.Message, "ERROR");
            }
        }

        private async Task<SystemSessionDetail> ValidateSession(string? createdBy, string? sessionId, CancellationToken cancellationToken)
        {
            var systemCheck = new SystemSettingsSessionCheckUtility();
            return await Task.Run(() => systemCheck.CheckSystemSession(dbContext, createdBy, sessionId), cancellationToken);
        }

        private string GetActivityStatusId(string? activityTypeId)
        {
            var activityStatusManage = new ActivityStatusManage();
            return activityStatusManage.ActivityStatusCreateAccordingToActivityType(activityTypeId);
        }

        private async Task InsertSolutionActivityAsync(CreateTicketSolutionActivityCommand request, SystemSessionDetail systemSessionDetails, string activityId, string activityStatusId, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var ticketSolutionEntity = new CrmSupportTicketSolutionEntity
            {
                TicketId = request.TicketId,
                ActivityId = activityId,
                ContactId = request.ContactId,
                KnowledgeBaseCategoryId = request.KnowledgeBaseCategoryId,
                KnowledgeBaseCategory = request.KnowledgeBaseCategory,
                KnowledgeBaseId = request.KnowledgeBaseId,
                KnowledgeBase = request.KnowledgeBase,
                SolutionProvideId = request.SolutionProvideId,
                SolutionProvide = request.SolutionProvide,
                IsChargeable = request.IsChargeable,
                Amount = request.Amount,
                SelfDiagnosticStatus = request.SelfDiagnosticStatus,
                SelfDiagnosticReferenceId = request.SelfDiagnosticReferenceId,
                TicketSolutionCreateDate = DateTime.Now,
                TicketSolutionCreateBy = request.TicketSolutionCreateBy,
                LastActivityById = request.CreatedBy,
                LastActivityDateTime = DateTime.Now,
                LastActivityStatusId = activityStatusId,
                LastActivityTypeId = request.ActivityTypeId,
                TicketIssueId = request.TicketIssueId,
                IsActive = request.IsActive,
                CreatedBy = request.CreatedBy,
                CreatedOn = DateTime.Now,
                CompanyCode = systemSessionDetails.CompanyCode,
                LocationCode = systemSessionDetails.LocationCode,
                BranchCode = systemSessionDetails.BranchCode,
                NodeCode = systemSessionDetails.NodeCode,
                FinancialYearId = systemSessionDetails.FinancialYearId,
                SessionId = request.SessionId,
                TicketSolutionId = Guid.NewGuid().ToString(),
                ContactPersonOther = request.ContactPersonOther,
                TicketCreateSource = "WEBAPP_SYSTEM"
            };

            await dbContext.CrmSupportTicketSolution.InsertOneAsync(session, ticketSolutionEntity, cancellationToken: cancellationToken);
        }

        private async Task UpdateTicketIssueAsync(CreateTicketSolutionActivityCommand request, string activityStatusId, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var filter = Builders<CrmSupportTicketIssueEntity>.Filter.Eq(x => x.TicketIssueId, request.TicketIssueId);
            var update = Builders<CrmSupportTicketIssueEntity>.Update
                .Set(x => x.ContactId, request.ContactId)
                .Set(x => x.KnowledgeBaseCategoryId, request.KnowledgeBaseCategoryId)
                .Set(x => x.KnowledgeBase, request.KnowledgeBaseCategory)
                .Set(x => x.KnowledgeBaseId, request.KnowledgeBaseId)
                .Set(x => x.KnowledgeBase, request.KnowledgeBase)
                .Set(x => x.SolutionProvideId, request.SolutionProvideId)
                .Set(x => x.SolutionProvide, request.SolutionProvide)
                .Set(x => x.IsChargeable, request.IsChargeable)
                .Set(x => x.Amount, request.Amount)
                .Set(x => x.LastActivityTypeId, request.ActivityTypeId)
                .Set(x => x.LastActivityStatusId, activityStatusId);

            await dbContext.CrmSupportTicketIssue.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }

        private async Task UpdateSupportTicketAsync(CreateTicketSolutionActivityCommand request, string activityId, string activityStatusId, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
            var update = Builders<CrmSupportTicketEntity>.Update
                .Set(x => x.LastActivityById, request.CreatedBy)
                .Set(x => x.LastActivityReferenceId, activityId)
                .Set(x => x.LastActivityDateTime, DateTime.Now)
                .Set(x => x.LastActivityStatusId, activityStatusId)
                .Set(x => x.LastActivitySessionId, request.SessionId)
                .Set(x => x.LastActivityTypeId, request.ActivityTypeId);

            await dbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }

        private async Task HandleRelatedCommandsAsync(CreateTicketSolutionActivityCommand request, SystemSessionDetail systemSessionDetails, string activityId, string activityStatusId, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
            await supportTicketUserMappingCommand.CreateTicketMapping(dbContext, session, cancellationToken, systemSessionDetails, request.TicketId, request.CreatedBy, "SELF_TRANSFER", "", request.CreatedBy, "NORMAL", activityStatusId, request.ActivityTypeId, "SELF_TRANSFER", "SELF_TRANSFER");

            var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
            await supportTicketLastActivityUpdateCommand.TicketLastActivity(dbContext, session, cancellationToken, systemSessionDetails, request.CreatedBy, activityId, activityStatusId, request.ActivityTypeId, systemSessionDetails.SessionId, request.TicketId);

            var supportTicketAddActivityCommand = new SupportTicketAddActivityCommand();
            activityId = await supportTicketAddActivityCommand.CreateActivity(dbContext, request.ContactBookId, "CONTACT_ID", request.TicketId, activityStatusId, request.ActivityTypeId, "SYSTEM_WEB_APP", session, cancellationToken, systemSessionDetails,"","",activityId);

            var supportTicketCounterUpdateUtility = new SupportTicketCounterUpdateUtility();
            await supportTicketCounterUpdateUtility.UpdateCounterAccordingActivityType(dbContext, request.TicketId, request.ActivityTypeId, session, cancellationToken);
        }
    }
}
