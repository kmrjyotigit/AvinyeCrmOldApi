using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportChildCategory;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Create;

public class CreateSupportChildCategoryCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string SupportChildCategory { get; set; }
     public string? MasterSupportChildCategoryId { get; set; } = null;
     public string? SupportCategoryId { get; set; } = null;
     public string? SupportChildCategoryCode { get; set; } = null;
     public string? SupportChildCategorySysCode { get; set; } = null;
     public int? PriorityIndex { get; set; } = null;
     public string? SupportTat { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? SupportCategoryCode { get; set; }
     public string? SupportChildCategoryId = Guid.NewGuid().ToString();
    internal class CreateSupportChildCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateSupportChildCategoryCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateSupportChildCategoryCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_SUPPORT_CHILD_CATEGORY");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstSupportChildCategoryUtilityCommand crmMstSupportChildCategoryUtilityCommand =
                    new CrmMstSupportChildCategoryUtilityCommand();
                List<string?> supportCategoryPrefixCode = crmMstSupportChildCategoryUtilityCommand.CrmMstSupportChildCategoryUtility(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(supportCategoryPrefixCode[0]);
                request.SupportCategoryCode = supportCategoryPrefixCode[1]??"";
                var supportCategory = mapper.Map<CrmMstSupportChildCategoryEntity>(request);
                supportCategory.CompanyCode = systemSessionDetails.CompanyCode;
                supportCategory.LocationCode = systemSessionDetails.LocationCode;
                supportCategory.BranchCode = systemSessionDetails.BranchCode;
                supportCategory.NodeCode = systemSessionDetails.NodeCode;
                supportCategory.FinancialYearId = systemSessionDetails.FinancialYearId;
                supportCategory.CreatedBy = systemSessionDetails.UserId;
                supportCategory.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstSupportChildCategory.InsertOneAsync(session, supportCategory,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_SUPPORT_CHILD_CATEGORY", supportCategory.SupportCategoryId??string.Empty,null, supportCategory,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (supportCategory.SupportCategoryId != null)
                    {
                        return new ApiResponse<string>(
                            supportCategory.SupportCategoryId  ?? string.Empty,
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


