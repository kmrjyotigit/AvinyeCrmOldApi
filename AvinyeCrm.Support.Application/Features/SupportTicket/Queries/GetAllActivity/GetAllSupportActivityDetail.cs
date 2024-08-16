using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.knowledgeBase;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAllActivity;

     public class AllSupportActivityDetailQuery : IRequest<PaginatedList<CrmSupportTicketIssueDto>>
    {
        public string? FilterReference { get; set; }
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        internal class
            AllSupportActivityDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,ICacheService _cacheService)
            : IRequestHandler<AllSupportActivityDetailQuery, PaginatedList<CrmSupportTicketIssueDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<PaginatedList<CrmSupportTicketIssueDto>> Handle(AllSupportActivityDetailQuery request,
                CancellationToken cancellationToken)
            {
                var crmTicketIssueCollections = applicationDbContext.CrmSupportTicketIssue.AsQueryable().Select(x => new
                {
                    x.TicketIssueId, x.OrganizationId, x.ChildOrganizationId, x.ContactId,
                    x.KnowledgeBase,x.KnowledgeBaseCategoryId,x.KnowledgeBaseId,x.SolutionProvide,x.SelfDiagnosticStatus,x.ContactPersonOther,x.TicketIssueCreateBy,x.TicketIssueCreateDate,x.TicketId,x.LastActivityById,x.LastActivityTypeId,x.LastActivityStatusId
                }).Where(x=>x.TicketId==request.FilterReference);
                var crmSupportTicketIssues= new List<CrmSupportTicketIssueDto>();
                CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
                CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
                CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
                ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
                CrmknowledgeBaseUtility crmknowledgeBaseUtility = new CrmknowledgeBaseUtility();
                foreach (var crmTicketIssueCollection in crmTicketIssueCollections)
                {
                    CrmSupportTicketIssueDto obgCrmTi= new CrmSupportTicketIssueDto();
                    obgCrmTi.TicketIssueCreateBy =crmTicketIssueCollection.TicketIssueCreateBy;
                    obgCrmTi.TicketIssueCreateDate =crmTicketIssueCollection.TicketIssueCreateDate;
                    obgCrmTi.SolutionProvide = crmTicketIssueCollection.SolutionProvide;
                    obgCrmTi.SelfDiagnosticStatus = crmTicketIssueCollection.SelfDiagnosticStatus;
                    obgCrmTi.KnowledgeBase = crmTicketIssueCollection.KnowledgeBase;
                    obgCrmTi.TicketIssueId = crmTicketIssueCollection.TicketIssueId;
                    obgCrmTi.ChildOrganizationName = !string.IsNullOrEmpty(crmTicketIssueCollection.ChildOrganizationId) ? crmMstOrganizationUtility.GetOrganizationName(crmTicketIssueCollection.ChildOrganizationId, applicationDbContext) : "";
                    obgCrmTi.OrganizationName = !string.IsNullOrEmpty(crmTicketIssueCollection.OrganizationId) ? crmMstOrganizationUtility.GetOrganizationName(crmTicketIssueCollection.OrganizationId, applicationDbContext) : "";
                    if (string.IsNullOrEmpty(crmTicketIssueCollection.ContactPersonOther))
                    {
                        obgCrmTi.ContactPerson = !string.IsNullOrEmpty(crmTicketIssueCollection.OrganizationId)
                            ? crmMstContactPersonUtility.GetContactPerson(crmTicketIssueCollection.ContactId,
                                applicationDbContext)
                            : "";
                    }
                    else
                    {
                        obgCrmTi.ContactPerson = crmTicketIssueCollection.ContactPersonOther;
                    }

                    obgCrmTi.ActivityType =
                        crmLastActivityTypeUtility.GetLastActivityType(crmTicketIssueCollection.LastActivityTypeId,applicationDbContext);
                    obgCrmTi.ActivityStatus =
                        crmLastActivityStatusUtility.GetLastActivityStatus(crmTicketIssueCollection.LastActivityStatusId,applicationDbContext);
                    obgCrmTi.TicketIssueCreateBy = !string.IsNullOrEmpty(crmTicketIssueCollection.TicketIssueCreateBy) ? managementSystemUserUtility.GetSystemUserName(crmTicketIssueCollection.TicketIssueCreateBy, applicationDbContext) : "";
                    obgCrmTi.KnowledgeBaseCategory = !string.IsNullOrEmpty(crmTicketIssueCollection.OrganizationId) ? crmknowledgeBaseUtility.GetKnowledgeCategory(crmTicketIssueCollection.KnowledgeBaseCategoryId, applicationDbContext) : "";
                    crmSupportTicketIssues.Add(obgCrmTi);
                }
                var result = await crmSupportTicketIssues.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize,0, cancellationToken);
                return result;

            }
        }
    }

