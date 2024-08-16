// using System.Collections;
// using AutoMapper;
// using AvinyeCrm.Crm.Domain.Dto;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using MediatR;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
//
// namespace AvinyeCrm.Crm.Application.Features.SupportTicket.Queries.GetTicketAccordingContactBook
// {
//     public class GetTicketAccordingContactBookQuery : IRequest<CrmSupportTicketDetailAccordingContactDto>
//     {
//         public required string contactBookId { get; init; }
//         internal class GetTicketAccordingContactBookQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<GetTicketAccordingContactBookQuery, CrmSupportTicketDetailAccordingContactDto>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<CrmSupportTicketDetailAccordingContactDto> Handle(GetTicketAccordingContactBookQuery request, CancellationToken cancellationToken)
//             {
//                 var crmMstTicket = applicationDbContext.CrmSupportTicket
//                     .AsQueryable()
//                     .Select(x => new
//                     {
//                         x.contactBookId, x.organizationId, x.contactPersonId, x.ticketCurrentStatusId,x.userTicketCode,
//                         x.ticketLastActivityById, x.ticketLastActivityDate,x.ticketGlobalId,x.ticketLastActivityTypeCode,
//                     }).OrderByDescending(x => x.ticketLastActivityDate).First();
//                 string? organizationName = "";
//                 string? contactPersonName = "";
//                 string? ticketCurrentStatus = "";
//                 string? ticketLastActivityBy = "";
//                 string? ticketLastActivityType = "";
//                 if (!string.IsNullOrEmpty(crmMstTicket.organizationId))
//                 {
//                     organizationName = applicationDbContext.CrmMstOrganization
//                         .AsQueryable().First(x => x.organizationId == crmMstTicket.organizationId)
//                         .organizationName?.ToString();
//                 }
//                 if (!string.IsNullOrEmpty(crmMstTicket.contactPersonId))
//                 {
//                     contactPersonName = applicationDbContext.CrmMstContact
//                         .AsQueryable().First(x => x.contactId == crmMstTicket.contactPersonId)
//                         .contactFirstName?.ToString();
//                 }
//                 if (!string.IsNullOrEmpty(crmMstTicket.ticketCurrentStatusId))
//                 {
//                     ticketCurrentStatus = applicationDbContext.CrmMstActivityType
//                         .AsQueryable().First(x => x.activityTypeCode == crmMstTicket.ticketCurrentStatusId)
//                         .activityType?.ToString();
//                 }
//                 if (!string.IsNullOrEmpty(crmMstTicket.ticketLastActivityById))
//                 {
//                     ticketLastActivityBy = applicationDbContext.MstSystemUser
//                         .AsQueryable().First(x => x.userId == crmMstTicket.ticketLastActivityById)
//                         .firstName;
//                 }
//                 if (!string.IsNullOrEmpty(crmMstTicket.ticketLastActivityTypeCode))
//                 {
//                     ticketLastActivityType = applicationDbContext.CrmMstActivityType
//                         .AsQueryable().First(x => x.activityTypeCode == crmMstTicket.ticketLastActivityTypeCode)
//                         .activityType?.ToString();
//                 }
//
//                 CrmSupportTicketDetailAccordingContactDto crmSupportTicketDetailAccordingContactDto = new CrmSupportTicketDetailAccordingContactDto();
//                 crmSupportTicketDetailAccordingContactDto.organizationName = organizationName;
//                 crmSupportTicketDetailAccordingContactDto.contactPersonName = contactPersonName;
//                 crmSupportTicketDetailAccordingContactDto.ticketCurrentStatus = ticketCurrentStatus;
//                 crmSupportTicketDetailAccordingContactDto.ticketLastActivityBy = ticketLastActivityBy;
//                 crmSupportTicketDetailAccordingContactDto.ticketId = crmMstTicket.ticketGlobalId;
//                 crmSupportTicketDetailAccordingContactDto.ticketLastActivityType =ticketLastActivityType;
//                 crmSupportTicketDetailAccordingContactDto.ticketNo = crmMstTicket.userTicketCode;
//                 crmSupportTicketDetailAccordingContactDto.ticketLastActivityDate = crmMstTicket.ticketLastActivityDate;
//                 return crmSupportTicketDetailAccordingContactDto;
//
//
//
//             }
//         }
//     }
// }
