// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Bson;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment;
//
//
//     public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
//     {
//         public string? CreatedBy { get; set; }
//         public string?SessionId { get; set; }
//         internal class
//             AutoTicketAllotmentQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache)
//             : IRequestHandler<AutoTicketAllotmentQuery,ApiResponse<CrmAutoTicketAllotmentDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             private readonly IMemoryCache _cache = cache;
//             public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     SystemSettingsSessionCheckUtility systemCheck = new SystemSettingsSessionCheckUtility();
//                     SystemSessionDetail systemSessionDetails = new SystemSessionDetail();
//                     systemSessionDetails =
//                         systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails != null)
//                     {
//                         string ticketId= string.Empty;
//                     var ticketIdStatusNotAsign=  applicationDbContext.CrmSupportTicket
//                         .AsQueryable().Where(x => x.LastActivityTypeId == "NOT_ASSIGN" && x.TicketCurrentWorkingStatus!="WORKING").Select(x=>x.TicketId).FirstOrDefault();
//                     if (ticketIdStatusNotAsign == null)
//                     {
//                         // var ticketCallNotConnected=  applicationDbContext.CrmSupportTicket
//                         //     .AsQueryable().Where(x => x.LastActivityTypeId == "CALL_NOT_CONNECTED" && x.TicketCurrentWorkingStatus!="WORKING").Select(x=>x.TicketId).FirstOrDefault();
//                         // if (ticketCallNotConnected == null)
//                         // {
//                         //
//                         // }
//                         // else
//                         // {
//                         //     ticketId=ticketCallNotConnected
//                         // }
//                     }
//                     else
//                     {
//                         ticketId = ticketIdStatusNotAsign;
//                     }
//
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         SupportTicketWorkLogUtilityCommand supportTicketWorkLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
//                         if (request.CreatedBy != null)
//                         {
//                             await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(applicationDbContext,
//                                 ticketId,
//                                 request.CreatedBy,
//                                 "TICKET_DASHBOARD_VIEW", "WORK_START",
//                                 "WORK_START", 0,session,cancellationToken,request.SessionId);
//                             await supportTicketWorkLogUtilityCommand.CreateUpdateUserWorkLog(applicationDbContext,
//                                 ticketId,
//                                 request.CreatedBy,
//                                 "TICKET_DASHBOARD_VIEW", "WORK_START",session,cancellationToken,request.SessionId,
//                                 "WORK_START");
//                         }
//                     }
//                     CrmAutoTicketAllotmentDto crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto
//                     {
//                         TicketId = ticketId
//                     };
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto,"SESSION",
//                         "", "SUCCESS");
//
//                     }
//                     else
//                     {
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(null,"SESSION",
//                             "Session is expire", "SESSION_EXPIRE");
//                     }
//                 }
//                 catch (Exception e)
//                 { await session.AbortTransactionAsync(cancellationToken);
//                     return null;
//                 }
//
//             }
//         }
//     }
//
//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment
// {
//     public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
//     {
//         public string? CreatedBy { get; set; }
//         public string? SessionId { get; set; }
//
//         internal class AutoTicketAllotmentQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache)
//             : IRequestHandler<AutoTicketAllotmentQuery, ApiResponse<CrmAutoTicketAllotmentDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//
//             public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//
//                 try
//                 {
//                     var systemCheck = new SystemSettingsSessionCheckUtility();
//                     var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "SESSION", "Session is expired", "SESSION_EXPIRE");
//                     }
//                     var ticketPriority = applicationDbContext.MstSystemUser.AsQueryable()
//                         .Where(x => x.UserId == request.CreatedBy).Select(x => x.SupportActivityStatus).FirstOrDefault();
//                     ticketPriority = ticketPriority.ToList();
//                     string ticketId = string.Empty;
//                     for (int i = 0; i < ticketPriority.Count; i++)
//                     {
//                          ticketId = applicationDbContext.CrmSupportTicket
//                              .AsQueryable()
//                              .Where(x => x.LastActivityTypeId == ticketPriority[i].SupportActivityTypeId && x.TicketCurrentWorkingStatus != "WORKING")
//                              .Select(x => x.TicketId)
//                              .FirstOrDefault()!;
//                     }
//
//
//
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         var supportTicketWorkLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
//                         if (request.CreatedBy != null)
//                         {
//                             await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(
//                                 applicationDbContext,
//                                 ticketId,
//                                 request.CreatedBy,
//                                 "TICKET_DASHBOARD_VIEW",
//                                 "WORK_START",
//                                 "WORK_START",
//                                 0,
//                                 session,
//                                 cancellationToken,
//                                 request.SessionId);
//
//                             await supportTicketWorkLogUtilityCommand.CreateUpdateUserWorkLog(
//                                 applicationDbContext,
//                                 ticketId,
//                                 request.CreatedBy,
//                                 "TICKET_DASHBOARD_VIEW",
//                                 "WORK_START",
//                                 session,
//                                 cancellationToken,
//                                 request.SessionId,
//                                 "WORK_START");
//                         }
//                     }
//
//                     var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "", "SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "ERROR", ex.Message, "FAILURE");
//                 }
//             }
//         }
//     }
//
//     public class ticketPriorityes
//     {
//         public string SupportActivityTypeId { get; set; }
//     }
// }

//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportTicketWorkLog;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment
// {
//     public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
//     {
//         public string? CreatedBy { get; set; }
//         public string? SessionId { get; set; }
//         internal class AutoTicketAllotmentQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache)
//             : IRequestHandler<AutoTicketAllotmentQuery, ApiResponse<CrmAutoTicketAllotmentDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//             public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var systemCheck = new SystemSettingsSessionCheckUtility();
//                     var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "SESSION", "Session is expired", "SESSION_EXPIRE");
//                     }
//
//                     string? ticketId = string.Empty;
//
//                     ticketId = applicationDbContext.CrmSupportTicketUserMapping.AsQueryable().Where(x =>
//                             x.TicketExecutiveId == request.CreatedBy && x.TicketCurrentActivity == "TICKET_TRANSFER" && x.TicketRowStatus!="DEL" && x.TicketTransferSystemCode=="TICKET_TRANSFER")
//                         .Select(x => x.TicketId).FirstOrDefault();
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         var crmAutoTicketAllotmentDtoo = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDtoo, "SESSION", "", "SUCCESS");
//                     }
//                     ticketId = applicationDbContext.CrmSupportTicketUserMapping.AsQueryable().Where(x =>
//                             x.TicketExecutiveId == request.CreatedBy && x.TicketCurrentActivity == "TICKET_TRANSFER" && x.TicketRowStatus!="DEL" && x.TicketTransferSystemCode=="SELF_TRANSFER")
//                         .Select(x => x.TicketId).FirstOrDefault();
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         var crmAutoTicketAllotmentDtoo = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDtoo, "SESSION", "", "SUCCESS");
//                     }
//                     var ticketPriority = applicationDbContext.MstSystemUser
//                         .AsQueryable()
//                         .Where(x => x.UserId == request.CreatedBy)
//                         .Select(x => x.SupportActivityStatus)
//                         .FirstOrDefault()?
//                         .ToList().OrderBy(x=>x.Ranking);
//                       ticketId = ticketPriority?
//                         .Select(priority => applicationDbContext.CrmSupportTicket
//                             .AsQueryable()
//                             .Where(x => x.LastActivityTypeId == priority.SupportActivityTypeId && x.TicketCurrentWorkingStatus != "WORKING")
//                             .Select(x => x.TicketId)
//                             .FirstOrDefault())
//                         .FirstOrDefault(id => !string.IsNullOrEmpty(id))!;
//
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         var supportTicketWorkLogUtilityCommand = new SupportTicketWorkLogUtilityCommand();
//                         if (request.CreatedBy != null)
//                         {
//                            // var ticketDetail = applicationDbContext.CrmSupportTicket
//                            //     .AsQueryable().FirstOrDefault(x => x.TicketId == ticketId);
//                             // await supportTicketWorkLogUtilityCommand.TicketWorkLog(applicationDbContext, request.CreatedBy,
//                             //     "TICKET", ticketId, "WORK_START",
//                             //     "WORK_START",ticketDetail.LastActivityStatusId, ticketDetail.LastActivityTypeId, currentTicketSessionId, session,
//                             //     cancellationToken);
//                             // await supportTicketWorkLogUtilityCommand.CreateUpdateTicketWorkLog(
//                             //     applicationDbContext,
//                             //     ticketId,
//                             //     request.CreatedBy,
//                             //     "TICKET_DASHBOARD_VIEW",
//                             //     "WORK_START",
//                             //     "WORK_START",
//                             //     0,
//                             //     session,
//                             //     cancellationToken,
//                             //     request.SessionId);
//                             //
//                             // await supportTicketWorkLogUtilityCommand.CreateUpdateUserWorkLog(
//                             //     applicationDbContext,
//                             //     ticketId,
//                             //     request.CreatedBy,
//                             //     "TICKET_DASHBOARD_VIEW",
//                             //     "WORK_START",
//                             //     session,
//                             //     cancellationToken,
//                             //     request.SessionId,
//                             //     "WORK_START");
//                         }
//                     }
//
//                     var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "", "SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "ERROR", ex.Message, "FAILURE");
//                 }
//             }
//         }
//     }
// }



// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment
// {
//     public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
//     {
//         public string? CreatedBy { get; set; }
//         public string? SessionId { get; set; }
//
//         internal class AutoTicketAllotmentQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache)
//             : IRequestHandler<AutoTicketAllotmentQuery, ApiResponse<CrmAutoTicketAllotmentDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//
//             public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//
//                 try
//                 {
//                     var systemCheck = new SystemSettingsSessionCheckUtility();
//                     var systemSessionDetails =
//                         systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "SESSION", "Session is expired",
//                             "SESSION_EXPIRE");
//                     }
//                     string? ticketId = GetTicketId(request.CreatedBy, "TICKET_TRANSFER", request.SessionId);
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         return CreateSuccessResponse(ticketId);
//                     }
//
//                     // ticketId = GetTicketId(request.CreatedBy, "SELF_TRANSFER", request.SessionId);
//                     // if (!string.IsNullOrEmpty(ticketId))
//                     // {
//                     //     return CreateSuccessResponse(ticketId);
//                     // }
//
//                     ticketId = GetPriorityTicketId(request.CreatedBy, request.SessionId);
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         return CreateSuccessResponse(ticketId);
//                         // Add necessary logic for supportTicketWorkLogUtilityCommand here if required.
//                     }
//
//                     if (string.IsNullOrEmpty(ticketId))
//                     {
//                         ticketId = "TICKET_NOT_AVAILABLE";
//                         return CreateSuccessResponse(ticketId);
//                         // Add necessary logic for supportTicketWorkLogUtilityCommand here if required.
//                     }
//
//                     var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                     session.CommitTransaction();
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "",
//                         "SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "ERROR", ex.Message, "FAILURE");
//                 }
//             }
//
//             private string? GetTicketId(string? createdBy, string transferSystemCode, string sessionId)
//             {
//                 // if (transferSystemCode == "TICKET_TRANSFER")
//                 // {
//                     return applicationDbContext.CrmSupportTicket
//                         .AsQueryable()
//                         .Where(x => x.TicketOwner == createdBy && x.TicketTransferSystemCode == transferSystemCode &&
//                                     x.LastActivitySessionId != sessionId).
//                         Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                         .Select(x => x.TicketId)
//                         .FirstOrDefault();
//                 // }
//                 // else
//                 // {
//                 //     return applicationDbContext.CrmSupportTicket
//                 //         .AsQueryable()
//                 //         .Where(x => x.TicketOwner != createdBy && x.TicketTransferSystemCode == transferSystemCode &&
//                 //                     x.LastActivitySessionId != sessionId)
//                 //         .Select(x => x.TicketId)
//                 //         .FirstOrDefault();
//                 // }
//             }
//
//             private string? GetPriorityTicketId(string? createdBy, string sessionId)
//             {
//                 var ticketPriority = applicationDbContext.MstSystemUser
//                     .AsQueryable()
//                     .Where(x => x.UserId == createdBy)
//                     .Select(x => x.SupportActivityStatus)
//                     .FirstOrDefault()?
//                     .OrderBy(x => x.Ranking)
//                     .Select(priority => priority.SupportActivityTypeId)
//                     .ToList();
//                 string ticketId = string.Empty;
//                 foreach (var priority in ticketPriority)
//                 {
//                     // if (priority == "TICKET_TRANSFER")
//                     // {
//                     //     var ticketWithSkip = applicationDbContext.CrmSupportTicket
//                     //         .AsQueryable()
//                     //         .Where(x => x.LastActivityTypeId.Contains(priority)
//                     //                     && x.TicketCurrentWorkingStatus != "WORKING" &&
//                     //                     x.LastActivitySessionId != sessionId && x.TicketOwner == createdBy
//                     //             // && x.LastActivitySessionId != sessionId
//                     //         )
//                     //         .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                     //         .Select(x => x.TicketId)
//                     //         .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//                     //
//                     //     if (string.IsNullOrEmpty(ticketWithSkip))
//                     //     {
//                     //         // If no ticket with "TICKET_SKIP" found, query for tickets without "TICKET_SKIP"
//                     //         var fallbackTicket = applicationDbContext.CrmSupportTicket
//                     //             .AsQueryable()
//                     //             .Where(x => x.LastActivityTypeId.Contains(priority)
//                     //                         && x.TicketCurrentWorkingStatus != "WORKING" &&
//                     //                         x.LastActivitySessionId != sessionId && x.TicketOwner == createdBy
//                     //             )
//                     //             .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                     //             .Select(x => x.TicketId)
//                     //             .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//                     //         if (fallbackTicket != null) ticketId = fallbackTicket.ToString();
//                     //         //return fallbackTicket;
//                     //     }
//                     //     if (ticketWithSkip != null) ticketId = ticketWithSkip.ToString();
//                     // }
//                     // else
//                     // {
//                         var ticketWithSkip = applicationDbContext.CrmSupportTicket
//                             .AsQueryable()
//                             .Where(x => x.LastActivityTypeId.Contains(priority)
//                                         && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                         x.LastActivitySessionId != sessionId
//                                 // && x.LastActivitySessionId != sessionId
//                             ).
//                         Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                             .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                             .Select(x => x.TicketId)
//                             .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//
//                         if (string.IsNullOrEmpty(ticketWithSkip))
//                         {
//                             // If no ticket with "TICKET_SKIP" found, query for tickets without "TICKET_SKIP"
//                             var fallbackTicket = applicationDbContext.CrmSupportTicket
//                                 .AsQueryable()
//                                 .Where(x => x.LastActivityTypeId.Contains(priority)
//                                             && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                             x.LastActivitySessionId != sessionId
//                                 )
//                                 .  Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                                 .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                                 .Select(x => x.TicketId)
//                                 .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//                             if (fallbackTicket != null) ticketId = fallbackTicket.ToString();
//                             //return fallbackTicket;
//                         }
//                         if (ticketWithSkip != null) ticketId = ticketWithSkip.ToString();
//                     //}
//
//
//                     //return ticketWithSkip;
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         break;
//                     }
//                 }
//                 if (!string.IsNullOrEmpty(ticketId))
//                 {
//                     return ticketId;
//                 }
//                 // if (ticketPriority.Any())
//                 // {
//                 //     // Query for tickets with "TICKET_SKIP" first
//                 //
//                 //
//                 // }
//
//                 return null;
//             }
//
//             private ApiResponse<CrmAutoTicketAllotmentDto> CreateSuccessResponse(string ticketId)
//             {
//                 var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                 return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "",
//                     "SUCCESS");
//             }
//
//         }
//     }
// }
//
//



