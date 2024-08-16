using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Delete
{
    public class DeleteOrganizationCategoryCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
         public string? SessionId { get; set; }
         public required string OrganizationCategoryId { get; set; }
        internal class DeleteOrganizationCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteOrganizationCategoryCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteOrganizationCategoryCommand request, CancellationToken cancellationToken)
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
                    var filterBuilder = Builders<CrmMstBusinessTypeEntity>.Filter;
                    var combinedFilter = filterBuilder.And(
                        filterBuilder.Eq(x => x.BusinessTypeId, request.OrganizationCategoryId),
                        filterBuilder.Ne(x => x.MasterBusinessTypeId, null)
                    );
                    var businessType = await applicationDbContext.CrmMstBusinessType
                        .Find(combinedFilter)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (businessType == null)
                    {
                        return new ApiResponse<string>("Record Not Found", "Error", "Record Not Found", "ERROR");
                    }
                    var deleteFilter = filterBuilder.Eq(x => x.BusinessTypeId, request.OrganizationCategoryId);
                    var deleteResult = await applicationDbContext.CrmMstBusinessType
                        .DeleteOneAsync(session,deleteFilter, cancellationToken: cancellationToken);

                    if (deleteResult.DeletedCount > 0)
                    {
                        await auditService.LogEntityChangesAsync(request.DeletedBy, "DELETE_BUSINESS_TYPE",
                            request.OrganizationCategoryId, businessType,null, systemSessionDetails, cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.OrganizationCategoryId, "Deleted", "Record Deleted successfully", "SUCCESS");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.OrganizationCategoryId, "Error", "Deletion failed", "ERROR");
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