//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.knowledgeBase;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
// using System.Linq;
// using System.Threading;
// using System.Threading.Tasks;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAllActivity
// {
//     public class AllSupportActivityDetailQuery : IRequest<PaginatedList<CrmSupportTicketIssueDto>>
//     {
//         public string? FilterReference { get; set; }
//         public string? SearchColoum { get; init; }
//         public string? SearchValue { get; init; }
//         public string? SortColumn { get; init; }
//         public string? SortOrder { get; init; }
//         public string? Fields { get; init; }
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 10;
//
//         internal class AllSupportActivityDetailQueryHandler : IRequestHandler<AllSupportActivityDetailQuery, PaginatedList<CrmSupportTicketIssueDto>>
//         {
//             private readonly ICrMDbContext _applicationDbContext;
//             private readonly IMapper _mapper;
//             private readonly ICacheService _cacheService;
//
//             public AllSupportActivityDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, ICacheService cacheService)
//             {
//                 _applicationDbContext = applicationDbContext;
//                 _mapper = mapper;
//                 _cacheService = cacheService;
//             }
//
//             public async Task<PaginatedList<CrmSupportTicketIssueDto>> Handle(AllSupportActivityDetailQuery request, CancellationToken cancellationToken)
//             {
//                 // var crmTicketIssueCollections = _applicationDbContext.CrmSupportTicketIssue.AsQueryable()
//                 //     .Where(x => x.TicketId == request.FilterReference);
//                 var ticketIssues = await _applicationDbContext.CrmSupportTicketIssue
//                     .Find(Builders<CrmSupportTicketIssueEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//                 var contacts = await _applicationDbContext.CrmMstContact
//                     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//                 var organizations = await _applicationDbContext.CrmMstContact
//                     .Find(Builders<CrmMstContactEntity>.Filter.Empty)
//                     .ToListAsync(cancellationToken);
//                 var query = from ticketIssue in ticketIssues
//                     join contact in contacts on ticketIssue.ContactId equals contact.ContactId into contactGroup
//                     from orgContact in contactGroup.DefaultIfEmpty()
//                     join organization in organizations on ticketIssue.OrganizationId equals organization.OrganizationId into organizationGroup
//                     from orgOrganization in organizationGroup.DefaultIfEmpty()
//
//
//
//
//
//                 // var crmSupportTicketIssues = from ticketIssue in crmTicketIssueCollections
//                 //                              join contacts in _applicationDbContext.CrmMstContact on ticketIssue.ContactId equals contacts.ContactId into contactGroup
//                 //                              from contactPerson in contactGroup.DefaultIfEmpty()
//                 //                              join org in _applicationDbContext.Organization on ticketIssue.OrganizationId equals org.OrganizationId into orgGroup
//                 //                              from organization in orgGroup.DefaultIfEmpty()
//                 //                              join childOrg in _applicationDbContext.Organization on ticketIssue.ChildOrganizationId equals childOrg.OrganizationId into childOrgGroup
//                 //                              from childOrganization in childOrgGroup.DefaultIfEmpty()
//                 //                              join activityType in _applicationDbContext.LastActivityType on ticketIssue.LastActivityTypeId equals activityType.ActivityTypeId into activityTypeGroup
//                 //                              from lastActivityType in activityTypeGroup.DefaultIfEmpty()
//                 //                              join activityStatus in _applicationDbContext.LastActivityStatus on ticketIssue.LastActivityStatusId equals activityStatus.ActivityStatusId into activityStatusGroup
//                 //                              from lastActivityStatus in activityStatusGroup.DefaultIfEmpty()
//                 //                              join user in _applicationDbContext.UserDetail on ticketIssue.TicketIssueCreateBy equals user.UserId into userGroup
//                 //                              from systemUser in userGroup.DefaultIfEmpty()
//                 //                              join knowledgeBaseCategory in _applicationDbContext.KnowledgeBase on ticketIssue.KnowledgeBaseCategoryId equals knowledgeBaseCategory.KnowledgeBaseId into knowledgeBaseGroup
//                 //                              from knowledgeBase in knowledgeBaseGroup.DefaultIfEmpty()
//                 //                              select new CrmSupportTicketIssueDto
//                 //                              {
//                 //                                  TicketIssueId = ticketIssue.TicketIssueId,
//                 //                                  OrganizationName = organization != null ? organization.OrganizationName : string.Empty,
//                 //                                  ChildOrganizationName = childOrganization != null ? childOrganization.OrganizationName : string.Empty,
//                 //                                  ContactPerson = !string.IsNullOrEmpty(ticketIssue.ContactPersonOther) ? ticketIssue.ContactPersonOther : (contactPerson != null ? contactPerson.ContactName : string.Empty),
//                 //                                  ActivityType = lastActivityType != null ? lastActivityType.ActivityTypeName : string.Empty,
//                 //                                  ActivityStatus = lastActivityStatus != null ? lastActivityStatus.ActivityStatusName : string.Empty,
//                 //                                  TicketIssueCreateBy = systemUser != null ? systemUser.UserName : string.Empty,
//                 //                                  KnowledgeBaseCategory = knowledgeBase != null ? knowledgeBase.CategoryName : string.Empty,
//                 //                                  TicketIssueCreateDate = ticketIssue.TicketIssueCreateDate,
//                 //                                  SolutionProvide = ticketIssue.SolutionProvide,
//                 //                                  SelfDiagnosticStatus = ticketIssue.SelfDiagnosticStatus,
//                 //                                  KnowledgeBase = ticketIssue.KnowledgeBase
//                 //                              };
//
//                 var result = await crmSupportTicketIssues.AsQueryable()
//                     .PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
//
//                 return result;
//             }
//         }
//     }
// }