//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment
// {
//     public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
//     {
//         public string? CreatedBy { get; set; }
//         public string? SessionId { get; set; }
//
//         internal class AutoTicketAllotmentQueryHandler(
//             ICrMDbContext applicationDbContext,
//             IMapper mapper,
//             IMemoryCache cache)
//             : IRequestHandler<AutoTicketAllotmentQuery, ApiResponse<CrmAutoTicketAllotmentDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//
//             public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request,
//                 CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//
//                 try
//                 {
//                     var systemCheck = new SystemSettingsSessionCheckUtility();
//                     var systemSessionDetails =
//                         systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "SESSION", "Session is expired",
//                             "SESSION_EXPIRE");
//                     }
//
//
//                     string? ticketId = string.Empty;
//
//
//                     // ticketId = GetTicketId(request.CreatedBy, "SELF_TRANSFER", request.SessionId);
//                     // if (!string.IsNullOrEmpty(ticketId))
//                     // {
//                     //     return CreateSuccessResponse(ticketId);
//                     // }
//
//                     ticketId = GetPriorityTicketId(request.CreatedBy, request.SessionId);
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         return CreateSuccessResponse(ticketId);
//                         // Add necessary logic for supportTicketWorkLogUtilityCommand here if required.
//                     }
//
//                     if (string.IsNullOrEmpty(ticketId))
//                     {
//                         ticketId = "TICKET_NOT_AVAILABLE";
//                         return CreateSuccessResponse(ticketId);
//                         // Add necessary logic for supportTicketWorkLogUtilityCommand here if required.
//                     }
//
//                     var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                     session.CommitTransaction();
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "",
//                         "SUCCESS");
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "ERROR", ex.Message, "FAILURE");
//                 }
//             }
//
//
//
//             private string? GetPriorityTicketId(string? createdBy, string sessionId)
//             {
//                 var ticketPriorityes = applicationDbContext.MstSystemUser
//                     .AsQueryable()
//                     .Where(x => x.UserId == createdBy)
//                     .Select(x => x.SupportActivityStatuss)
//                     .FirstOrDefault();
//
//                 if (ticketPriorityes.PriorityTicketTransferStatus == true)
//                 {
//                     // string? ticketId = GetTicketId(request.CreatedBy, "TICKET_TRANSFER", request.SessionId);
//                     // if (!string.IsNullOrEmpty(ticketId))
//                     // {
//                     //     return CreateSuccessResponse(ticketId);
//                     // }
//                 }
//                 if(ticketPriorityes is { PriorityShuffleSelfStatus: true, PriorityShuffleSelfDetail: not null })
//                 {
//                     var priorityShuffleDetail =
//                         ticketPriorityes.PriorityShuffleSelfDetail.ToList().OrderBy(x => x.ShuffleIndex).ThenBy(x=>x.Ranking) ?? throw new ArgumentNullException("ticketPriorityes.PriorityShuffleSelfDetail.ToList().OrderBy(x => x.ShuffleIndex).ThenBy(x=>x.Ranking)");
//                     foreach (var priorityShuffle in priorityShuffleDetail)
//                     {
//                         string ShuffleTicketId = string.Empty;
//                         var priorityLogStatus = applicationDbContext.CrmSupportPriorityLog
//                             .AsQueryable().FirstOrDefault(x => x.UserId == createdBy);
//                         if (priorityLogStatus != null)
//                         {
//                             int currentCount =Convert.ToInt16(priorityLogStatus.CurrentCount);
//                             if (currentCount == priorityLogStatus.Count)
//                             {
//                                 var filter = Builders<CrmSupportPriorityLogEntity>.Filter.Eq(x => x.UserId, createdBy);
//                                 var oldPriorityLog =  applicationDbContext.CrmSupportPriorityLog.Find(filter).FirstOrDefaultAsync();
//                                 var updatePriorityLog = Builders<CrmSupportPriorityLogEntity>.Update
//                                     .Set(x => x.Count, priorityShuffle.Count)
//                                     .Set(x => x.ActivityTypeId, priorityShuffle.SupportActivityTypeId)
//                                     .Set(x => x.CurrentCount, 1)
//                                     .Set(x => x.ShuffleIndex, priorityShuffle.ShuffleIndex);
//                                 applicationDbContext.CrmSupportPriorityLog.UpdateOne(filter,
//                                     updatePriorityLog);
//                                 string priority = priorityShuffle.SupportActivityTypeId;
//
//                                                         var ticketWithSkip = applicationDbContext.CrmSupportTicket
//                             .AsQueryable()
//                             .Where(x => x.LastActivityTypeId.Contains(priority)
//                                         && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                         x.LastActivitySessionId != sessionId
//                                 // && x.LastActivitySessionId != sessionId
//                             ).
//                         Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                             .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                             .Select(x => x.TicketId)
//                             .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//
//                         if (string.IsNullOrEmpty(ticketWithSkip))
//                         {
//                             // If no ticket with "TICKET_SKIP" found, query for tickets without "TICKET_SKIP"
//                             var fallbackTicket = applicationDbContext.CrmSupportTicket
//                                 .AsQueryable()
//                                 .Where(x => x.LastActivityTypeId.Contains(priority)
//                                             && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                             x.LastActivitySessionId != sessionId
//                                 )
//                                 .  Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                                 .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                                 .Select(x => x.TicketId)
//                                 .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//                             if (fallbackTicket != null) ShuffleTicketId = fallbackTicket.ToString();
//                             //return fallbackTicket;
//                         }
//                         if (ticketWithSkip != null) ShuffleTicketId = ticketWithSkip.ToString();
//                     //return ticketWithSkip;
//                     if (!string.IsNullOrEmpty(ShuffleTicketId))
//                     {
//                         break;
//                     }
//                             }
//                             else
//                             {
//                                 string priority = priorityShuffle.SupportActivityTypeId;
//                                 int currentCounts =Convert.ToInt16(priorityLogStatus.CurrentCount)+1;
//                                 var filter = Builders<CrmSupportPriorityLogEntity>.Filter.Eq(x => x.UserId, createdBy);
//                                 var oldPriorityLog =  applicationDbContext.CrmSupportPriorityLog.Find(filter).FirstOrDefaultAsync();
//                                 var updatePriorityLog = Builders<CrmSupportPriorityLogEntity>.Update
//                                     //.Set(x => x.Count, priorityShuffle.Count);
//                                     // .Set(x => x.ActivityTypeId, priorityShuffle.SupportActivityTypeId)
//                                     .Set(x => x.CurrentCount, currentCounts);
//                                     // .Set(x => x.ShuffleIndex, priorityShuffle.ShuffleIndex);
//                                 applicationDbContext.CrmSupportPriorityLog.UpdateOne(filter,
//                                     updatePriorityLog);
//
//                                  var ticketWithSkip = applicationDbContext.CrmSupportTicket
//                             .AsQueryable()
//                             .Where(x => x.LastActivityTypeId.Contains(priority)
//                                         && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                         x.LastActivitySessionId != sessionId
//                                 // && x.LastActivitySessionId != sessionId
//                             ).
//                         Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                             .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                             .Select(x => x.TicketId)
//                             .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//
//                         if (string.IsNullOrEmpty(ticketWithSkip))
//                         {
//                             // If no ticket with "TICKET_SKIP" found, query for tickets without "TICKET_SKIP"
//                             var fallbackTicket = applicationDbContext.CrmSupportTicket
//                                 .AsQueryable()
//                                 .Where(x => x.LastActivityTypeId.Contains(priority)
//                                             && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                             x.LastActivitySessionId != sessionId
//                                 )
//                                 .  Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                                 .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                                 .Select(x => x.TicketId)
//                                 .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//                             if (fallbackTicket != null) ShuffleTicketId = fallbackTicket.ToString();
//                             //return fallbackTicket;
//                         }
//                         if (ticketWithSkip != null) ShuffleTicketId = ticketWithSkip.ToString();
//                     //return ticketWithSkip;
//                     if (!string.IsNullOrEmpty(ShuffleTicketId))
//                     {
//                         break;
//                     }
//                             }
//
//                         }
//                         else
//                         {
//                             CrmSupportPriorityLogEntity crmSupportPriorityLogEntity = new CrmSupportPriorityLogEntity
//                             {
//                                 PriorityLogId = Guid.NewGuid().ToString(),
//                                 UserId = createdBy,
//                                 ActivityTypeId = priorityShuffle.SupportActivityTypeId,
//                                 ShuffleIndex = priorityShuffle.ShuffleIndex,
//                                 CurrentCount = 1,
//                                 Count = priorityShuffle.Count
//                             };
//                             applicationDbContext.CrmSupportPriorityLog.InsertOne(crmSupportPriorityLogEntity);
//                         }
//
//                     }
//                 }
//
//
//                 var ticketPriority = applicationDbContext.MstSystemUser
//                     .AsQueryable()
//                     .Where(x => x.UserId == createdBy)
//                     .Select(x => x.SupportActivityStatus)
//                     .FirstOrDefault()?
//                     .OrderBy(x => x.Ranking)
//                     .Select(priority => priority.SupportActivityTypeId)
//                     .ToList();
//                 string ticketId = string.Empty;
//                 foreach (var priority in ticketPriority)
//                 {
//                         var ticketWithSkip = applicationDbContext.CrmSupportTicket
//                             .AsQueryable()
//                             .Where(x => x.LastActivityTypeId.Contains(priority)
//                                         && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                         x.LastActivitySessionId != sessionId
//                                 // && x.LastActivitySessionId != sessionId
//                             ).
//                         Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                             .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                             .Select(x => x.TicketId)
//                             .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//
//                         if (string.IsNullOrEmpty(ticketWithSkip))
//                         {
//                             // If no ticket with "TICKET_SKIP" found, query for tickets without "TICKET_SKIP"
//                             var fallbackTicket = applicationDbContext.CrmSupportTicket
//                                 .AsQueryable()
//                                 .Where(x => x.LastActivityTypeId.Contains(priority)
//                                             && x.TicketCurrentWorkingStatus != "WORKING" &&
//                                             x.LastActivitySessionId != sessionId
//                                 )
//                                 .  Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                                 .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                                 .Select(x => x.TicketId)
//                                 .FirstOrDefault(id => !string.IsNullOrEmpty(id));
//                             if (fallbackTicket != null) ticketId = fallbackTicket.ToString();
//                             //return fallbackTicket;
//                         }
//                         if (ticketWithSkip != null) ticketId = ticketWithSkip.ToString();
//                     //return ticketWithSkip;
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         break;
//                     }
//                 }
//                 return !string.IsNullOrEmpty(ticketId) ? ticketId : null;
//             }
//
//             private ApiResponse<CrmAutoTicketAllotmentDto> CreateSuccessResponse(string ticketId)
//             {
//                 var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                 return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "",
//                     "SUCCESS");
//             }
//
//         }
//     }
// }
//
//
//
//
// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment
// {
//     public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
//     {
//         public string? CreatedBy { get; set; }
//         public string? SessionId { get; set; }
//
//         internal class AutoTicketAllotmentQueryHandler(ICrMDbContext context, IMapper mapper, IMemoryCache cache)
//             : IRequestHandler<AutoTicketAllotmentQuery, ApiResponse<CrmAutoTicketAllotmentDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private readonly IMemoryCache _cache = cache;
//
//             public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(context.ConnectionStrings);
//                 using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var systemCheck = new SystemSettingsSessionCheckUtility();
//                     var sessionDetails = systemCheck.CheckSystemSession(context, request.CreatedBy, request.SessionId);
//                     if (sessionDetails == null)
//                     {
//                         return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "SESSION", "Session is expired", "SESSION_EXPIRE");
//                     }
//                     var ticketId = GetPriorityTicketId(request.CreatedBy, request.SessionId) ?? "TICKET_NOT_AVAILABLE";
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return CreateSuccessResponse(ticketId);
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "ERROR", ex.Message, "FAILURE");
//                 }
//             }
//
//             private string? GetPriorityTicketId(string? createdBy, string sessionId)
// {
//     var ticketPriorities = context.MstSystemUser
//         .AsQueryable()
//         .Where(x => x.UserId == createdBy)
//         .Select(x => x.SupportActivityStatuss)
//         .FirstOrDefault();
//
//     if (ticketPriorities?.PriorityTicketTransferStatus == true)
//     {
//         // Logic for "TICKET_TRANSFER" can be added here if needed
//         return context.CrmSupportTicket
//                          .AsQueryable()
//                          .Where(x => x.TicketOwner == createdBy && x.TicketTransferSystemCode == "TICKET_TRANSFER" &&
//                                      x.LastActivitySessionId != sessionId).
//                          Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                          .Select(x => x.TicketId)
//                          .FirstOrDefault();
//     }
//     if (ticketPriorities is { PriorityShuffleSelfStatus: true, PriorityShuffleSelfDetail: not null })
//     {
//         while (true) // Loop to retry if ticketId is null
//         {
//             var shuffleIndexCounter = context.CrmSupportPriorityLog
//                 .AsQueryable()
//                 .FirstOrDefault(x => x.UserId == createdBy);
//             int shuffleIndexStart = 0;
//             if (shuffleIndexCounter == null)
//             {
//                 shuffleIndexStart++;
//             }
//             else if (shuffleIndexCounter.CurrentCount >= shuffleIndexCounter.Count)
//             {
//                 shuffleIndexStart = shuffleIndexCounter?.ShuffleIndex ?? 1;
//                 shuffleIndexStart++;
//             }
//             var shuffleDetails = ticketPriorities.PriorityShuffleSelfDetail
//                 .Where(x => x.ShuffleIndex == shuffleIndexStart)
//                 .OrderBy(x => x.ShuffleIndex)
//                 .ToList();
//             if (!shuffleDetails.Any())
//             {
//                 shuffleIndexStart = 1;
//                 shuffleDetails = ticketPriorities.PriorityShuffleSelfDetail
//                     .Where(x => x.ShuffleIndex == shuffleIndexStart)
//                     .OrderBy(x => x.ShuffleIndex)
//                     .ToList();
//             }
//             foreach (var ticketId in shuffleDetails
//                 .Select(shuffle => ProcessShuffleDetail(createdBy, shuffle, sessionId))
//                 .Where(ticketId => !string.IsNullOrEmpty(ticketId)))
//             {
//                 if (ticketId != null)
//                 {
//                     return ticketId; // Return the ticket ID if found
//                 }
//             }
//             // If a valid ticketId wasn't found, continue to the next shuffle index
//             shuffleIndexStart++;
//         }
//     }
//     return null;
// }
//
//             // private string? GetPriorityTicketId(string? createdBy, string sessionId)
//             // {
//             //     var ticketPriorities = context.MstSystemUser
//             //         .AsQueryable()
//             //         .Where(x => x.UserId == createdBy)
//             //         .Select(x => x.SupportActivityStatuss)
//             //         .FirstOrDefault();
//             //
//             //     if (ticketPriorities?.PriorityTicketTransferStatus == true)
//             //     {
//             //         // Logic for "TICKET_TRANSFER" can be added here if needed
//             //     }
//             //
//             //     if (ticketPriorities is { PriorityShuffleSelfStatus: true, PriorityShuffleSelfDetail: not null })
//             //     {
//             //         var shuffleIndexCounter = context.CrmSupportPriorityLog
//             //             .AsQueryable()
//             //             .FirstOrDefault(x => x.UserId == createdBy);
//             //         EVEN:
//             //         int shuffleIndexStart = shuffleIndexCounter?.ShuffleIndex ?? 1;
//             //
//             //         if (shuffleIndexCounter != null && shuffleIndexCounter.CurrentCount >= shuffleIndexCounter.Count)
//             //         {
//             //             shuffleIndexStart++;
//             //         }
//             //
//             //         var shuffleDetails = ticketPriorities.PriorityShuffleSelfDetail
//             //             .Where(x => x.ShuffleIndex == shuffleIndexStart)
//             //             .OrderBy(x => x.ShuffleIndex)
//             //             .ToList();
//             //
//             //         if (!shuffleDetails.Any())
//             //         {
//             //             shuffleIndexStart = 1;
//             //             shuffleDetails = ticketPriorities.PriorityShuffleSelfDetail
//             //                 .Where(x => x.ShuffleIndex == shuffleIndexStart)
//             //                 .OrderBy(x => x.ShuffleIndex)
//             //                 .ToList();
//             //         }
//             //
//             //         foreach (var ticketId in shuffleDetails.Select(shuffle => ProcessShuffleDetail(createdBy, shuffle, sessionId))
//             //                      .Where(ticketId => !string.IsNullOrEmpty(ticketId)))
//             //         {
//             //             if (ticketId != null)
//             //             {
//             //                 return ticketId;
//             //
//             //             }
//             //             else
//             //             {
//             //                 goto EVEN;
//             //             }
//             //
//             //
//             //         }
//             //     }
//             //
//             //     return null;
//             //     //return GetTicketByPriority(createdBy, sessionId);
//             // }
//
//             private string? ProcessShuffleDetail(string? createdBy, priorityShuffleSelfDetail shuffle, string sessionId)
//             {
//                 var priorityLogStatus = context.CrmSupportPriorityLog.AsQueryable().FirstOrDefault(x => x.UserId == createdBy);
//                 string ticketId=FindTicketWithPriority(shuffle.SupportActivityTypeId, sessionId);
//                 // if (ticketId != null)
//                 // {
//                     if (priorityLogStatus == null)
//                     {
//                         InsertNewPriorityLog(createdBy, shuffle);
//                     }
//                     else if (priorityLogStatus.CurrentCount >= priorityLogStatus.Count)
//                     {
//                         UpdatePriorityLog(priorityLogStatus, shuffle);
//                     }
//                     else
//                     {
//                         IncrementPriorityLogCount(priorityLogStatus);
//                     }
//                 //}
//
//                 return ticketId;
//                 //return FindTicketWithPriority(shuffle.SupportActivityTypeId, sessionId);
//             }
//
//             private void InsertNewPriorityLog(string? createdBy, priorityShuffleSelfDetail shuffle)
//             {
//                 var newLog = new CrmSupportPriorityLogEntity
//                 {
//                     PriorityLogId = Guid.NewGuid().ToString(),
//                     UserId = createdBy,
//                     ActivityTypeId = shuffle.SupportActivityTypeId,
//                     ShuffleIndex = shuffle.ShuffleIndex,
//                     CurrentCount = 1,
//                     Count = shuffle.Count
//                 };
//                 context.CrmSupportPriorityLog.InsertOne(newLog);
//             }
//
//             private void UpdatePriorityLog(CrmSupportPriorityLogEntity priorityLogStatus, priorityShuffleSelfDetail shuffle)
//             {
//                 var filter = Builders<CrmSupportPriorityLogEntity>.Filter.Eq(x => x.UserId, priorityLogStatus.UserId);
//                 var update = Builders<CrmSupportPriorityLogEntity>.Update
//                     .Set(x => x.Count, shuffle.Count)
//                     .Set(x => x.ActivityTypeId, shuffle.SupportActivityTypeId)
//                     .Set(x => x.CurrentCount, 1)
//                     .Set(x => x.ShuffleIndex, shuffle.ShuffleIndex);
//                 context.CrmSupportPriorityLog.UpdateOne(filter, update);
//             }
//
//             private void IncrementPriorityLogCount(CrmSupportPriorityLogEntity priorityLogStatus)
//             {
//                 var filter = Builders<CrmSupportPriorityLogEntity>.Filter.Eq(x => x.UserId, priorityLogStatus.UserId);
//                // int currentCounts =Convert.ToInt16(priorityLogStatus.CurrentCount)+1;
//                 var update = Builders<CrmSupportPriorityLogEntity>.Update
//                     .Inc(x => x.CurrentCount, 1);
//                 context.CrmSupportPriorityLog.UpdateOne(filter, update);
//             }
//
//             private string? FindTicketWithPriority(string priority, string sessionId)
//             {
//                 var ticketWithSkip = context.CrmSupportTicket
//                     .AsQueryable()
//                     .Where(x => x.LastActivityTypeId.Contains(priority) &&
//                                 x.TicketCurrentWorkingStatus != "WORKING" &&
//                                 x.LastActivitySessionId != sessionId &&
//                                 (x.LastActivitySystemStatusId != "TICKET_CLOSE" && x.LastActivitySystemStatusId != "TICKET_SOLVED"))
//                     .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                     .Select(x => x.TicketId)
//                     .FirstOrDefault();
//
//                 if (string.IsNullOrEmpty(ticketWithSkip))
//                 {
//                     var fallbackTicket = context.CrmSupportTicket
//                         .AsQueryable()
//                         .Where(x => x.LastActivityTypeId.Contains(priority) &&
//                                     x.TicketCurrentWorkingStatus != "WORKING" &&
//                                     x.LastActivitySessionId != sessionId &&
//                                     (x.LastActivitySystemStatusId != "TICKET_CLOSE" && x.LastActivitySystemStatusId != "TICKET_SOLVED"))
//                         .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
//                         .Select(x => x.TicketId)
//                         .FirstOrDefault();
//                     return fallbackTicket;
//                 }
//
//                 return ticketWithSkip;
//             }
//
//             private string? GetTicketByPriority(string? createdBy, string sessionId)
//             {
//                 var ticketPriorities = context.MstSystemUser
//                     .AsQueryable()
//                     .Where(x => x.UserId == createdBy)
//                     .SelectMany(x => x.SupportActivityStatus)
//                     .OrderBy(x => x.Ranking)
//                     .Select(priority => priority.SupportActivityTypeId)
//                     .ToList();
//
//                 foreach (var priority in ticketPriorities)
//                 {
//                     var ticketId = FindTicketWithPriority(priority, sessionId);
//                     if (!string.IsNullOrEmpty(ticketId))
//                     {
//                         return ticketId;
//                     }
//                 }
//
//                 return null;
//             }
//
//             private ApiResponse<CrmAutoTicketAllotmentDto> CreateSuccessResponse(string ticketId)
//             {
//                 var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
//                 return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "", "SUCCESS");
//             }
//
//             private string? GetTicketId(string? createdBy, string transferSystemCode, string sessionId)
//              {
//                  return context.CrmSupportTicket
//                          .AsQueryable()
//                          .Where(x => x.TicketOwner == createdBy && x.TicketTransferSystemCode == transferSystemCode && x.LastActivitySessionId != sessionId).
//                          Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
//                          .Select(x => x.TicketId)
//                          .FirstOrDefault();
//              }
//         }
//     }
// }





