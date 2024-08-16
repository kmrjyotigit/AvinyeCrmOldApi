using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationCategory;
using AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationGroup;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Create;

public class CreateOrganizationGroupCommand :IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
    public required string OrganizationGroup { get; set; }
    public string? MasterOrganizationGroupId { get; set; } = null;
    public byte? IsActive { get; set; } = 1;
    public byte? IsDeleted { get; set; } = 0;
    public string? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; } = DateTime.Now;
    public string? CompanyCode { get; set; } = "COM-101";
    public string? LocationCode { get; set; }="LOC-101";
    public string? BranchCode { get; set; }="BRA-101";
    public string? NodeCode { get; set; }="NOC-101";
    public string? FinancialYearId { get; set; }="FY-101";
    public string?SessionId { get; set; }
    public int? RecordNumber { get; set; }
    public string? OrganizationGroupCode { get; set; }
    public string? OrganizationGroupId = Guid.NewGuid().ToString();
    internal class CreateOrganizationGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateOrganizationGroupCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateOrganizationGroupCommand request, CancellationToken cancellationToken)
        {
            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_ORGANIZATION_GROUP");
            try
            {
                var systemSessionDetails = new SystemSettingsSessionCheckUtility()
                    .CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstOrganizationGroupUtilityCommand crmMstOrganizationGroupUtilityCommand =
                    new CrmMstOrganizationGroupUtilityCommand();
                List<string?> organizationGroupPrefixCode = crmMstOrganizationGroupUtilityCommand.GetOrganizationGroupCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(organizationGroupPrefixCode[0]);
                request.OrganizationGroupCode = organizationGroupPrefixCode[1]?.ToString();
                    var organizationGroup = mapper.Map<CrmMstOrganizationGroupEntity>(request);
                    organizationGroup.CompanyCode = systemSessionDetails.CompanyCode;
                    organizationGroup.LocationCode = systemSessionDetails.LocationCode;
                    organizationGroup.BranchCode = systemSessionDetails.BranchCode;
                    organizationGroup.NodeCode = systemSessionDetails.NodeCode;
                    organizationGroup.FinancialYearId = systemSessionDetails.FinancialYearId;
                    organizationGroup.CreatedBy = systemSessionDetails.UserId;
                    organizationGroup.SessionId = systemSessionDetails.SessionId;
                    await applicationDbContext.CrmMstOrganizationGroup.InsertOneAsync(session, organizationGroup,
                        cancellationToken: cancellationToken);
                    await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_ORGANIZATION_GROUP", organizationGroup.OrganizationGroup??string.Empty,null, organizationGroup,systemSessionDetails, cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (organizationGroup.OrganizationGroup != null)
                    {
                        return new ApiResponse<string>(organizationGroup.OrganizationGroup.ToString(),"SAVE","Ticket All ready exist","SUCCESS");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>("ERROR", "Error","ERROR","ERROR");
                    }
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                return new ApiResponse<string>(ex.Message, "Error",ex.Message,"ERROR");
            }
        }
    }
}

