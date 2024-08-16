using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;
namespace AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Update
{
    public class UpdateProfessionCommand : IRequest<ApiResponse<string>>
    {
        public required string Profession { get; set; }
        public string? MasterProfessionId { get; set; } = null;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public required string ModifiedBy { get; set; }
        public string? SessionId { get; set; }
        public required string ProfessionId { get; set; }

        internal class UpdateProfessionCommandHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<UpdateProfessionCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(UpdateProfessionCommand request, CancellationToken cancellationToken)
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
                    var filter = Builders<CrmMstProfessionEntity>.Filter.Eq(x => x.ProfessionId, request.ProfessionId);
                    var oldProfession = await applicationDbContext.CrmMstProfession.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    if (oldProfession == null)
                    {
                        return new ApiResponse<string>(string.Empty, "Error", "Profession not found", "ERROR");
                    }
                    var update = Builders<CrmMstProfessionEntity>.Update
                        .Set(x => x.Profession, request.Profession)
                        .Set(x => x.MasterProfessionId, request.MasterProfessionId)
                        .Set(x => x.IsActive, request.IsActive)
                        .Set(x => x.IsDeleted, request.IsDeleted)
                        .Set(x => x.LastModifiedBy, request.ModifiedBy)
                        .Set(x => x.LastModifiedOn, DateTime.Now)
                        .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
                        .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
                        .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
                        .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
                        .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId)
                        .Set(x => x.SessionId, systemSessionDetails.SessionId);
                    await applicationDbContext.CrmMstProfession.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
                    var newProfession = await applicationDbContext.CrmMstProfession.Find(filter).FirstOrDefaultAsync(cancellationToken);
                    await auditService.LogEntityChangesAsync(request.ModifiedBy, "UPDATE_PROFESSION",
                        request.ProfessionId, oldProfession, newProfession, systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.ProfessionId,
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
