using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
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

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAllShortActivity;

     public class AllShortActivityDetailQuery : IRequest<PaginatedList<CrmSupportShortActivityDetailDto>>
    {
        public string? FilterReference { get; set; }
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? UserId { get; set; }
        public string? SessionId { get; set; }

        internal class
            AllShortActivityDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,ICacheService _cacheService)
            : IRequestHandler<AllShortActivityDetailQuery, PaginatedList<CrmSupportShortActivityDetailDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<PaginatedList<CrmSupportShortActivityDetailDto>> Handle(AllShortActivityDetailQuery request,
                CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {


                CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
                ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
                CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
                CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
                var crmAllActivitySolutions = applicationDbContext.CrmActivity.AsQueryable().Select(x => new
                {
                    x.ActivityRemarks, x.ActivitySourceId, x.ContactPersonId, x.OrganizationId,x.ActivityId,
                    x.LastActivityStatusId,x.CreatedBy,x.TicketId,x.LastActivityDateTime,x.LastActivityReferenceId,x.LastActivityReferenceTypeId,x.LastActivityTypeId,x.ContactPersonName,x.OrganizationName,x.ContactPersonOther,
                }).Where(x=>x.TicketId==request.FilterReference);
                var crmSupportTicketIssues= new List<CrmSupportShortActivityDetailDto>();
                foreach (var crmAllActivitySolution in crmAllActivitySolutions)
                {
                    CrmSupportShortActivityDetailDto crmSupportShortActivityDetail =
                        new CrmSupportShortActivityDetailDto();
                    crmSupportShortActivityDetail.ActivityHeading = crmAllActivitySolution.ActivityRemarks??"";
                    crmSupportShortActivityDetail.ActivityStatus = crmAllActivitySolution.LastActivityStatusId;
                    crmSupportShortActivityDetail.ActivityTime = crmAllActivitySolution.LastActivityDateTime;

                    crmSupportShortActivityDetail.CreatedBy = crmAllActivitySolution.CreatedBy;
                    crmSupportShortActivityDetail.ActivityReferenceId = crmAllActivitySolution.LastActivityReferenceId;
                    crmSupportShortActivityDetail.ActivityReferenceTypeCode = crmAllActivitySolution.LastActivityReferenceTypeId;
                    crmSupportShortActivityDetail.ActivityGlobalId = crmAllActivitySolution.ActivityId;
                    if (string.IsNullOrEmpty(crmAllActivitySolution.ContactPersonOther))
                    {
                        crmSupportShortActivityDetail.ContactPerson =
                            !string.IsNullOrEmpty(crmAllActivitySolution.ContactPersonId)
                                ? crmMstContactPersonUtility.GetContactPerson(crmAllActivitySolution.ContactPersonId,
                                    applicationDbContext)
                                : crmAllActivitySolution.ContactPersonName;
                    }
                    else
                    {
                        crmSupportShortActivityDetail.ContactPerson = crmAllActivitySolution.ContactPersonOther;
                    }

                    crmSupportShortActivityDetail.OrganizationName = !string.IsNullOrEmpty(crmAllActivitySolution.OrganizationId) ? crmMstOrganizationUtility.GetOrganizationName(crmAllActivitySolution.OrganizationId, applicationDbContext) : crmAllActivitySolution.OrganizationName;
                    if (!string.IsNullOrEmpty(crmAllActivitySolution.LastActivityStatusId))
                    {
                        crmSupportShortActivityDetail.CurrentTicketStatus =
                            crmLastActivityStatusUtility.GetLastActivityStatus(crmAllActivitySolution.LastActivityStatusId,
                                applicationDbContext);
                    }
                    if (!string.IsNullOrEmpty(crmAllActivitySolution.LastActivityTypeId))
                    {
                        crmSupportShortActivityDetail.ActivityType =
                            crmLastActivityTypeUtility.GetLastActivityType(crmAllActivitySolution.LastActivityTypeId,
                                applicationDbContext);
                    }
                    if (!string.IsNullOrEmpty(crmAllActivitySolution.CreatedBy))
                    {
                        crmSupportShortActivityDetail.CreatedBy  =
                            managementSystemUserUtility.GetSystemUserName(crmAllActivitySolution.CreatedBy,
                                applicationDbContext);
                    }
                    crmSupportTicketIssues.Add(crmSupportShortActivityDetail);
                }

                var result = await crmSupportTicketIssues.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize,crmSupportTicketIssues.Count, cancellationToken);
                // SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
               // if (request is { FilterReference: not null, UserId: not null })
                    // await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext,
                    //     request.FilterReference,
                    //     request.UserId,
                    //     "TICKET_SHORT_ACTIVITY", "VIEW",
                    //     "SHORT_ACTIVITY_VIEW",0,session,cancellationToken,request.SessionId);
                    await session.CommitTransactionAsync(cancellationToken);
                return result;
                }
                catch (Exception e)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    throw;
                }

            }
        }
    }
