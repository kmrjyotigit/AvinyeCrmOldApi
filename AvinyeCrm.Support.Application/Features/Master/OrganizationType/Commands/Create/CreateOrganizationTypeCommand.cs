using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationType;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Create;

public class CreateOrganizationTypeCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string OrganizationType { get; set; }
     public string? MasterOrganizationTypeId { get; set; } = null;
     public byte? IsActive { get; set; } = 1;
     public byte? IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? OrganizationTypeCode { get; set; }
     public string? OrganizationTypeId = Guid.NewGuid().ToString();
    internal class CreateOrganizationTypeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateOrganizationTypeCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateOrganizationTypeCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_ORGANIZATION_TYPE");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstOrganizationTypeUtilityCommand crmMstOrganizationTypeUtilityCommand =
                    new CrmMstOrganizationTypeUtilityCommand();
                List<string?> organizationTypePrefixCode = crmMstOrganizationTypeUtilityCommand.GetOrganizationTypeCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(organizationTypePrefixCode[0]);
                request.OrganizationTypeCode = organizationTypePrefixCode[1]??"";
                var organizationType = mapper.Map<CrmMstOrganizationTypeEntity>(request);
                organizationType.CompanyCode = systemSessionDetails.CompanyCode;
                organizationType.LocationCode = systemSessionDetails.LocationCode;
                organizationType.BranchCode = systemSessionDetails.BranchCode;
                organizationType.NodeCode = systemSessionDetails.NodeCode;
                organizationType.FinancialYearId = systemSessionDetails.FinancialYearId;
                organizationType.CreatedBy = systemSessionDetails.UserId;
                organizationType.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstOrganizationType.InsertOneAsync(session, organizationType,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_ORGANIZATION_TYPE", organizationType.OrganizationTypeId??string.Empty,null, organizationType,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (organizationType.OrganizationTypeId != null)
                    {
                        return new ApiResponse<string>(
                            organizationType.OrganizationTypeId  ?? string.Empty,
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

