using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.ContactType;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;

namespace AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Create;

public class CreateContactTypeCommand :IRequest<ApiResponse<string>>
{
     public string? OfflineId { get; set; }
     public required string ContactType { get; set; }
     public string? MasterContactTypeId { get; set; } = null;
     public byte IsActive { get; set; } = 1;
     public byte IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public string?SessionId { get; set; }
     public int? RecordNumber { get; set; }
     public string? ContactTypeCode { get; set; }
     public string? ContactTypeId = Guid.NewGuid().ToString();
    internal class CreateContactTypeCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateContactTypeCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateContactTypeCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var auditService = new AuditService(applicationDbContext,session);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_TYPE");
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                CrmMstContactTypeUtilityCommand crmMstContactTypeUtilityCommand =
                    new CrmMstContactTypeUtilityCommand();
                List<string?> leadTypePrefixCode = crmMstContactTypeUtilityCommand.GetContactTypeCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(leadTypePrefixCode[0]);
                request.ContactTypeCode = leadTypePrefixCode[1]??"";
                var contactType = mapper.Map<CrmMstContactTypeEntity>(request);
                contactType.CompanyCode = systemSessionDetails.CompanyCode;
                contactType.LocationCode = systemSessionDetails.LocationCode;
                contactType.BranchCode = systemSessionDetails.BranchCode;
                contactType.NodeCode = systemSessionDetails.NodeCode;
                contactType.FinancialYearId = systemSessionDetails.FinancialYearId;
                contactType.CreatedBy = systemSessionDetails.UserId;
                contactType.SessionId = systemSessionDetails.SessionId;
                await applicationDbContext.CrmMstContactType.InsertOneAsync(session, contactType,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_CONTACT_TYPE", contactType.ContactTypeId??string.Empty,null, contactType,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (contactType.ContactTypeId != null)
                    {
                        return new ApiResponse<string>(
                            contactType.ContactTypeId  ?? string.Empty,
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

