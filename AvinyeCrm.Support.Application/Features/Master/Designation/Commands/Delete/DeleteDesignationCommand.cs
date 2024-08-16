using AutoMapper;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Delete
{
    public class DeleteDesignationCommand : IRequest<ApiResponse<string>>
    {
         public string? DeletedBy { get; set; }
         public string? SessionId { get; set; }
         public required string DesignationId { get; set; }
        internal class DeleteDesignationCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteDesignationCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteDesignationCommand request, CancellationToken cancellationToken)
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
                    var filterBuilder = Builders<CrmMstDesignationEntity>.Filter;
                    var combinedFilter = filterBuilder.And(
                        filterBuilder.Eq(x => x.DesignationId, request.DesignationId),
                        filterBuilder.Ne(x => x.MasterDesignationId, null)
                    );
                    var designation = await applicationDbContext.CrmMstDesignation
                        .Find(combinedFilter)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (designation == null)
                    {
                        return new ApiResponse<string>("Record Not Found", "Error", "Record Not Found", "ERROR");
                    }
                    var deleteFilter = filterBuilder.Eq(x => x.DesignationId, request.DesignationId);
                    var deleteResult = await applicationDbContext.CrmMstDesignation
                        .DeleteOneAsync(session,deleteFilter, cancellationToken: cancellationToken);

                    if (deleteResult.DeletedCount > 0)
                    {
                        await auditService.LogEntityChangesAsync(request.DeletedBy, "DELETE_DESIGNATION",
                            request.DesignationId, designation,null, systemSessionDetails, cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.DesignationId, "Deleted", "Record Deleted successfully", "SUCCESS");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.DesignationId, "Error", "Deletion failed", "ERROR");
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

