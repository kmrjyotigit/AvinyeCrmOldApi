// using System.Collections;
// using AutoMapper;
// using AvinyeCrm.Crm.Domain.Dto;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using MediatR;
// using Microsoft.Extensions.Caching.Distributed;
// using MongoDB.Bson;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
//
// namespace AvinyeCrm.Crm.Application.Features.SupportTicket.Queries.SupportLogDisplay
// {
//     public class GetSupportProblemLogDetailQuery : IRequest<CrmSupportLogDto>
//     {
//         public required string activityGlobalId { get; init; }
//         internal class SupportProblemLogDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<GetSupportProblemLogDetailQuery, CrmSupportLogDto>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IDistributedCache _distributedCache;
//             public async Task<CrmSupportLogDto> Handle(GetSupportProblemLogDetailQuery request, CancellationToken cancellationToken)
//             {
//
//
//
//                 var activityDetail = applicationDbContext.CrmActivity.AsQueryable()
//                     .Where(x => x.activityId == request.activityGlobalId)
//                     .Select(x => new { x.contactBookId, x.organizationId, x.contactPersonId }).FirstOrDefault();
//                 var supportTicketSolution = applicationDbContext.CrmSupportTicketSolution.AsQueryable()
//                     .Where(x => x.activityId == request.activityGlobalId).Select(x => new
//                     {
//                         x.activityStatusId, x.knowledgeBase, x.knowledgeBaseCategory, x.solutionProvide, x.amount,
//                         x.activityTypeId
//                     }).First();
//                 string? organizationName = applicationDbContext.CrmMstOrganization
//                     .AsQueryable().First(x => activityDetail != null && x.organizationId == activityDetail.organizationId).organizationName;
//                 string? contactPerson = applicationDbContext.CrmMstContact
//                     .AsQueryable().First(x => activityDetail != null && x.contactId == activityDetail.contactPersonId).contactFirstName;
//                 CrmSupportLogDto crmSupportLogDto = new CrmSupportLogDto();
//                 crmSupportLogDto.organization = organizationName;
//                 crmSupportLogDto.contactPerson = contactPerson;
//                 crmSupportLogDto.supportCategory = supportTicketSolution.knowledgeBaseCategory;
//                 crmSupportLogDto.userRemarks = supportTicketSolution.knowledgeBase;
//                 crmSupportLogDto.solutionProvide = supportTicketSolution.solutionProvide;
//                 crmSupportLogDto.amount = supportTicketSolution.amount;
//                 crmSupportLogDto.supportStatus = supportTicketSolution.activityTypeId;
//
//
//
//                 return crmSupportLogDto;
//
//
//             }
//         }
//     }
// }
