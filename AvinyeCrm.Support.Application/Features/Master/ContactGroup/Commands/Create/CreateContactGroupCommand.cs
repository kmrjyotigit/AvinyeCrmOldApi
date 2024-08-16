using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.ContactGroup;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Create;

public class CreateContactGroupCommand :IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
     public required string ContactGroup { get; set; }
     public string? MasterContactGroupId { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? ContactGroupCode { get; set; }
     public string? ContactGroupId = Guid.NewGuid().ToString();
    internal class CreateContactGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateContactGroupCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateContactGroupCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_GROUP");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstContactGroupUtilityCommand crmMstContactGroupUtilityCommand =
                    new CrmMstContactGroupUtilityCommand();
                List<string?> leadTypePrefixCode = crmMstContactGroupUtilityCommand.GetContactGroupCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(leadTypePrefixCode[0]);
                request.ContactGroupCode = leadTypePrefixCode[1]??"";
                var contactGroup = mapper.Map<CrmMstContactGroupEntity>(request);
                contactGroup.CompanyCode = systemSessionDetails.CompanyCode;
                contactGroup.LocationCode = systemSessionDetails.LocationCode;
                contactGroup.BranchCode = systemSessionDetails.BranchCode;
                contactGroup.NodeCode = systemSessionDetails.NodeCode;
                contactGroup.FinancialYearId = systemSessionDetails.FinancialYearId;
                contactGroup.CreatedBy = systemSessionDetails.UserId;
                contactGroup.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstContactGroup.InsertOneAsync(session, contactGroup,
                        cancellationToken: cancellationToken);

                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_CONTACT_GROUP", contactGroup.ContactGroupId??string.Empty,null, contactGroup,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (contactGroup.ContactGroupId != null)
                    {
                        return new ApiResponse<string>(
                            contactGroup.ContactGroupId  ?? string.Empty,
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
