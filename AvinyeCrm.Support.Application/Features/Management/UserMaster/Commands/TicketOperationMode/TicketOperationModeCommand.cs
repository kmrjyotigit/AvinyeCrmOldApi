// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Audit;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.TicketOperationMode
// {
//     public  class TicketOperationModeCommand : IRequest<ApiResponse<string>>
//     {
//         public string? TicketId { get; set; }
//         public string? OperationMode { get; set; }
//         public byte? IsActive { get; set; } = 1;
//         public byte? IsDeleted { get; set; } = 0;
//         public string? CreatedBy { get; set; }
//         public DateTime? CreatedOn { get; set; } = DateTime.Now;
//         public string?SessionId { get; set; }
//         internal class TicketOperationModeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<TicketOperationModeCommand, ApiResponse<string>>
//         {
//             public async Task<ApiResponse<string>> Handle(TicketOperationModeCommand request,
//                 CancellationToken cancellationToken)
//             {
//                 var startSession = new DatabaseSession(applicationDbContext);
//                 var session = await startSession.StartDatabaseSession(cancellationToken);
//                 var auditService = new AuditService(applicationDbContext,session);
//                     try
//                     {
//                         var systemSessionDetails = new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
//                         if (systemSessionDetails == null)
//                         {
//                             return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                         }
//                         var filter = Builders<MstSystemUserEntity>.Filter.Eq(x => x.CreatedBy, request.CreatedBy);
//                         var oldUserDetail = await applicationDbContext.MstSystemUser.Find(filter).FirstOrDefaultAsync(cancellationToken);
//                         if (oldUserDetail == null)
//                         {
//                             return new ApiResponse<string>(string.Empty, "Error", "Contact type not found", "ERROR");
//                         }
//                         var updateSystemUser = Builders<MstSystemUserEntity>.Update
//                             .Set(x => x.TicketAllotmentMode, request.OperationMode);
//                         await applicationDbContext.MstSystemUser.UpdateOneAsync(session, filter,
//                             updateSystemUser,
//                             cancellationToken: cancellationToken);
//                         await session.CommitTransactionAsync(cancellationToken);
//                         await auditService.LogEntityChangesAsync(request.CreatedBy, "UPDATE_BUSINESS_TYPE",
//                             request.TicketId, oldUserDetail, updateSystemUser, systemSessionDetails, cancellationToken);
//                         // return new ApiResponse<string>(updateSystemUser.UserId?.ToString(), "Record Save successfully");
//                     }
//                     catch (Exception ex)
//                     {
//                         await session.AbortTransactionAsync(cancellationToken);
//                         return new ApiResponse<string>(ex.Message, "Error");
//                     }
//
//             }
//         }
//     }
// }

using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.TicketOperationMode
{
    public class TicketOperationModeCommand : IRequest<ApiResponse<string>>
    {
        public required string UserId { get; set; }
        public required string TicketAllotmentMode { get; set; }
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }
    }

    public class TicketOperationModeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<TicketOperationModeCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(TicketOperationModeCommand request, CancellationToken cancellationToken)
        {
            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemSessionDetails = new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                var filter = Builders<MstSystemUserEntity>.Filter.Eq(x => x.UserId, request.UserId);
                var oldUserDetail = await applicationDbContext.MstSystemUser.Find(filter).FirstOrDefaultAsync(cancellationToken);
                if (oldUserDetail == null)
                {
                    return new ApiResponse<string>(string.Empty, "Error", "Contact type not found", "ERROR");
                }
                var updateSystemUser = Builders<MstSystemUserEntity>.Update.Set(x => x.TicketAllotmentMode, request.TicketAllotmentMode);
                await applicationDbContext.MstSystemUser.UpdateOneAsync(session, filter, updateSystemUser, cancellationToken: cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                await auditService.LogEntityChangesAsync<MstSystemUserEntity>(request.CreatedBy, "UPDATE_SYSTEM_USER", request.UserId, oldUserDetail, oldUserDetail, systemSessionDetails, cancellationToken);
                return new ApiResponse<string>(request.UserId, "SUCCESS", "Record Save successfully", "SUCCESS");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "Error");
            }
        }
    }
}
