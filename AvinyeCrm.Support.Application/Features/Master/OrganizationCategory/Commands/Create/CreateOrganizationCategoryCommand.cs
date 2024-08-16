using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessType;
using AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationCategory;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Create;

public class CreateOrganizationCategoryCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string OrganizationCategory { get; set; }
     public string? MasterOrganizationCategoryId { get; set; } = null;
     public byte? IsActive { get; set; } = 1;
     public byte? IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? OrganizationCategoryCode { get; set; }
     public string? OrganizationCategoryId = Guid.NewGuid().ToString();
    internal class CreateOrganizationCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateOrganizationCategoryCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateOrganizationCategoryCommand request, CancellationToken cancellationToken)
        {
            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_ORGANIZATION_CATEGORY");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstOrganizationCategoryUtilityCommand crmMstOrganizationCategoryUtilityCommand =
                    new CrmMstOrganizationCategoryUtilityCommand();
                List<string?> organizationCategoryPrefixCode = crmMstOrganizationCategoryUtilityCommand.GetOrganizationCategoryCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(organizationCategoryPrefixCode[0]);
                request.OrganizationCategoryCode = organizationCategoryPrefixCode[1]??"";
                var organizationCategory = mapper.Map<CrmMstOrganizationCategoryEntity>(request);
                organizationCategory.CompanyCode = systemSessionDetails.CompanyCode;
                organizationCategory.LocationCode = systemSessionDetails.LocationCode;
                organizationCategory.BranchCode = systemSessionDetails.BranchCode;
                organizationCategory.NodeCode = systemSessionDetails.NodeCode;
                organizationCategory.FinancialYearId = systemSessionDetails.FinancialYearId;
                organizationCategory.CreatedBy = systemSessionDetails.UserId;
                organizationCategory.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstOrganizationCategory.InsertOneAsync(session, organizationCategory,
                        cancellationToken: cancellationToken);
                    if (organizationCategory.OrganizationCategoryId != null)
                    {
                        childSpan?.Finish(SpanStatus.Ok);
                        await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_ORGANIZATION_CATEGORY", organizationCategory.OrganizationCategoryId??string.Empty,null, organizationCategory,systemSessionDetails, cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(
                            organizationCategory.OrganizationCategoryId  ?? string.Empty,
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

