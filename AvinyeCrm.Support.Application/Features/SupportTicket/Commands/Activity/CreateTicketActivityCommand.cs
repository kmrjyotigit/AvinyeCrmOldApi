using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketCounterUpdate;
using AvinyeCrm.Support.Application.Features.Utility.Other;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Activity
{
    public class CreateTicketActivityCommand : IRequest<ApiResponse<string>>
    {
        public  string? TicketId { get; set; }
        public  string? OrganizationId { get; set; }
        public string? ChildOrganizationId { get; set; }
        public  string? ContactId { get; set; }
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
        public string? ActivityTypeId { get; set; }
        public byte? IsActive { get; set; } = 1;
        public byte? IsDeleted { get; set; } = 0;
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }
        public string? ContactPersonOther { get; set; }
        public string? WorkLogUniqId { get; set; }
    }

    internal class CreateTicketActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateTicketActivityCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(CreateTicketActivityCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();

            try
            {
                var systemCheck = new CheckUserSession();
                var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);

                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }

                var employeeDetail = applicationDbContext.MstSystemUser.AsQueryable().First(x => x.UserId == request.CreatedBy);
                var activityId = Guid.NewGuid().ToString();
                var ticketIssueGlobalId = Guid.NewGuid().ToString();
                var activityStatusManage = new ActivityStatusManage();
               // var activityStatusId = activityStatusManage.ActivityStatusCreateAccordingToActivityType(request.ActivityTypeId);
                var activityStatusId = activityStatusManage.ActivityStatusCreateAccordingToActivityTypeWithProblem(request.TicketId,request.ActivityTypeId,applicationDbContext);
                //ActivityStatusCreateAccordingToActivityTypeWithProblem
                var contactBookId = applicationDbContext.CrmSupportTicket.AsQueryable()
                    .Where(x => x.TicketId == request.TicketId)
                    .Select(x => x.ContactBookId)
                    .FirstOrDefault();

                var crmActivityEntity = CreateCrmActivityEntity(request, activityId, contactBookId, activityStatusId, systemSessionDetails);
                var crmSupportTicketIssueEntity = CreateCrmSupportTicketIssueEntity(request, activityId, activityStatusId);
                var crmSupportTicketSolutionEntity = CreateCrmSupportTicketSolutionEntity(request, activityId, ticketIssueGlobalId, activityStatusId, systemSessionDetails);

                await InsertEntitiesAsync(session, crmActivityEntity, crmSupportTicketIssueEntity, crmSupportTicketSolutionEntity, cancellationToken);
                await UpdateTicketAsync(session, request, activityId, activityStatusId, cancellationToken);

                await CreateSupportTicketWorkLogAsync(request, activityId, session, cancellationToken,activityStatusId,systemSessionDetails);
                await UpdateSupportTicketCounterAsync(request, session, cancellationToken);

                var supportTicketLastActivityUpdateCommand = new SupportTicketLastActivityUpdateCommand();
                await supportTicketLastActivityUpdateCommand.TicketLastActivity(applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.CreatedBy, activityId, activityStatusId, request.ActivityTypeId, systemSessionDetails.SessionId,request.TicketId);

                var supportTicketUserMappingCommand = new SupportTicketUserMappingCommand();
                await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.TicketId, request.CreatedBy, "SELF_TRANSFER", "", request.CreatedBy, "NORMAL", activityStatusId, request.ActivityTypeId, "SELF_TRANSFER", "");

                var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
                await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.CreatedBy, "WORK_END",request.TicketId, "WORK_PENDING", "NOT_ASSIGN", activityStatusId, request.ActivityTypeId);

                var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
                await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails,
                    request.CreatedBy, "WORK_END", request.TicketId);
                await new SupportTicketUserWorkLogCommand().SupportTicketUserWorkLogTicketActivity(applicationDbContext,session,cancellationToken,systemSessionDetails,request.WorkLogUniqId,request.TicketId,request.ActivityTypeId,activityStatusId,"PROBLEM_DETAILS",contactBookId,request.ContactId,request.OrganizationId,request.ChildOrganizationId,activityId);
                await session.CommitTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ticketIssueGlobalId, "Save", "Record saved successfully", "SUCCESS");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "ERROR", ex.Message, "ERROR");
            }
        }

        private CrmActivityEntity CreateCrmActivityEntity(CreateTicketActivityCommand request, string activityId, string? contactBookId, string activityStatusId, SystemSessionDetail systemSessionDetails)
        {
            return new CrmActivityEntity
            {
                ActivityId = activityId,
                TicketId = request.TicketId,
                LastActivityTypeId = request.ActivityTypeId,
                LastActivityStatusId = activityStatusId,
                ContactBookId = contactBookId,
                ChildOrganizationId = request.ChildOrganizationId,
                ActivitySourceId = "WEB_APP",
                ActivityRemarks = request.KnowledgeBase,
                OrganizationId = request.OrganizationId,
                ContactPersonId = request.ContactId,
                ActivityMainCategoryId = "SUPPORT",
                LastActivityDateTime = DateTime.Now,
                CreatedBy = request.CreatedBy,
                CreatedOn = DateTime.Now,
                SessionId = request.SessionId,
                ContactNo = null,
                ContactPersonOther = request.ContactPersonOther,
                OrganizationName = null,
                LastActivityById = request.ContactId
            };
        }

        private CrmSupportTicketIssueEntity CreateCrmSupportTicketIssueEntity(CreateTicketActivityCommand request, string activityId, string activityStatusId)
        {
            return new CrmSupportTicketIssueEntity
            {
                TicketId = request.TicketId,
                ActivityId = activityId,
                OrganizationId = request.OrganizationId,
                ChildOrganizationId = request.ChildOrganizationId,
                ContactId = request.ContactId,
                KnowledgeBaseCategoryId = request.KnowledgeBaseCategoryId,
                KnowledgeBaseId = request.KnowledgeBaseId,
                KnowledgeBase = request.KnowledgeBase,
                SolutionProvideId = request.SolutionProvideId,
                SolutionProvide = request.SolutionProvide,
                IsChargeable = request.IsChargeable,
                Amount = request.Amount,
                SelfDiagnosticStatus = request.SelfDiagnosticStatus,
                SelfDiagnosticReferenceId = request.SelfDiagnosticReferenceId,
                TicketIssueCreateDate = DateTime.Now,
                TicketIssueCreateBy = request.CreatedBy,
                LastActivityTypeId = request.ActivityTypeId,
                LastActivityStatusId = activityStatusId,
                LastActivityById = request.ContactId,
                LastActivityDateTime = DateTime.Now,
                TicketIssueId = Guid.NewGuid().ToString(),
                ContactPersonOther = request.ContactPersonOther

            };
        }

        private CrmSupportTicketSolutionEntity CreateCrmSupportTicketSolutionEntity(CreateTicketActivityCommand request, string activityId, string ticketIssueGlobalId, string activityStatusId, SystemSessionDetail systemSessionDetails)
        {
            return new CrmSupportTicketSolutionEntity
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
                TicketSolutionCreateBy = request.CreatedBy,
                TicketIssueId = Guid.NewGuid()
                    .ToString(),
                IsActive = request.IsActive,
                CreatedBy = request.CreatedBy,
                CreatedOn = DateTime.Now,
                CompanyCode = systemSessionDetails.CompanyCode,
                LocationCode = systemSessionDetails.LocationCode,
                BranchCode = systemSessionDetails.BranchCode,
                NodeCode = systemSessionDetails.NodeCode,
                FinancialYearId = systemSessionDetails.FinancialYearId,
                SessionId = request.SessionId,
                TicketSolutionId = ticketIssueGlobalId,
                LastActivityTypeId = request.ActivityTypeId,
                LastActivityStatusId = activityStatusId,
                LastActivityById = request.CreatedBy,
                LastActivityDateTime = DateTime.Now,
                ContactPersonOther = request.ContactPersonOther,
                TicketCreateSource = "WEBAPP_SYSTEM"
            };
        }

        private async Task InsertEntitiesAsync(IClientSessionHandle session, CrmActivityEntity crmActivityEntity, CrmSupportTicketIssueEntity crmSupportTicketIssueEntity, CrmSupportTicketSolutionEntity crmSupportTicketSolutionEntity, CancellationToken cancellationToken)
        {
            await applicationDbContext.CrmActivity.InsertOneAsync(session, crmActivityEntity, cancellationToken: cancellationToken).ConfigureAwait(false);
            await applicationDbContext.CrmSupportTicketIssue.InsertOneAsync(session, crmSupportTicketIssueEntity, cancellationToken: cancellationToken).ConfigureAwait(false);
            await applicationDbContext.CrmSupportTicketSolution.InsertOneAsync(session, crmSupportTicketSolutionEntity, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        private async Task UpdateTicketAsync(IClientSessionHandle session, CreateTicketActivityCommand request, string activityId, string activityStatusId, CancellationToken cancellationToken)
        {
            var filterTicket = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, request.TicketId);
            var updateTicketActivity = Builders<CrmSupportTicketEntity>.Update
                .Set(x => x.OrganizationId, request.OrganizationId)
                .Set(x => x.ContactPersonId, request.ContactId)
                .Set(x => x.ProblemCount, 1);

            await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket, updateTicketActivity, cancellationToken: cancellationToken);
        }

        private async Task CreateSupportTicketWorkLogAsync(CreateTicketActivityCommand request, string activityId, IClientSessionHandle session, CancellationToken cancellationToken,string activityStatusId,SystemSessionDetail systemSessionDetail)
        {
            if (request.CreatedBy == null) return;
        }

        private async Task UpdateSupportTicketCounterAsync(CreateTicketActivityCommand request, IClientSessionHandle session, CancellationToken cancellationToken)
        {
            var supportTicketCounterUpdateUtility = new SupportTicketCounterUpdateUtility();
            await supportTicketCounterUpdateUtility.UpdateCounterAccordingActivityType(applicationDbContext, request.TicketId, request.ActivityTypeId, session, cancellationToken);
        }
    }
}
