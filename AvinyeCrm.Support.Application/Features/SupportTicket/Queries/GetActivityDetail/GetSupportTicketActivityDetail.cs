// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.knowledgeBase;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetActivityDetail;
//
//      public class SupportTicketActivityDetailQuery : IRequest<CrmSupportTicketIssueAllDetailDto>
//     {
//         public required string TicketIssueId { get; init; }
//         internal class SupportTicketActivityDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,ICacheService _cacheService)
//             : IRequestHandler<SupportTicketActivityDetailQuery, CrmSupportTicketIssueAllDetailDto>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<CrmSupportTicketIssueAllDetailDto> Handle(SupportTicketActivityDetailQuery request, CancellationToken cancellationToken)
//             {
//                 CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                 CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                 CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
//                 CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//                 ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
//                 CrmknowledgeBaseUtility crmknowledgeBaseUtility = new CrmknowledgeBaseUtility();
//
//                  var crmSupportTicketIssue = applicationDbContext.CrmSupportTicketIssue.AsQueryable().Select(x=>new
//                  {
//                       x.ActivityId,x.Amount,
//                      x.ChildOrganizationId,x.OrganizationId
//                      ,x.ContactId,x.LastActivityTypeId,x.LastActivityStatusId,x.IsChargeable,x.KnowledgeBase,x.KnowledgeBaseCategoryId,x.KnowledgeBaseId,
//                      x.SelfDiagnosticStatus,x.SolutionProvide,x.SolutionProvideId,x.TicketIssueId,x.ContactPersonOther
//                  }).FirstOrDefault(x => x.TicketIssueId==request.TicketIssueId);
//
//             // if (!string.IsNullOrEmpty(crmSupportTicketIssue?.OrganizationId))
//             // {
//             //     crmSupportTicketDetailDto.OrganizationName =
//             //         crmMstOrganizationUtility.GetOrganizationName(CrmMstTicketCollection.OrganizationId,
//             //             applicationDbContext);
//             // }
//             // else
//             // {
//             //     crmSupportTicketDetailDto.OrganizationName = CrmMstTicketCollection.OrganizationName;
//             // }
//             //
//             //
//             //
//             // string organizationGlobalId = crmSupportTicketIssue.AsQueryable().Select(x => x.OrganizationId)
//             //     .First().ToString();
//             // var organizationName  = applicationDbContext.CrmMstOrganization
//             //     .Find(x => x.OrganizationId == organizationGlobalId)
//             //     .FirstOrDefault().OrganizationName?.ToString();
//             // string childOrganizationId=crmSupportTicketIssue.AsQueryable().Select(x => x.ChildOrganizationId)
//             //     .First().ToString();
//             // var childOrganizationName  = applicationDbContext.CrmMstOrganization
//             //     .Find(x => x.OrganizationId == childOrganizationId)
//             //     .FirstOrDefault().OrganizationName?.ToString();
//             //
//             // string contactGlobalId=crmSupportTicketIssue.AsQueryable().Select(x => x.ContactId)
//             //     .First().ToString();
//             //
//             // var contactPersonName  = applicationDbContext.CrmMstContact
//             //     .Find(x => x.ContactId == contactGlobalId)
//             //     .FirstOrDefault().FirstName?.ToString();
//             //
//             // string? paymentTypeCode=crmSupportTicketIssue.AsQueryable().Select(x => x.IsChargeable)
//             //     .First()
//             //     ?.ToString();
//             //
//             var paymentType  = applicationDbContext.CrmMstPaymentType
//                 .Find(x => crmSupportTicketIssue != null && x.PaymentTypeId == crmSupportTicketIssue.IsChargeable)
//                 .FirstOrDefault().PaymentType?.ToString();
//
//
//
//             CrmSupportTicketIssueAllDetailDto crmSupportTicketIssueAllDetailDto =
//                 new CrmSupportTicketIssueAllDetailDto()
//                 {
//
//                     // ActivityCategory = crmSupportTicketIssue?.ActivityCategoryId,
//                     // ActivityId = crmSupportTicketIssue?.ActivityId,
//                     // ActivityGroup = crmSupportTicketIssue?.ActivityGroupId,
//                   //  ActivityName = crmSupportTicketIssue.ActivityName,
//                     Amount = crmSupportTicketIssue?.Amount,
//                     OrganizationName = !string.IsNullOrEmpty(crmSupportTicketIssue?.OrganizationId)
//                         ? crmMstOrganizationUtility.GetOrganizationName(crmSupportTicketIssue.OrganizationId,
//                             applicationDbContext)
//                         : "",
//                     ChildOrganizationName = !string.IsNullOrEmpty(crmSupportTicketIssue?.ChildOrganizationId)
//                         ? crmMstOrganizationUtility.GetOrganizationName(crmSupportTicketIssue.ChildOrganizationId,
//                             applicationDbContext)
//                         : "",
//                     ContactPersonName = !string.IsNullOrEmpty(crmSupportTicketIssue?.ContactId)
//                         ? crmMstContactPersonUtility.GetContactPerson(crmSupportTicketIssue.ContactId,
//                             applicationDbContext)
//                         : "",
//                     ContactId = crmSupportTicketIssue?.ContactId,
//                     // currentTicketIssueStatus = x.currentTicketIssueStatus,
//                     PaymentTypeId = crmSupportTicketIssue?.IsChargeable,
//                     PaymentType = paymentType,
//                     KnowledgeBase = crmSupportTicketIssue?.KnowledgeBase,
//                     KnowledgeBaseCategory = crmknowledgeBaseUtility.GetKnowledgeCategory(crmSupportTicketIssue?.KnowledgeBaseCategoryId,applicationDbContext),
//                     KnowledgeBaseCategoryId = crmSupportTicketIssue?.KnowledgeBaseCategoryId,
//                     KnowledgeBaseId = crmSupportTicketIssue?.KnowledgeBaseId,
//                     SelfDiagnosticStatus = crmSupportTicketIssue?.SelfDiagnosticStatus,
//                     SolutionProvide = crmSupportTicketIssue?.SolutionProvide,
//                     SolutionProvideId = crmSupportTicketIssue?.SolutionProvideId,
//                     ContactPersonOther=crmSupportTicketIssue?.ContactPersonOther,
//
//
//
//                 };
//             return crmSupportTicketIssueAllDetailDto;
//
//
//             }
//         }
//     }
//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.knowledgeBase;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetActivityDetail;
//
//      public class SupportTicketActivityDetailQuery : IRequest<CrmSupportTicketIssueAllDetailDto>
//     {
//         public required string TicketIssueId { get; init; }
//         internal class SupportTicketActivityDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,ICacheService _cacheService)
//             : IRequestHandler<SupportTicketActivityDetailQuery, CrmSupportTicketIssueAllDetailDto>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<CrmSupportTicketIssueAllDetailDto> Handle(SupportTicketActivityDetailQuery request, CancellationToken cancellationToken)
//             {
//                 CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                 CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                 CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
//                 CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//                 ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
//                 CrmknowledgeBaseUtility crmknowledgeBaseUtility = new CrmknowledgeBaseUtility();
//
//                  var crmSupportTicketIssue = applicationDbContext.CrmSupportTicketIssue.AsQueryable().Select(x=>new
//                  {
//                       x.ActivityId,x.Amount,
//                      x.ChildOrganizationId,x.OrganizationId
//                      ,x.ContactId,x.LastActivityTypeId,x.LastActivityStatusId,x.IsChargeable,x.KnowledgeBase,x.KnowledgeBaseCategoryId,x.KnowledgeBaseId,
//                      x.SelfDiagnosticStatus,x.SolutionProvide,x.SolutionProvideId,x.TicketIssueId,x.ContactPersonOther
//                  }).FirstOrDefault(x => x.TicketIssueId==request.TicketIssueId);
//
//
//             var paymentType  = applicationDbContext.CrmMstPaymentType
//                 .Find(x => crmSupportTicketIssue != null && x.PaymentTypeId == crmSupportTicketIssue.IsChargeable)
//                 .FirstOrDefault().PaymentType?.ToString();
//
//
//
//             CrmSupportTicketIssueAllDetailDto crmSupportTicketIssueAllDetailDto =
//                 new CrmSupportTicketIssueAllDetailDto()
//                 {
//                     Amount = crmSupportTicketIssue?.Amount,
//                     OrganizationName = !string.IsNullOrEmpty(crmSupportTicketIssue?.OrganizationId)
//                         ? crmMstOrganizationUtility.GetOrganizationName(crmSupportTicketIssue.OrganizationId,
//                             applicationDbContext)
//                         : "",
//                     ChildOrganizationName = !string.IsNullOrEmpty(crmSupportTicketIssue?.ChildOrganizationId)
//                         ? crmMstOrganizationUtility.GetOrganizationName(crmSupportTicketIssue.ChildOrganizationId,
//                             applicationDbContext)
//                         : "",
//                     ContactPersonName = !string.IsNullOrEmpty(crmSupportTicketIssue?.ContactId)
//                         ? crmMstContactPersonUtility.GetContactPerson(crmSupportTicketIssue.ContactId,
//                             applicationDbContext)
//                         : "",
//                     ContactId = crmSupportTicketIssue?.ContactId,
//                     // currentTicketIssueStatus = x.currentTicketIssueStatus,
//                     PaymentTypeId = crmSupportTicketIssue?.IsChargeable,
//                     PaymentType = paymentType,
//                     KnowledgeBase = crmSupportTicketIssue?.KnowledgeBase,
//                     KnowledgeBaseCategory = crmknowledgeBaseUtility.GetKnowledgeCategory(crmSupportTicketIssue?.KnowledgeBaseCategoryId,applicationDbContext),
//                     KnowledgeBaseCategoryId = crmSupportTicketIssue?.KnowledgeBaseCategoryId,
//                     KnowledgeBaseId = crmSupportTicketIssue?.KnowledgeBaseId,
//                     SelfDiagnosticStatus = crmSupportTicketIssue?.SelfDiagnosticStatus,
//                     SolutionProvide = crmSupportTicketIssue?.SolutionProvide,
//                     SolutionProvideId = crmSupportTicketIssue?.SolutionProvideId,
//                     ContactPersonOther=crmSupportTicketIssue?.ContactPersonOther,
//
//
//
//                 };
//             return crmSupportTicketIssueAllDetailDto;
//
//
//             }
//         }
//     }
//
//


