using AutoMapper;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Create;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessTrade;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Create;

public class CreatePrioritySupportCommand :IRequest<ApiResponse<string>>
{
     public string? Contact_person_id { get; set; }
     public string? Organization_id { get; set; }
     public string? Mobile_no { get; set; } = null;
     public DateTime? PrioritySupportStartDatetime { get; set; } = null;
     public DateTime? PrioritySupportEndDatetime { get; set; } = null;
     public int? IsActive { get; set; } = 1;
     public int? IsDeleted { get; set; } = 0;
     public string? CreatedBy { get; set; }
     public string?SessionId { get; set; }
    internal class CreatePrioritySupportCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreatePrioritySupportCommand, ApiResponse<string>>
    {
        /// <summary>
        /// Handles the execution of the CreatePrioritySupportCommand to create a new Priority Support record in the database.
        /// </summary>
        /// <param name="request">
        /// An instance of CreatePrioritySupportCommand containing the details required to create a Priority Support record.
        /// </param>
        /// <param name="cancellationToken">
        /// A CancellationToken used to notify the operation to cancel.
        /// </param>
        /// <returns>
        /// An ApiResponse of type string containing the operation result such as success message, error details, or additional metadata.
        /// </returns>
        public async Task<ApiResponse<string>> Handle(CreatePrioritySupportCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TRADE");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }

                var filter = Builders<CrmSupportPriorityEntity>.Filter.And(
                    Builders<CrmSupportPriorityEntity>.Filter.Lte(entity => entity.PrioritySupportStartDateTime,
                        request.PrioritySupportEndDatetime),
                    Builders<CrmSupportPriorityEntity>.Filter.Gte(entity => entity.PrioritySupportEndDateTime,
                        request.PrioritySupportStartDatetime),
                    Builders<CrmSupportPriorityEntity>.Filter.Eq(entity => entity.MobileNo, request.Mobile_no),
                    Builders<CrmSupportPriorityEntity>.Filter.Eq(entity => entity.SupportStatus,"ACTIVE")
                );
                var existingSupportPriority = await applicationDbContext.CrmSupportPriorityEntity
                    .Find(filter)
                    .FirstOrDefaultAsync(cancellationToken);
                if (existingSupportPriority != null)
                {
                    return new ApiResponse<string>("Error", "Error", "Priority Support already exist", "ERROR");
                }
                CrmSupportPriorityEntity supportPriority = new CrmSupportPriorityEntity
                {
                    ContactPersonId = request.Contact_person_id,
                    OrganizationId = request.Organization_id,
                    MobileNo = request.Mobile_no,
                    SupportStatus ="ACTIVE" ,
                    PrioritySupportStartDateTime = request.PrioritySupportStartDatetime,
                    PrioritySupportEndDateTime = request.PrioritySupportEndDatetime,
                    CompanyCode = systemSessionDetails.CompanyCode,
                    LocationCode = systemSessionDetails.LocationCode,
                    BranchCode = systemSessionDetails.BranchCode,
                    NodeCode = systemSessionDetails.NodeCode,
                    FinancialYearId = systemSessionDetails.FinancialYearId,
                    CreatedBy = systemSessionDetails.UserId,
                    SessionId = systemSessionDetails.SessionId
                };


                await applicationDbContext.CrmSupportPriorityEntity.InsertOneAsync(session, supportPriority,
                        cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_SUPPORT_PRIORITY", supportPriority.SupportStatus??string.Empty,null, supportPriority,systemSessionDetails, cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                    if (supportPriority.Id != null)
                    {
                        return new ApiResponse<string>(
                            supportPriority.Id  ?? string.Empty,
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

