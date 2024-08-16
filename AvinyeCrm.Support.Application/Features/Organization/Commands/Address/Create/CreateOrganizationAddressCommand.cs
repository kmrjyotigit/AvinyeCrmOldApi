using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.Address.Create;

public class CreateOrganizationAddressCommand :IRequest<ApiResponse<string>>
{
         public string?OrganizationId { get; set; }
         public string?AddressTypeId { get; set; }
         public string?Address { get; set; }
         public string?PinCode { get; set; }
         public string?Location { get; set; }
         public string?NearestLandMark { get; set; }
         public string?VisitTimeSlotId { get; set; }
         public string?IsPrimaryAddress { get; set; }
         public string?Latitude { get; set; }
         public string?Longitude { get; set; }
         public string?HolidayName { get; set; }
         public bool? IsCurrent { get; set; } = true;
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public string? CreatedBy { get; set; }
         public string?SessionId { get; set; }
         public readonly string AddressId = Guid.NewGuid().ToString();
    internal class CreateOrganizationAddressCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateOrganizationAddressCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateOrganizationAddressCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_ORGANIZATION_ADDRESS");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                     // var contactDetail = applicationDbContext.CrmMstOrganization
                     //     .AsQueryable().FirstOrDefault(x => x.OrganizationId == request.OrganizationId);
                     var crmAddressDetailEntity = new CrmAddressDetailEntity
                     {
                         ContactBookId = null,
                         ContactPersonId = null,
                         OrganizationId = request.OrganizationId,
                         LedgerId = null,
                         AddressId = request.AddressId,
                         AddressTypeId = request.AddressTypeId,
                         Address = request.Address,
                         PinCode = request.PinCode,
                         Location = request.Location,
                         NearestLandMark = request.NearestLandMark,
                         VisitTimeSlotId = request.VisitTimeSlotId,
                         IsPrimaryAddress = request.IsPrimaryAddress,
                         Latitude = request.Latitude,
                         Longitude = request.Longitude,
                         HolidayName = request.HolidayName,
                     };
                     await applicationDbContext.CrmAddressDetail.InsertOneAsync(session,
                         crmAddressDetailEntity, cancellationToken: cancellationToken);

                     if (crmAddressDetailEntity.AddressTypeId != null)
                     {
                         await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_ORGANIZATION_ADDRESS",request.AddressId??string.Empty,null, crmAddressDetailEntity,systemSessionDetails, cancellationToken);
                         await session.CommitTransactionAsync(cancellationToken);
                         return new ApiResponse<string>(crmAddressDetailEntity.OrganizationId??"".ToString(),
                             "SAVE","Address detail save success fully","SUCCESS");
                     }
                     else
                     {
                         await session.AbortTransactionAsync(cancellationToken);
                         return new ApiResponse<string>("Error", "Error");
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