using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.knowledgeBase;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetActivityDetail
{
    public class SupportTicketActivityDetailQuery : IRequest<CrmSupportTicketIssueAllDetailDto>
    {
        public required string TicketIssueId { get; init; }

        internal class SupportTicketActivityDetailQueryHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            ICacheService cacheService)
            : IRequestHandler<SupportTicketActivityDetailQuery, CrmSupportTicketIssueAllDetailDto>
        {
            private readonly IMapper _mapper = mapper;
            private readonly ICacheService _cacheService = cacheService;

            public async Task<CrmSupportTicketIssueAllDetailDto> Handle(SupportTicketActivityDetailQuery request, CancellationToken cancellationToken)
            {
                var crmSupportTicketIssue = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
                    .Where(x => x.TicketIssueId == request.TicketIssueId)
                    .Select(x => new
                    {
                        x.ActivityId, x.Amount, x.ChildOrganizationId, x.OrganizationId,
                        x.ContactId, x.LastActivityTypeId, x.LastActivityStatusId, x.IsChargeable,
                        x.KnowledgeBase, x.KnowledgeBaseCategoryId, x.KnowledgeBaseId,
                        x.SelfDiagnosticStatus, x.SolutionProvide, x.SolutionProvideId,
                        x.TicketIssueId, x.ContactPersonOther
                    })
                    .FirstOrDefault();

                if (crmSupportTicketIssue == null)
                {
                    return null;
                }
                var paymentType = applicationDbContext.CrmMstPaymentType
                    .Find(x => x.PaymentTypeId == crmSupportTicketIssue.IsChargeable)
                    .FirstOrDefault()?.PaymentType?.ToString();
                var crmSupportTicketIssueAllDetailDto = new CrmSupportTicketIssueAllDetailDto
                {
                    Amount = crmSupportTicketIssue.Amount,
                    OrganizationName = crmSupportTicketIssue.OrganizationId != null
                        ? new CrmMstOrganizationUtility().GetOrganizationName(crmSupportTicketIssue.OrganizationId, applicationDbContext)
                        : string.Empty,
                    ChildOrganizationName = crmSupportTicketIssue.ChildOrganizationId != null
                        ? new CrmMstOrganizationUtility().GetOrganizationName(crmSupportTicketIssue.ChildOrganizationId, applicationDbContext)
                        : string.Empty,
                    ContactPersonName = crmSupportTicketIssue.ContactId != null
                        ? new CrmMstContactPersonUtility().GetContactPerson(crmSupportTicketIssue.ContactId, applicationDbContext)
                        : string.Empty,
                    ContactId = crmSupportTicketIssue.ContactId,
                    PaymentTypeId = crmSupportTicketIssue.IsChargeable,
                    PaymentType = paymentType,
                    KnowledgeBase = crmSupportTicketIssue.KnowledgeBase,
                    KnowledgeBaseCategory = new CrmknowledgeBaseUtility().GetKnowledgeCategory(crmSupportTicketIssue.KnowledgeBaseCategoryId, applicationDbContext),
                    KnowledgeBaseCategoryId = crmSupportTicketIssue.KnowledgeBaseCategoryId,
                    KnowledgeBaseId = crmSupportTicketIssue.KnowledgeBaseId,
                    SelfDiagnosticStatus = crmSupportTicketIssue.SelfDiagnosticStatus,
                    SolutionProvide = crmSupportTicketIssue.SolutionProvide,
                    SolutionProvideId = crmSupportTicketIssue.SolutionProvideId,
                    ContactPersonOther = crmSupportTicketIssue.ContactPersonOther
                };

                return crmSupportTicketIssueAllDetailDto;
            }
        }
    }
}
