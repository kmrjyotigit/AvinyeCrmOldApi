// using System.Globalization;
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.DashboardHeader
// {
//     public class SupportTicketDashboardHeaderQuery : IRequest<CrmSupportTicketHeaderDetailDto>
//     {
//         public required string TicketId { get; init; }
//         public required string UserId { get; init; }
//         public required string SessionId { get; init; }
//         internal class SupportTicketDashboardHeaderQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,ICacheService _cacheService)
//             : IRequestHandler<SupportTicketDashboardHeaderQuery, CrmSupportTicketHeaderDetailDto>
//         {
//
//             private readonly IMapper _mapper = mapper;
//             public async Task<CrmSupportTicketHeaderDetailDto> Handle(SupportTicketDashboardHeaderQuery request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
//                     ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
//                     CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                     CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                     CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//                     var crmMstContactCollection = applicationDbContext.CrmSupportTicket.AsQueryable().Select(x => new
//                     {
//                         x.UserTicketCode, x.TicketCreateDate, x.LastActivityDateTime, x.ContactPersonId, x.OrganizationId,x.ContactPersonName,x.OrganizationName,
//                         x.ContactBookId, x.LastActivityTypeId,x.LastActivityById,x.TicketFirstResponseTime,x.TicketId,x.ContactNo,x.LastActivityStatusId,x.ProblemCount
//
//                     }).Where(x=>x.TicketId==request.TicketId);
//                     string? ticketLastActivityType = crmLastActivityTypeUtility.GetLastActivityType( crmMstContactCollection.AsQueryable().Select(x => x.LastActivityTypeId).First(),applicationDbContext);
//                     string? ticketLastActivityBy = managementSystemUserUtility.GetSystemUserName(
//                         crmMstContactCollection.AsQueryable().Select(x => x.LastActivityById).FirstOrDefault(),
//                         applicationDbContext);
//                     string? ticketLastActivityStatus = crmLastActivityStatusUtility.GetLastActivityStatus(
//                         crmMstContactCollection.AsQueryable().Select(x => x.LastActivityStatusId).FirstOrDefault(),
//                         applicationDbContext);
//                     string? contactPerson = null;
//                     string? contactId = null;
//                     string? organizationName = null;
//                     string? organizationId = null;
//                     if (crmMstContactCollection.AsQueryable().Select(x => x.ContactPersonId).FirstOrDefault() != null)
//                     {
//                         contactId=crmMstContactCollection.AsQueryable().Select(x => x.ContactPersonId).FirstOrDefault();
//                         contactPerson = crmMstContactPersonUtility.GetContactPerson(contactId, applicationDbContext);
//                     }
//                     else
//                     {
//                         contactPerson = crmMstContactCollection.AsQueryable().Select(x => x.ContactPersonName).FirstOrDefault();
//                     }
//                     if (crmMstContactCollection.AsQueryable().Select(x => x.OrganizationId).FirstOrDefault() != null)
//                     {
//                         organizationId=crmMstContactCollection.AsQueryable().Select(x => x.OrganizationId).FirstOrDefault();
//                         organizationName = crmMstOrganizationUtility.GetOrganizationName(organizationId, applicationDbContext);
//                     }
//                     else
//                     {
//                         organizationName = crmMstContactCollection.AsQueryable().Select(x => x.OrganizationName).FirstOrDefault();
//                     }
//
//                     var contactBasicInfo =  crmMstContactCollection.Select(x => new CrmSupportTicketHeaderDetailDto
//                     {
//                         TicketNo = x.UserTicketCode,
//                         TicketCreateDate = x.TicketCreateDate,
//                         TicketLastActivityDate = x.LastActivityDateTime,
//                         ContactPersonName =!string.IsNullOrEmpty(contactPerson) ? contactPerson : "No contact person  found",
//                         OrganizationName= !string.IsNullOrEmpty(organizationName) ?organizationName: "No organization found",
//                         ContactBookId = x.ContactBookId,
//                         ContactPersonId = x.ContactPersonId,
//                         OrganizationId = x.OrganizationId,
//                         TicketLastActivityType = ticketLastActivityType,
//                         TicketLastActivityBy = ticketLastActivityBy,
//                         ContactNo = x.ContactNo,
//                         TicketLastActivityStatus = ticketLastActivityStatus,
//                         TicketId= x.TicketId,
//                         ProblemCount = x.ProblemCount
//
//                     }).First();
//                     SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
//                     await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext, request.TicketId,
//                         request.UserId,
//                         "TICKET_DASHBOARD_VIEW", "WORK_START",
//                         "DASHBOARD_VIEW",0,session,cancellationToken,request.SessionId);
//                     await supportTicketWorkLogUtilityCommand.CreateUpdateUserWorkLog(applicationDbContext,
//                         request.TicketId,
//                         request.UserId,
//                         "TICKET_DASHBOARD_VIEW", "WORK_START",session,cancellationToken,request.SessionId,
//                         "WORK_START");
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return contactBasicInfo;
//                 }
//                 catch (Exception e)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return null;
//                 }
//
//
//
//             }
//         }
//     }
// }

