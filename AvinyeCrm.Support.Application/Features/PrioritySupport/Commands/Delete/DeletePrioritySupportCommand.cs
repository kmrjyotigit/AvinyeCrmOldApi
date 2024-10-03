using AutoMapper;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Delete
{
    public class DeletePrioritySupportCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
        public string? SessionId { get; set; }
        public required string priorityLogId { get; set; }
        internal class DeletePrioritySupportCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeletePrioritySupportCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeletePrioritySupportCommand request, CancellationToken cancellationToken)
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
                    var filterBuilder = Builders<CrmSupportPriorityEntity>.Filter;
                    var deleteFilter = filterBuilder.Eq(x => x.Id, request.priorityLogId);
                    var deletePrioritySupport = Builders<CrmSupportPriorityEntity>.Update
                        .Set(x => x.SupportStatus,"DELETED")
                        .Set(x => x.LastModifiedBy, request.DeletedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmSupportPriorityEntity.UpdateOneAsync(session, deleteFilter,
                        deletePrioritySupport,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);

                    return new ApiResponse<string>(
                        "SUCCESS",
                        "Saved",
                        "Record saved successfully",
                        "SUCCESS"
                    );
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
