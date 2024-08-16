using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.StatusWiseTicketTransfer
{
    public class CreatStatusWiseTicketTransferCommand : IRequest<ApiResponse<string>>
    {
        public required string UserId { get; set; }
        public required List<MstSupportActivityStatus> SupportActivityStatus { get; set; }
        public required List<MstSupportTicketPriorityes> SupportActivityStatuss { get; set; }
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }
    }

    public class CreatStatusWiseTicketTransferCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreatStatusWiseTicketTransferCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<string>> Handle(CreatStatusWiseTicketTransferCommand request, CancellationToken cancellationToken)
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
                var updateSystemUser = Builders<MstSystemUserEntity>.Update.Set(x => x.SupportActivityStatus, request.SupportActivityStatus);
                await applicationDbContext.MstSystemUser.UpdateOneAsync(session, filter, updateSystemUser, cancellationToken: cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                await auditService.LogEntityChangesAsync<MstSystemUserEntity>(request.CreatedBy, "UPDATE_NEW_TICKET_STATUS", request.UserId, oldUserDetail, oldUserDetail, systemSessionDetails, cancellationToken);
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
