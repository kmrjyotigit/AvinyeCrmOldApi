using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.Address.Create;

public class CreateContactAddressCommand :IRequest<ApiResponse<string>>
{
         public string?ContactPersonId { get; set; }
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
    internal class CreateContactAddressCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateContactAddressCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateContactAddressCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_ADDRESS");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                // var filterJobDetail = Builders<CrmContactJobExperienceEntity>.Filter
                //          .Eq(x => x.ContactPersonId, request.ContactPersonId);
                //      if (filterJobDetail != null)
                //      {
                //          var updateJobDetail = Builders<CrmContactJobExperienceEntity>.Update
                //              .Set(x => x.IsCurrent, false);
                //          await applicationDbContext.CrmContactJobExperience.UpdateOneAsync(session, filterJobDetail,
                //              updateJobDetail,
                //              cancellationToken: cancellationToken);
                //      }

                     var contactDetail = applicationDbContext.CrmMstContactBook
                         .AsQueryable().FirstOrDefault(x => x.ContactPersonId == request.ContactPersonId);
                     var crmAddressDetailEntity = new CrmAddressDetailEntity
                     {
                         ContactBookId = contactDetail?.ContactBookId,
                         ContactPersonId = contactDetail?.ContactPersonId,
                         OrganizationId = contactDetail?.OrganizationId,
                         LedgerId = contactDetail?.LedgerId,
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
                         await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_CONTACT_ADDRESS",request.AddressId??string.Empty,null, crmAddressDetailEntity,systemSessionDetails, cancellationToken);
                         await session.CommitTransactionAsync(cancellationToken);
                         return new ApiResponse<string>(crmAddressDetailEntity.ContactPersonId.ToString(),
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

// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.Master;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Commands.Address.Create
// {
//     public class CreateContactAddressCommand : IRequest<ApiResponse<string>>
//     {
//
//         public string?ContactPersonId { get; set; }
//         public string?AddressTypeId { get; set; }
//         public string?Address { get; set; }
//         public string?PinCode { get; set; }
//         public string?Location { get; set; }
//         public string?NearestLandMark { get; set; }
//         public string?VisitTimeSlotId { get; set; }
//         public string?IsPrimaryAddress { get; set; }
//         public string?Latitude { get; set; }
//         public string?Longitude { get; set; }
//         public string?HolidayName { get; set; }
//         public bool? IsCurrent { get; set; } = true;
//         public byte IsActive { get; set; } = 1;
//         public byte IsDeleted { get; set; } = 0;
//         public string? CreatedBy { get; set; }
//         public DateTime? CreatedOn { get; set; } = DateTime.Now;
//         public string? CompanyCode { get; set; } = "COM-101";
//         public string? LocationCode { get; set; }="LOC-101";
//         public string? BranchCode { get; set; }="BRA-101";
//         public string? NodeCode { get; set; }="NOC-101";
//         public string? FinancialYearId { get; set; }="FY-101";
//         public string?SessionId { get; set; }
//         public readonly string AddressId = Guid.NewGuid().ToString();
//         internal class CreateContactAddressCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<CreateContactAddressCommand, ApiResponse<string>>
//         {
//             public async Task<ApiResponse<string>> Handle(CreateContactAddressCommand request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var contactDetail = applicationDbContext.CrmMstContactBook
//                         .AsQueryable().FirstOrDefault(x => x.ContactPersonId == request.ContactPersonId);
//                     var crmAddressDetailEntity = new CrmAddressDetailEntity
//                     {
//                         ContactBookId = contactDetail?.ContactBookId,
//                         ContactPersonId = contactDetail?.ContactPersonId,
//                         OrganizationId = contactDetail?.OrganizationId,
//                         LedgerId = contactDetail?.LedgerId,
//                         AddressId = request.AddressId,
//                         AddressTypeId = request.AddressTypeId,
//                         Address = request.Address,
//                         PinCode = request.PinCode,
//                         Location = request.Location,
//                         NearestLandMark = request.NearestLandMark,
//                         VisitTimeSlotId = request.VisitTimeSlotId,
//                         IsPrimaryAddress = request.IsPrimaryAddress,
//                         Latitude = request.Latitude,
//                         Longitude = request.Longitude,
//                         HolidayName = request.HolidayName,
//                     };
//                     await applicationDbContext.CrmAddressDetail.InsertOneAsync(session,
//                         crmAddressDetailEntity, cancellationToken: cancellationToken);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     if (crmAddressDetailEntity.AddressTypeId != null)
//                     {
//                         return new ApiResponse<string>(crmAddressDetailEntity.AddressTypeId.ToString(),
//                             "Record Save successfully");
//                     }
//                     else
//                     {
//                         await session.AbortTransactionAsync(cancellationToken);
//                         return new ApiResponse<string>("Error", "Error");
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ex.Message, "Error");
//                 }
//
//             }
//         }
//     }
// }
