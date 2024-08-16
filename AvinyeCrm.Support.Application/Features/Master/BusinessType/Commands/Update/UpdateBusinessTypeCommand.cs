using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Update
{
    public  class UpdateBusinessTypeCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
         public required string BusinessType { get; set; }
         public string? MasterBusinessTypeId { get; set; } = null;
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public required string ModifiedBy { get; set; }
         public string? SessionId { get; set; }
         public required string BusinessTypeId { get; set; }
        internal class UpdateBusinessTypeCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateBusinessTypeCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateBusinessTypeCommand request, CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session = await startSession.StartDatabaseSession(cancellationToken);
                var auditService = new AuditService(applicationDbContext,session);
                try
                {
                    var systemSessionDetails = new CheckUserSession().CheckUserSystemSession(applicationDbContext, request.ModifiedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }
                    var filter = Builders<CrmMstBusinessTypeEntity>.Filter.Eq(x => x.BusinessTypeId, request.BusinessTypeId);
                    var oldDepartment = await applicationDbContext.CrmMstBusinessType.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldDepartment == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Contact type not found", "ERROR");
                    }
                    var updateBusinessType = Builders<CrmMstBusinessTypeEntity>.Update
                        .Set(x => x.BusinessType, request.BusinessType)
                        .Set(x => x.MasterBusinessTypeId, request.MasterBusinessTypeId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId);
                    await applicationDbContext.CrmMstBusinessType.UpdateOneAsync(session, filter,
                        updateBusinessType,
                        cancellationToken: cancellationToken);

                    var newLeadType = await applicationDbContext.CrmMstBusinessType.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_BUSINESS_TYPE",
                        request.BusinessTypeId, oldDepartment, newLeadType, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.BusinessTypeId,
                        "Update",
                        "Record update successfully",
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

