using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.Industry;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Create;

public class CreateIndustryCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string Industry { get; set; }
     public string? MasterIndustryId { get; set; } = null;
     public int? IsActive { get; set; } = 1;
     public int? IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? IndustryCode { get; set; }
     public string? IndustryId = Guid.NewGuid().ToString();
    internal class CreateIndustryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateIndustryCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateIndustryCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_INDUSTRY");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstIndustryUtilityCommand crmMstIndustryUtilityCommand =
                    new CrmMstIndustryUtilityCommand();
                List<string?> industryCodePrefixCode = crmMstIndustryUtilityCommand.GetIndustryCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(industryCodePrefixCode[0]);
                request.IndustryCode = industryCodePrefixCode[1]??"";
                var industry = mapper.Map<CrmMstIndustryEntity>(request);
                industry.CompanyCode = systemSessionDetails.CompanyCode;
                industry.LocationCode = systemSessionDetails.LocationCode;
                industry.BranchCode = systemSessionDetails.BranchCode;
                industry.NodeCode = systemSessionDetails.NodeCode;
                industry.FinancialYearId = systemSessionDetails.FinancialYearId;
                industry.CreatedBy = systemSessionDetails.UserId;
                industry.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstIndustry.InsertOneAsync(session, industry,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_INDUSTRY", industry.IndustryId??string.Empty,null, industry,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (industry.IndustryId != null)
                    {
                        return new ApiResponse<string>(
                            industry.IndustryId  ?? string.Empty,
                            "Saved",
                            "Record saved successfully",
                            "SUCCESS"
                        );
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(string.Empty, "Error", "Something went wrong", "ERROR");
                    }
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