//
// using System.Globalization;
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Dto.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using MongoDB.Driver;
//
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.DashboardHeader
// {
//     public class SupportTicketDashboardHeaderQuery : IRequest<CrmSupportTicketHeaderDetailDto>
//     {
//         public required string TicketId { get; init; }
//         public required string UserId { get; init; }
//         public required string SessionId { get; init; }
//
//         internal class SupportTicketDashboardHeaderQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             ICacheService cacheService)
//             : IRequestHandler<SupportTicketDashboardHeaderQuery, CrmSupportTicketHeaderDetailDto>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<CrmSupportTicketHeaderDetailDto> Handle(SupportTicketDashboardHeaderQuery request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var systemCheck = new CheckUserSession();
//                     var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.UserId, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return null;
//                         //return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//
//                     var ticketOpenStatus = applicationDbContext.CrmSupportTicket
//                         .AsQueryable().FirstOrDefault(x => x.TicketId == request.TicketId && x.TicketCurrentWorkingStatus == "WORKING" && x.TicketCurrentWorkingBy!=request.UserId);
//                     if (ticketOpenStatus != null)
//                     {
//                         CrmSupportTicketHeaderDetailDto crmSupportTicketHeaderDetailDto =
//                             new CrmSupportTicketHeaderDetailDto();
//                         crmSupportTicketHeaderDetailDto.TicketLastActivityStatus = "WORKING";
//                         crmSupportTicketHeaderDetailDto.TicketNo = ticketOpenStatus.UserTicketCode;
//                         crmSupportTicketHeaderDetailDto.TicketCreateDate =
//                             ticketOpenStatus.TicketCurrentWorkingDateTimeStart;
//                         crmSupportTicketHeaderDetailDto.ContactPersonName = applicationDbContext.MstSystemUser
//                             .AsQueryable()
//                             .Where(x => x.UserId == ticketOpenStatus.TicketCurrentWorkingBy).Select(x => x.FirstName)
//                             .FirstOrDefault();
//                         return crmSupportTicketHeaderDetailDto;
//                     }
//
//                     var ticketTransferStatus = applicationDbContext.CrmSupportTicket
//                         .AsQueryable().Where(x=> x.TicketOwner!=request.UserId && x.TicketOwner!=null)
//                         .FirstOrDefault(x => x.TicketId == request.TicketId);
//                     if (ticketTransferStatus != null)
//                     {
//                         var tickets = await applicationDbContext.CrmSupportTicket
//                             .Find(x => x.TicketId == request.TicketId)
//                             .ToListAsync(cancellationToken);
//                         var myTickets = await applicationDbContext.CrmSupportTicketUserMapping
//                             .Find(x => x.TicketId == request.TicketId)
//                             .ToListAsync(cancellationToken);
//                         var crmUsers = await applicationDbContext.MstSystemUser
//                             .Find(Builders<MstSystemUserEntity>.Filter.Empty)
//                             .ToListAsync(cancellationToken);
//                         var query = from ticketTable in tickets
//                             join myTicket in myTickets
//                                 on ticketTable.TicketTransferReferenceId equals myTicket.TicketMappingId
//                             join crmUserTo in crmUsers
//                                 on myTicket.TicketTransferTo equals crmUserTo.UserId
//                             join crmUserFrom in crmUsers
//                                 on myTicket.TicketTransferBy equals crmUserFrom.UserId
//                             where ticketTable.TicketId == request.TicketId
//                             select new CrmMySupportTicketDetailDto
//                             {
//                                 TicketId = ticketTable.TicketId,
//                                 UserTicketCode = ticketTable.TicketTransferReferenceId,
//                                 TicketCreateDate = myTicket.CreatedOn,
//                                 TicketTransferBy = crmUserFrom.FirstName,
//                                 TicketTransferTo = crmUserTo.FirstName,
//                                 TicketLastActivityType = ticketTable.LastActivityTypeId,
//                                 TicketLastActivityStatus = "TRANSFER",
//                                 TicketPriorityStatus = myTicket.TicketPriorityStatus,
//                                 TicketTransferRemarks = myTicket.TicketTransferRemarks,
//                                 TicketTransferDatetime = myTicket.TicketTransferDatetime,
//                             };
//                         var result =  query.ToList();
//
//                         // var query = from ticket in tickets
//                         //     join myTicket in myTickets on ticket.TicketTransferReferenceId equals myTicket.TicketMappingId
//                         //     join crmUserTo in crmUsers on myTicket.TicketTransferTo equals crmUserTo.UserId
//                         //     join crmUserFrom in crmUsers on myTicket.TicketTransferBy equals crmUserFrom.UserId
//                         //     from crmUserToF in crmUserFrom
//                         //     select new CrmMySupportTicketDetailDto
//                         //     {
//                         //
//                         //         }
//                         //
//
//                         // CrmSupportTicketHeaderDetailDto crmSupportTicketHeaderDetailDto =
//                         //     new CrmSupportTicketHeaderDetailDto();
//                         // crmSupportTicketHeaderDetailDto.TicketLastActivityStatus = "TRANSFER";
//                         // crmSupportTicketHeaderDetailDto.TicketNo = applicationDbContext.CrmSupportTicket.AsQueryable().Where(x=>x.TicketId==request.TicketId).Select(x=>x.UserTicketCode).FirstOrDefault();
//                         // crmSupportTicketHeaderDetailDto.TicketCreateDate =
//                         //     ticketTransferStatus.TicketTransferDatetime;
//                         // crmSupportTicketHeaderDetailDto.TicketLastActivityType =
//                         //     ticketTransferStatus.TicketTransferReason;
//                         // crmSupportTicketHeaderDetailDto.ContactPersonName = applicationDbContext.MstSystemUser
//                         //     .AsQueryable()
//                         //     .Where(x => x.UserId == ticketTransferStatus.TicketOwner).Select(x => x.FirstName)
//                         //     .FirstOrDefault();
//                         // return crmSupportTicketHeaderDetailDto;
//                     }
//
//                     var ticket = applicationDbContext.CrmSupportTicket.AsQueryable()
//                         .Where(x => x.TicketId == request.TicketId)
//                         .Select(x => new
//                         {
//                             x.UserTicketCode,
//                             x.TicketCreateDate,
//                             x.LastActivityDateTime,
//                             x.ContactPersonId,
//                             x.OrganizationId,
//                             x.ContactPersonName,
//                             x.OrganizationName,
//                             x.ContactBookId,
//                             x.LastActivityTypeId,
//                             x.LastActivityById,
//                             x.TicketFirstResponseTime,
//                             x.TicketId,
//                             x.ContactNo,
//                             x.LastActivityStatusId,
//                             x.ProblemCount
//                         })
//                         .FirstOrDefault();
//
//                     if (ticket == null)
//                     {
//                         return null;
//                     }
//
//                     var crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(cacheService);
//                     var managementSystemUserUtility = new ManagementSystemUserUtility();
//                     var crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                     var crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                     var crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//
//                     var ticketLastActivityType = crmLastActivityTypeUtility.GetLastActivityType(ticket.LastActivityTypeId, applicationDbContext);
//                     var ticketLastActivityBy = managementSystemUserUtility.GetSystemUserName(ticket.LastActivityById, applicationDbContext);
//                     var ticketLastActivityStatus = crmLastActivityStatusUtility.GetLastActivityStatus(ticket.LastActivityStatusId, applicationDbContext);
//
//                     var contactPerson = ticket.ContactPersonId != null
//                         ? crmMstContactPersonUtility.GetContactPerson(ticket.ContactPersonId, applicationDbContext)
//                         : ticket.ContactPersonName;
//
//                     var organizationName = ticket.OrganizationId != null
//                         ? crmMstOrganizationUtility.GetOrganizationName(ticket.OrganizationId, applicationDbContext)
//                         : ticket.OrganizationName;
//                     string currentTicketSessionId = Guid.NewGuid().ToString();
//                     var contactBasicInfo = new CrmSupportTicketHeaderDetailDto
//                     {
//                         TicketNo = ticket.UserTicketCode,
//                         TicketCreateDate = ticket.TicketCreateDate,
//                         TicketLastActivityDate = ticket.LastActivityDateTime,
//                         ContactPersonName = !string.IsNullOrEmpty(contactPerson) ? contactPerson : "No contact person found",
//                         OrganizationName = !string.IsNullOrEmpty(organizationName) ? organizationName : "No organization found",
//                         ContactBookId = ticket.ContactBookId,
//                         ContactPersonId = ticket.ContactPersonId,
//                         OrganizationId = ticket.OrganizationId,
//                         TicketLastActivityType = ticketLastActivityType,
//                         TicketLastActivityBy = ticketLastActivityBy,
//                         ContactNo = ticket.ContactNo,
//                         TicketLastActivityStatus = ticketLastActivityStatus,
//                         TicketId = ticket.TicketId,
//                         ProblemCount = ticket.ProblemCount,
//                         CurrentTicketSessionId=currentTicketSessionId,
//                        // TicketLastActivityId=ticket.LastActivityStatusId
//                     };
//
//                     // SupportTicketUserMappingCommand supportTicketUserMappingCommand =
//                     //     new SupportTicketUserMappingCommand();
//                     // await supportTicketUserMappingCommand.CreateTicketMapping(applicationDbContext, request.TicketId,
//                     //     request.UserId, "SYSTEM", "Self Transfer",
//                     //     request.UserId,"NOTHING", session, cancellationToken, "","SELF TRANSFER");
//
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_START", request.TicketId, "WORK_PENDING", "NOT_ASSIGN", ticketLastActivityStatus, ticketLastActivityType);
//
//                     var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                     await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_START",request.TicketId);
//                     // var supportTicketWorkLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
//                     // await supportTicketWorkLogUtilityCommand.TicketWorkLog(applicationDbContext, request.UserId,
//                     //     "TICKET", request.TicketId, "WORK_START",
//                     //     "WORK_START", ticket.LastActivityStatusId??"", ticket.LastActivityTypeId??"", session,
//                     //     cancellationToken,systemSessionDetails);
//                     // await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext, request.TicketId, request.UserId,
//                     //     "TICKET_DASHBOARD_VIEW", "WORK_START", "DASHBOARD_VIEW", 0, session, cancellationToken, request.SessionId);
//                     // await supportTicketWorkLogUtilityCommand.CreateUpdateUserWorkLog(applicationDbContext, request.TicketId, request.UserId,
//                     //     "TICKET_DASHBOARD_VIEW", "WORK_START", session, cancellationToken, request.SessionId, "WORK_START");
//
//                     await session.CommitTransactionAsync(cancellationToken);
//
//                     return contactBasicInfo;
//                 }
//                 catch (Exception)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     throw;
//                 }
//             }
//         }
//     }
// }