using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment
{
    public class AutoTicketAllotmentQuery : IRequest<ApiResponse<CrmAutoTicketAllotmentDto>>
    {
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }

        internal class AutoTicketAllotmentQueryHandler(ICrMDbContext context, IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AutoTicketAllotmentQuery, ApiResponse<CrmAutoTicketAllotmentDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;

            public async Task<ApiResponse<CrmAutoTicketAllotmentDto>> Handle(AutoTicketAllotmentQuery request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(context.ConnectionStrings);
                using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var systemCheck = new SystemSettingsSessionCheckUtility();
                    var sessionDetails = systemCheck.CheckSystemSession(context, request.CreatedBy, request.SessionId);
                    if (sessionDetails == null)
                    {
                        return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "SESSION", "Session is expired", "SESSION_EXPIRE");
                    }
                    var ticketId = GetPriorityTicketId(request.CreatedBy, request.SessionId) ?? "TICKET_NOT_AVAILABLE";
                    await session.CommitTransactionAsync(cancellationToken);
                    return CreateSuccessResponse(ticketId);
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<CrmAutoTicketAllotmentDto>(null, "ERROR", ex.Message, "FAILURE");
                }
            }

            private string? GetPriorityTicketId(string? createdBy, string sessionId)
            {
    var ticketPriorities = context.MstSystemUser
        .AsQueryable()
        .Where(x => x.UserId == createdBy)
        .Select(x => x.SupportActivityStatuss)
        .FirstOrDefault();
    if (ticketPriorities?.HighPriorityTicketTransferStatus == true)
    {
        // Logic for "TICKET_TRANSFER" can be added here if needed
        string? ticketId = GetHighPriority( "HIGH_PRIORITY", sessionId);

        if (!string.IsNullOrEmpty(ticketId))
        {
            return ticketId;
        }
    }
    if (ticketPriorities?.PriorityTicketTransferStatus == true)
    {
        // Logic for "TICKET_TRANSFER" can be added here if needed
        string? ticketId = GetTicketId(createdBy, "TICKET_TRANSFER", sessionId);

                    if (!string.IsNullOrEmpty(ticketId))
                    {
                        return ticketId;
                    }
    }
    if (ticketPriorities is { PriorityShuffleSelfStatus: true, PriorityShuffleSelfDetail: not null })
    {
        while (true) // Loop to retry if ticketId is null
        {
            var shuffleIndexCounter = context.CrmSupportPriorityLog
                .AsQueryable()
                .FirstOrDefault(x => x.UserId == createdBy);
            int shuffleIndexStart = 0;
            if (shuffleIndexCounter == null)
            {
                shuffleIndexStart++;
            }
            else if (shuffleIndexCounter.CurrentCount >= shuffleIndexCounter.Count)
            {
                shuffleIndexStart = shuffleIndexCounter?.ShuffleIndex ?? 1;
                shuffleIndexStart++;
            }
            var shuffleDetails = ticketPriorities.PriorityShuffleSelfDetail
                .Where(x => x.ShuffleIndex == shuffleIndexStart)
                .OrderBy(x => x.ShuffleIndex)
                .ToList();
            if (!shuffleDetails.Any())
            {
                shuffleIndexStart = 1;
                shuffleDetails = ticketPriorities.PriorityShuffleSelfDetail
                    .Where(x => x.ShuffleIndex == shuffleIndexStart)
                    .OrderBy(x => x.ShuffleIndex)
                    .ToList();
            }
            foreach (var ticketId in shuffleDetails
                .Select(shuffle => ProcessShuffleDetail(createdBy, shuffle, sessionId))
                .Where(ticketId => !string.IsNullOrEmpty(ticketId)))
            {
                if (ticketId != null)
                {
                    return ticketId; // Return the ticket ID if found
                }
            }
            // If a valid ticketId wasn't found, continue to the next shuffle index
            shuffleIndexStart++;
        }
    }
    return null;
}
            private string? ProcessShuffleDetail(string? createdBy, priorityShuffleSelfDetail shuffle, string sessionId)
            {
                var priorityLogStatus = context.CrmSupportPriorityLog.AsQueryable().FirstOrDefault(x => x.UserId == createdBy);
                string ticketId=FindTicketWithPriority(shuffle.SupportActivityTypeId, sessionId);
                // if (ticketId != null)
                // {
                    if (priorityLogStatus == null)
                    {
                        InsertNewPriorityLog(createdBy, shuffle);
                    }
                    else if (priorityLogStatus.CurrentCount >= priorityLogStatus.Count)
                    {
                        UpdatePriorityLog(priorityLogStatus, shuffle);
                    }
                    else
                    {
                        IncrementPriorityLogCount(priorityLogStatus);
                    }
                //}

                return ticketId;
                //return FindTicketWithPriority(shuffle.SupportActivityTypeId, sessionId);
            }

            private void InsertNewPriorityLog(string? createdBy, priorityShuffleSelfDetail shuffle)
            {
                var newLog = new CrmSupportPriorityLogEntity
                {
                    PriorityLogId = Guid.NewGuid().ToString(),
                    UserId = createdBy,
                    ActivityTypeId = shuffle.SupportActivityTypeId,
                    ShuffleIndex = shuffle.ShuffleIndex,
                    CurrentCount = 1,
                    Count = shuffle.Count
                };
                context.CrmSupportPriorityLog.InsertOne(newLog);
            }

            private void UpdatePriorityLog(CrmSupportPriorityLogEntity priorityLogStatus, priorityShuffleSelfDetail shuffle)
            {
                var filter = Builders<CrmSupportPriorityLogEntity>.Filter.Eq(x => x.UserId, priorityLogStatus.UserId);
                var update = Builders<CrmSupportPriorityLogEntity>.Update
                    .Set(x => x.Count, shuffle.Count)
                    .Set(x => x.ActivityTypeId, shuffle.SupportActivityTypeId)
                    .Set(x => x.CurrentCount, 1)
                    .Set(x => x.ShuffleIndex, shuffle.ShuffleIndex);
                context.CrmSupportPriorityLog.UpdateOne(filter, update);
            }

            private void IncrementPriorityLogCount(CrmSupportPriorityLogEntity priorityLogStatus)
            {
                var filter = Builders<CrmSupportPriorityLogEntity>.Filter.Eq(x => x.UserId, priorityLogStatus.UserId);
               // int currentCounts =Convert.ToInt16(priorityLogStatus.CurrentCount)+1;
                var update = Builders<CrmSupportPriorityLogEntity>.Update
                    .Inc(x => x.CurrentCount, 1);
                context.CrmSupportPriorityLog.UpdateOne(filter, update);
            }

            private string? FindTicketWithPriority(string priority, string sessionId)
            {
                var ticketWithSkip = context.CrmSupportTicket
                    .AsQueryable()
                    .Where(x => x.LastActivityTypeId.Contains(priority) &&
                                x.TicketCurrentWorkingStatus != "WORKING" &&
                                x.LastActivitySessionId != sessionId &&
                                (x.LastActivitySystemStatusId != "TICKET_CLOSE" && x.LastActivitySystemStatusId != "TICKET_SOLVED"))
                    // .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
                    // .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
                    // .OrderBy(x => new {  x.IndexDateTime })
                    .OrderBy(x => new {  x.TicketCreateDate })
                    .Select(x => x.TicketId)
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(ticketWithSkip))
                {
                    var fallbackTicket = context.CrmSupportTicket
                        .AsQueryable()
                        .Where(x => x.LastActivityTypeId.Contains(priority) &&
                                    x.TicketCurrentWorkingStatus != "WORKING" &&
                                    x.LastActivitySessionId != sessionId &&
                                    (x.LastActivitySystemStatusId != "TICKET_CLOSE" && x.LastActivitySystemStatusId != "TICKET_SOLVED"))
                       // .OrderBy(x => new {  x.IndexDateTime })
                        .OrderBy(x => new {  x.TicketCreateDate })
                        // .OrderBy(x => new { x.LastActivityTypeId, x.LastActivityDateTime })
                        .Select(x => x.TicketId)
                        .FirstOrDefault();
                    return fallbackTicket;
                }

                return ticketWithSkip;
            }

            private string? GetTicketByPriority(string? createdBy, string sessionId)
            {
                var ticketPriorities = context.MstSystemUser
                    .AsQueryable()
                    .Where(x => x.UserId == createdBy)
                    .SelectMany(x => x.SupportActivityStatus)
                    .OrderBy(x => x.Ranking)
                    .Select(priority => priority.SupportActivityTypeId)
                    .ToList();

                foreach (var priority in ticketPriorities)
                {
                    var ticketId = FindTicketWithPriority(priority, sessionId);
                    if (!string.IsNullOrEmpty(ticketId))
                    {
                        return ticketId;
                    }
                }

                return null;
            }

            private ApiResponse<CrmAutoTicketAllotmentDto> CreateSuccessResponse(string ticketId)
            {
                var crmAutoTicketAllotmentDto = new CrmAutoTicketAllotmentDto { TicketId = ticketId };
                return new ApiResponse<CrmAutoTicketAllotmentDto>(crmAutoTicketAllotmentDto, "SESSION", "", "SUCCESS");
            }

            private string? GetTicketId(string? createdBy, string transferSystemCode, string sessionId)
             {
                 return context.CrmSupportTicket
                         .AsQueryable()
                         .Where(x => x.TicketOwner == createdBy && x.TicketTransferSystemCode == transferSystemCode && x.LastActivitySessionId != sessionId).
                         Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED")
                         .Select(x => x.TicketId)
                         .FirstOrDefault();
             }
            private string? GetHighPriority( string transferSystemCode, string sessionId)
            {
                return context.CrmSupportTicket
                    .AsQueryable()
                    .Where(x =>  x.LastActivitySystemTypeId == transferSystemCode || x.LastActivityTypeId == transferSystemCode).
                    Where(x=> x.LastActivitySystemStatusId!="TICKET_CLOSE" || x.LastActivitySystemStatusId!="TICKET_SOLVED" )
                    .Where(x=>x.TicketCurrentWorkingStatus != "WORKING")
                    .Select(x => x.TicketId)
                    .FirstOrDefault();
            }
        }
    }
}
