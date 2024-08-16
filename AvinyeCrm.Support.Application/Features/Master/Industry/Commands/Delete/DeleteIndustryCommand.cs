using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Delete
{
    public class DeleteIndustryCommand : IRequest<ApiResponse<string>>
    {
         public string? DeletedBy { get; set; }
         public string? SessionId { get; set; }
         public required string IndustryId { get; set; }
        internal class DeleteIndustryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteIndustryCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteIndustryCommand request, CancellationToken cancellationToken)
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
                    var filterBuilder = Builders<CrmMstIndustryEntity>.Filter;
                    var combinedFilter = filterBuilder.And(
                        filterBuilder.Eq(x => x.IndustryId, request.IndustryId),
                        filterBuilder.Ne(x => x.MasterIndustryId, null)
                    );
                    var industry = await applicationDbContext.CrmMstIndustry
                        .Find(combinedFilter)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (industry == null)
                    {
                        return new ApiResponse<string>("Record Not Found", "Error", "Record Not Found", "ERROR");
                    }
                    var deleteFilter = filterBuilder.Eq(x => x.IndustryId, request.IndustryId);
                    var deleteResult = await applicationDbContext.CrmMstIndustry
                        .DeleteOneAsync(session,deleteFilter, cancellationToken: cancellationToken);

                    if (deleteResult.DeletedCount > 0)
                    {
                        await auditService.LogEntityChangesAsync(request.DeletedBy, "DELETE_INDUSTRY",
                            request.IndustryId, industry,null, systemSessionDetails, cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.IndustryId, "Deleted", "Record Deleted successfully", "SUCCESS");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.IndustryId, "Error", "Deletion failed", "ERROR");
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