//

using AutoMapper;
using AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

//
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.DashboardHeader
// {
//     public class SupportTicketDashboardHeaderQuery : IRequest<CrmSupportTicketHeaderDetailDto>
//     {
//         public required string TicketId { get; init; }
//         public required string UserId { get; init; }
//         public required string SessionId { get; init; }
//
//         internal class SupportTicketDashboardHeaderQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             ICacheService cacheService)
//             : IRequestHandler<SupportTicketDashboardHeaderQuery, CrmSupportTicketHeaderDetailDto>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<CrmSupportTicketHeaderDetailDto> Handle(SupportTicketDashboardHeaderQuery request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var systemCheck = new CheckUserSession();
//                     var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.UserId, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return null;
//                         //return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//
//                     var ticketOpenStatus = applicationDbContext.CrmSupportTicket
//                         .AsQueryable().FirstOrDefault(x => x.TicketId == request.TicketId && x.TicketCurrentWorkingStatus == "WORKING" && x.TicketCurrentWorkingBy!=request.UserId);
//                     if (ticketOpenStatus != null)
//                     {
//                         CrmSupportTicketHeaderDetailDto crmSupportTicketHeaderDetailDto =
//                             new CrmSupportTicketHeaderDetailDto();
//                         crmSupportTicketHeaderDetailDto.TicketLastActivityStatus = "WORKING";
//                         crmSupportTicketHeaderDetailDto.TicketNo = ticketOpenStatus.UserTicketCode;
//                         crmSupportTicketHeaderDetailDto.TicketCreateDate =
//                             ticketOpenStatus.TicketCurrentWorkingDateTimeStart;
//                         crmSupportTicketHeaderDetailDto.ContactPersonName = applicationDbContext.MstSystemUser
//                             .AsQueryable()
//                             .Where(x => x.UserId == ticketOpenStatus.TicketCurrentWorkingBy).Select(x => x.FirstName)
//                             .FirstOrDefault();
//                         return crmSupportTicketHeaderDetailDto;
//                     }
//
//                     var ticketTransferStatus = applicationDbContext.CrmSupportTicket
//                         .AsQueryable().Where(x=> x.TicketOwner!=request.UserId && x.TicketOwner!=null)
//                         .FirstOrDefault(x => x.TicketId == request.TicketId);
//                     if (ticketTransferStatus != null)
//                     {
//                         var tickets = await applicationDbContext.CrmSupportTicket
//                             .Find(x => x.TicketId == request.TicketId)
//                             .ToListAsync(cancellationToken);
//                         var myTickets = await applicationDbContext.CrmSupportTicketUserMapping
//                             .Find(x => x.TicketId == request.TicketId)
//                             .ToListAsync(cancellationToken);
//                         var crmUsers = await applicationDbContext.MstSystemUser
//                             .Find(Builders<MstSystemUserEntity>.Filter.Empty)
//                             .ToListAsync(cancellationToken);
//                         var query = from ticketTable in tickets
//                             join myTicket in myTickets
//                                 on ticketTable.TicketTransferReferenceId equals myTicket.TicketMappingId
//                             join crmUserTo in crmUsers
//                                 on myTicket.TicketTransferTo equals crmUserTo.UserId
//                             join crmUserFrom in crmUsers
//                                 on myTicket.TicketTransferBy equals crmUserFrom.UserId
//                             where ticketTable.TicketId == request.TicketId
//                             select new CrmMySupportTicketDetailDto
//                             {
//                                 TicketId = ticketTable.TicketId,
//                                 UserTicketCode = ticketTable.TicketTransferReferenceId,
//                                 TicketCreateDate = myTicket.CreatedOn,
//                                 TicketTransferBy = crmUserFrom.FirstName,
//                                 TicketTransferTo = crmUserTo.FirstName,
//                                 TicketLastActivityType = ticketTable.LastActivityTypeId,
//                                 TicketLastActivityStatus = "TRANSFER",
//                                 TicketPriorityStatus = myTicket.TicketPriorityStatus,
//                                 TicketTransferRemarks = myTicket.TicketTransferRemarks,
//                                 TicketTransferDatetime = myTicket.TicketTransferDatetime,
//                             };
//                         var result =  query;
//                         return result;
//                     }
//
//                     var ticket = applicationDbContext.CrmSupportTicket.AsQueryable()
//                         .Where(x => x.TicketId == request.TicketId)
//                         .Select(x => new
//                         {
//                             x.UserTicketCode,
//                             x.TicketCreateDate,
//                             x.LastActivityDateTime,
//                             x.ContactPersonId,
//                             x.OrganizationId,
//                             x.ContactPersonName,
//                             x.OrganizationName,
//                             x.ContactBookId,
//                             x.LastActivityTypeId,
//                             x.LastActivityById,
//                             x.TicketFirstResponseTime,
//                             x.TicketId,
//                             x.ContactNo,
//                             x.LastActivityStatusId,
//                             x.ProblemCount
//                         })
//                         .FirstOrDefault();
//
//                     if (ticket == null)
//                     {
//                         return null;
//                     }
//
//                     var crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(cacheService);
//                     var managementSystemUserUtility = new ManagementSystemUserUtility();
//                     var crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                     var crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                     var crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
//
//                     var ticketLastActivityType = crmLastActivityTypeUtility.GetLastActivityType(ticket.LastActivityTypeId, applicationDbContext);
//                     var ticketLastActivityBy = managementSystemUserUtility.GetSystemUserName(ticket.LastActivityById, applicationDbContext);
//                     var ticketLastActivityStatus = crmLastActivityStatusUtility.GetLastActivityStatus(ticket.LastActivityStatusId, applicationDbContext);
//
//                     var contactPerson = ticket.ContactPersonId != null
//                         ? crmMstContactPersonUtility.GetContactPerson(ticket.ContactPersonId, applicationDbContext)
//                         : ticket.ContactPersonName;
//
//                     var organizationName = ticket.OrganizationId != null
//                         ? crmMstOrganizationUtility.GetOrganizationName(ticket.OrganizationId, applicationDbContext)
//                         : ticket.OrganizationName;
//                     string currentTicketSessionId = Guid.NewGuid().ToString();
//                     var contactBasicInfo = new CrmSupportTicketHeaderDetailDto
//                     {
//                         TicketNo = ticket.UserTicketCode,
//                         TicketCreateDate = ticket.TicketCreateDate,
//                         TicketLastActivityDate = ticket.LastActivityDateTime,
//                         ContactPersonName = !string.IsNullOrEmpty(contactPerson) ? contactPerson : "No contact person found",
//                         OrganizationName = !string.IsNullOrEmpty(organizationName) ? organizationName : "No organization found",
//                         ContactBookId = ticket.ContactBookId,
//                         ContactPersonId = ticket.ContactPersonId,
//                         OrganizationId = ticket.OrganizationId,
//                         TicketLastActivityType = ticketLastActivityType,
//                         TicketLastActivityBy = ticketLastActivityBy,
//                         ContactNo = ticket.ContactNo,
//                         TicketLastActivityStatus = ticketLastActivityStatus,
//                         TicketId = ticket.TicketId,
//                         ProblemCount = ticket.ProblemCount,
//                         CurrentTicketSessionId=currentTicketSessionId,
//                        // TicketLastActivityId=ticket.LastActivityStatusId
//                     };
//                     var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
//                     await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_START", request.TicketId, "WORK_PENDING", "NOT_ASSIGN", ticketLastActivityStatus, ticketLastActivityType);
//
//                     var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
//                     await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session, cancellationToken, systemSessionDetails,
//                         request.UserId, "WORK_START",request.TicketId);
//                     await session.CommitTransactionAsync(cancellationToken);
//
//                     return contactBasicInfo;
//                 }
//                 catch (Exception)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     throw;
//                 }
//             }
//         }
//     }
// }


namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.DashboardHeader;

public class SupportTicketDashboardHeaderQuery : IRequest<CrmSupportTicketHeaderDetailDto>
{
    public required string TicketId { get; init; }
    public required string UserId { get; init; }
    public required string SessionId { get; init; }

    internal class SupportTicketDashboardHeaderQueryHandler(
        ICrMDbContext applicationDbContext,
        IMapper mapper,
        ICacheService cacheService)
        : IRequestHandler<SupportTicketDashboardHeaderQuery, CrmSupportTicketHeaderDetailDto>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<CrmSupportTicketHeaderDetailDto> Handle(SupportTicketDashboardHeaderQuery request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            try
            {
                session.StartTransaction();
                var systemCheck = new CheckUserSession();
                var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.UserId, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return null;
                }

                var ticketOpenStatus = applicationDbContext.CrmSupportTicket
                    .AsQueryable()
                    .FirstOrDefault(x => x.TicketId == request.TicketId && x.TicketCurrentWorkingStatus == "WORKING" && x.TicketCurrentWorkingBy != request.UserId);

                if (ticketOpenStatus != null)
                {
                    var crmSupportTicketHeaderDetailDto = new CrmSupportTicketHeaderDetailDto
                    {
                        TicketLastActivityStatus = "TICKET_OPEN",
                        TicketTicketStatusSystemCode="TICKET_OPEN",
                        TicketNo = ticketOpenStatus.UserTicketCode,
                        TicketCreateDate = ticketOpenStatus.TicketCurrentWorkingDateTimeStart,
                        ContactPersonName = applicationDbContext.MstSystemUser
                            .AsQueryable()
                            .Where(x => x.UserId == ticketOpenStatus.TicketCurrentWorkingBy)
                            .Select(x => x.FirstName)
                            .FirstOrDefault()
                    };
                    return crmSupportTicketHeaderDetailDto;
                }

                var ticketTransferStatus = applicationDbContext.CrmSupportTicket
                    .AsQueryable()
                    .Where(x => x.TicketOwner != request.UserId && x.TicketOwner != null && x.TicketTransferSystemCode!="SELF_TRANSFER")
                    .FirstOrDefault(x => x.TicketId == request.TicketId);

                if (ticketTransferStatus != null)
                {
                    var tickets = await applicationDbContext.CrmSupportTicket
                        .Find(x => x.TicketId == request.TicketId)
                        .ToListAsync(cancellationToken);

                    var myTickets = await applicationDbContext.CrmSupportTicketUserMapping
                        .Find(x => x.TicketId == request.TicketId)
                        .ToListAsync(cancellationToken);

                    var crmUsers = await applicationDbContext.MstSystemUser
                        .Find(Builders<MstSystemUserEntity>.Filter.Empty)
                        .ToListAsync(cancellationToken);

                    var query = from ticketTable in tickets
                        join myTicket in myTickets on ticketTable.TicketTransferReferenceId equals myTicket.TicketMappingId
                        join crmUserTo in crmUsers on myTicket.TicketTransferTo equals crmUserTo.UserId
                        join crmUserFrom in crmUsers on myTicket.TicketTransferBy equals crmUserFrom.UserId
                        where ticketTable.TicketId == request.TicketId
                        select new CrmSupportTicketHeaderDetailDto
                        {
                            TicketId = ticketTable.TicketId,
                            TicketNo = ticketTable.UserTicketCode,
                            TicketCreateDate = myTicket.CreatedOn,
                            TicketTransferBy = crmUserFrom.FirstName,
                            TicketTransferTo = crmUserTo.FirstName,
                            TicketLastActivityType = ticketTable.LastActivityTypeId,
                            TicketLastActivityStatus = "TRANSFER",
                            TicketTicketStatusSystemCode="TRANSFER",
                            TicketPriorityStatus = myTicket.TicketPriorityStatus,
                            TicketTransferRemarks = myTicket.TicketTransferRemarks,
                            TicketTransferDatetime = myTicket.TicketTransferDatetime,
                        };

                    // Assuming you want to include these details in the header dto
                    var transferDetail = query.FirstOrDefault();
                    return transferDetail;
                }
                var ticket = applicationDbContext.CrmSupportTicket.AsQueryable()
                    .Where(x => x.TicketId == request.TicketId)
                    .Select(x => new
                    {
                        x.UserTicketCode,
                        x.TicketCreateDate,
                        x.LastActivityDateTime,
                        x.ContactPersonId,
                        x.OrganizationId,
                        x.ContactPersonName,
                        x.OrganizationName,
                        x.ContactBookId,
                        x.LastActivityTypeId,
                        x.LastActivityById,
                        x.TicketFirstResponseTime,
                        x.TicketId,
                        x.ContactNo,
                        x.LastActivityStatusId,
                        x.ProblemCount
                    })
                    .FirstOrDefault();

                if (ticket == null)
                {
                    return null;
                }
                string workLogUniqId=string.Empty;
                SupportTicketUserWorkLogCommand supportTicketUserWorkLogCommand = new SupportTicketUserWorkLogCommand();
                workLogUniqId=await supportTicketUserWorkLogCommand.SupportTicketUserWorkLogTicketOpen(applicationDbContext, session, cancellationToken, systemSessionDetails,ticket.TicketId);
                if (workLogUniqId == "TICKET_ALL_READY_OPEN")
                {
                    var crmSupportTicketHeaderDetailDto = new CrmSupportTicketHeaderDetailDto
                    {
                        TicketLastActivityStatus = "TICKET_OPEN",
                        TicketTicketStatusSystemCode="TICKET_OPEN",
                        TicketNo = ticketOpenStatus.UserTicketCode,
                        TicketCreateDate = ticketOpenStatus.TicketCurrentWorkingDateTimeStart,
                        ContactPersonName = applicationDbContext.MstSystemUser
                            .AsQueryable()
                            .Where(x => x.UserId == ticketOpenStatus.TicketCurrentWorkingBy)
                            .Select(x => x.FirstName)
                            .FirstOrDefault()
                    };
                    return crmSupportTicketHeaderDetailDto;
                }
                else if (workLogUniqId !="")
                {
                      var crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(cacheService);
                var managementSystemUserUtility = new ManagementSystemUserUtility();
                var crmMstContactPersonUtility = new CrmMstContactPersonUtility();
                var crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                var crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();

                var ticketLastActivityType = crmLastActivityTypeUtility.GetLastActivityType(ticket.LastActivityTypeId, applicationDbContext);
                var ticketLastActivityBy = managementSystemUserUtility.GetSystemUserName(ticket.LastActivityById, applicationDbContext);
                var ticketLastActivityStatus = crmLastActivityStatusUtility.GetLastActivityStatus(ticket.LastActivityStatusId, applicationDbContext);

                var contactPerson = ticket.ContactPersonId != null
                    ? crmMstContactPersonUtility.GetContactPerson(ticket.ContactPersonId, applicationDbContext)
                    : ticket.ContactPersonName;

                var organizationName = ticket.OrganizationId != null
                    ? crmMstOrganizationUtility.GetOrganizationName(ticket.OrganizationId, applicationDbContext)
                    : ticket.OrganizationName;
               Boolean serviceStopStatus=false;
               string serviceStopReason=string.Empty;
               if (ticket.OrganizationId != null)
               {
                   var serviceStop = applicationDbContext.ServiceStop.AsQueryable()
                       .Where(x => x.OrganizationId == ticket.OrganizationId).Select(x => new {x.ServiceStopReason,x.ServiceStopRemarks})
                       .FirstOrDefault();
                   if (serviceStop != null)
                   {
                       serviceStopStatus = true;
                       serviceStopReason = serviceStop.ServiceStopReason+" :: "+serviceStop.ServiceStopRemarks;
                   }
               }

               string currentTicketSessionId = Guid.NewGuid().ToString();
                var contactBasicInfo = new CrmSupportTicketHeaderDetailDto
                {
                    TicketNo = ticket.UserTicketCode,
                    TicketCreateDate = ticket.TicketCreateDate,
                    TicketLastActivityDate = ticket.LastActivityDateTime,
                    ContactPersonName = !string.IsNullOrEmpty(contactPerson)
                        ? contactPerson
                        : "No contact person found",
                    OrganizationName = !string.IsNullOrEmpty(organizationName)
                        ? organizationName
                        : "No organization found",
                    ContactBookId = ticket.ContactBookId,
                    ContactPersonId = ticket.ContactPersonId,
                    OrganizationId = ticket.OrganizationId,
                    TicketLastActivityType = ticketLastActivityType,
                    TicketLastActivityBy = ticketLastActivityBy,
                    ContactNo = ticket.ContactNo,
                    TicketLastActivityStatus = ticketLastActivityStatus,
                    TicketId = ticket.TicketId,
                    ProblemCount = ticket.ProblemCount,
                    CurrentTicketSessionId = currentTicketSessionId,
                    TicketTicketStatusSystemCode = ticket.LastActivityStatusId,
                    WorkLogUniqId = workLogUniqId,
                    ServiceStopStatus = serviceStopStatus,
                    ServiceStopReason = serviceStopReason,
                };

                var supportTicketWorkLogCommand = new SupportTicketWorkLogCommand();
                await supportTicketWorkLogCommand.TicketWorkLog(applicationDbContext, session, cancellationToken,
                    systemSessionDetails,
                    request.UserId, "WORK_START", request.TicketId, "WORK_PENDING", "NOT_ASSIGN",
                    ticketLastActivityStatus, ticketLastActivityType);

                var supportTicketWorkingStatusUpdateCommand = new SupportTicketWorkingStatusUpdateCommand();
                await supportTicketWorkingStatusUpdateCommand.UpdateTicketStatus(applicationDbContext, session,
                    cancellationToken, systemSessionDetails,
                    request.UserId, "WORK_START", request.TicketId);
                await session.CommitTransactionAsync(cancellationToken);

                return contactBasicInfo;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                string x = ex.Message;
                await session.AbortTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
