using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Delete
{
    public class DeleteContactGroupCommand : IRequest<ApiResponse<string>>
    {
         public string? DeletedBy { get; set; }
         public string? SessionId { get; set; }
         public required string ContactGroupId { get; set; }
        internal class DeleteContactGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteContactGroupCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteContactGroupCommand request, CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session = await startSession.StartDatabaseSession(cancellationToken);
                var auditService = new AuditService(applicationDbContext,session);
                try
                {
                    var systemSessionDetails = new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.DeletedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }
                    var filterBuilder = Builders<CrmMstContactGroupEntity>.Filter;
                    var combinedFilter = filterBuilder.And(
                        filterBuilder.Eq(x => x.ContactGroupId, request.ContactGroupId),
                        filterBuilder.Ne(x => x.MasterContactGroupId, null)
                    );
                    var leadType = await applicationDbContext.CrmMstContactGroup
                        .Find(combinedFilter)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (leadType == null)
                    {
                        return new ApiResponse<string>("Record Not Found", "Error", "Record Not Found", "ERROR");
                    }
                    var deleteFilter = filterBuilder.Eq(x => x.ContactGroupId, request.ContactGroupId);
                    var deleteResult = await applicationDbContext.CrmMstContactGroup
                        .DeleteOneAsync(session,deleteFilter, cancellationToken: cancellationToken);

                    if (deleteResult.DeletedCount > 0)
                    {
                        await auditService.LogEntityChangesAsync(request.DeletedBy, "DELETE_CONTACT_GROUP",
                            request.ContactGroupId, leadType,null, systemSessionDetails, cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.ContactGroupId, "Deleted", "Record Deleted successfully", "SUCCESS");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.ContactGroupId, "Error", "Deletion failed", "ERROR");
                    }
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(string.Empty, "Error", "Something went wrong: " + ex.Message, "ERROR");
                }
            }
        }
    }
}

