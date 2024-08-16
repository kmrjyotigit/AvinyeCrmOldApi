using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.Profession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;


namespace AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Create;

public class CreateProfessionCommand : IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
    public required string Profession { get; set; }
    public string? MasterProfessionId { get; set; } = null;
    public byte IsActive { get; set; } = 1;
    public byte IsDeleted { get; set; } = 0;
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
    public int? RecordNumber { get; set; }
    public string? ProfessionCode { get; set; }
    public string? ProfessionId { get; set; } = Guid.NewGuid().ToString();

    internal class CreateProfessionCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateProfessionCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateProfessionCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE-PROFESSION");
            try
            {
                var systemCheck = new CheckUserSession();
                var systemSessionDetails = systemCheck.CheckUserSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                var professionUtilityCommand = new CrmMstProfessionUtilityCommand();
                var professionPrefixCode = professionUtilityCommand.GetProfessionCode(applicationDbContext);
                request.RecordNumber = Convert.ToInt32(professionPrefixCode[0]);
                request.ProfessionCode = professionPrefixCode[1]?.ToString();
                var professionEntity = mapper.Map<CrmMstProfessionEntity>(request);
                professionEntity.BranchCode = systemSessionDetails.CompanyCode;
                professionEntity.BranchCode = systemSessionDetails.BranchCode;
                professionEntity.LocationCode = systemSessionDetails.LocationCode;
                professionEntity.NodeCode = systemSessionDetails.NodeCode;
                professionEntity.CreatedBy = systemSessionDetails.UserId;
                professionEntity.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstProfession.InsertOneAsync(session, professionEntity, cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_PROFESSION", professionEntity.ProfessionId,null, professionEntity,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                return new ApiResponse<string>(
                    professionEntity.ProfessionId ?? string.Empty,
                    "Saved",
                    "Record saved successfully",
                    "SUCCESS"
                );
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new ApiResponse<string>(string.Empty, "Error", "Something went wrong: " + ex.Message, "ERROR");
            }
        }
    }
}
