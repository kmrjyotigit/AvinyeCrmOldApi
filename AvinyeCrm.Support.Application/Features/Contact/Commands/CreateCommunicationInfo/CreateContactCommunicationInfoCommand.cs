using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.CreateCommunicationInfo;

public class CreateContactCommunicationInfoCommand :IRequest<ApiResponse<string>>
{
         public  string?  CommunicationDetail { get; set; }
         public string?ContactPersonId { get; set; }
         public string?ContactBookId { get; set; }
         public string?CommunicationType { get; set; }
         public bool?IsCallAllow { get; set; }
         public bool?IsMessageAllow { get; set; }
         public bool?IsWhatsappAllow { get; set; }
         public string?TimeSlot { get; set; }
         public string?ContactPriorityStatus { get; set; }
         public string?ContactLastShortingOrder { get; set; }
         public byte? IsActive { get; set; } = 1;
         public byte? IsDeleted { get; set; } = 0;
         public string? CreatedBy { get; set; }
         public DateTime? ModifiedOn { get; set; } = DateTime.Now;
         public string?SessionId { get; set; }
         public int? RecordNumber { get; set; }
    internal class CreateContactCommunicationInfoCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateContactCommunicationInfoCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateContactCommunicationInfoCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_COMMUNICATION_INFO");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                string message = string.Empty;
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                string contactBookId = Guid.NewGuid().ToString();
                var organizationId = applicationDbContext.CrmMstContact.AsQueryable().FirstOrDefault(x => x.ContactId == request.ContactPersonId)
                         ?.OrganizationId;
                     CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                     string? organizationName = string.Empty;
                     if (!string.IsNullOrEmpty(organizationId))
                     {
                         organizationName =
                             crmMstOrganizationUtility.GetOrganizationName(organizationId, applicationDbContext);
                     }
                     CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();

                         var mobileNoStatus = applicationDbContext.CrmMstContactBook
                             .AsQueryable().FirstOrDefault(x =>
                                 x.CommunicationDetail == request.CommunicationDetail &&
                                 x.CommunicationType == request.CommunicationType);
                         if (mobileNoStatus == null)
                         {
                             var crmMstContactBookEntity = new CrmMstContactBookEntity
                             {
                                 ContactBookId = contactBookId,
                                 CommunicationType = request.CommunicationType,
                                 CommunicationDetail = request.CommunicationDetail,
                                 ContactPersonId = request.ContactPersonId,
                                 ContactPersonName =
                                     crmMstContactPersonUtility.GetContactPerson(request.ContactPersonId,
                                         applicationDbContext),
                                 OrganizationId = organizationId,
                                 OrganizationName = organizationName,
                                 IsCallAllow = request.IsCallAllow,
                                 IsMessageAllow = request.IsMessageAllow,
                                 IsWhatsappAllow = request.IsWhatsappAllow,
                                 ContactPriorityStatus = request.ContactPriorityStatus,
                                 ContactLastShortingOrder = request.ContactLastShortingOrder,
                                 CompanyCode = systemSessionDetails.CompanyCode,
                                 BranchCode = systemSessionDetails.BranchCode,
                                 LocationCode = systemSessionDetails.LocationCode,
                                 NodeCode = systemSessionDetails.NodeCode,
                                 FinancialYearId = systemSessionDetails.FinancialYearId,
                                 SessionId = systemSessionDetails.SessionId,
                                 CreatedBy = request.CreatedBy,
                                 CreatedOn = DateTime.Now
                             };
                             await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
                                 crmMstContactBookEntity,
                                 cancellationToken: cancellationToken);
                             await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_CONTACT_COMMUNICATION_INFO", crmMstContactBookEntity.ContactBookId??string.Empty,null, crmMstContactBookEntity,systemSessionDetails, cancellationToken);
                             await session.CommitTransactionAsync(cancellationToken);
                             return new ApiResponse<string>(
                                 request.CommunicationDetail ?? string.Empty,
                                 "Saved",
                                 "Mobile  Update",
                                 "SUCCESS"
                             );
                         }
                         else
                         {
                             return new ApiResponse<string>(
                                 request.CommunicationDetail ?? string.Empty,
                                 "Duplicate Record",
                                 "Mobile No Not Update Already Exist",
                                 "ERROR"
                             );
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
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Commands.CreateCommunicationInfo
// {
//     public class CreateContactCommunicationInfoCommand : IRequest<ApiResponse<string>>
//     {
//         public  string?  CommunicationDetail { get; set; }
//         public string?ContactPersonId { get; set; }
//         public string?ContactBookId { get; set; }
//         public string?CommunicationType { get; set; }
//         public bool?IsCallAllow { get; set; }
//         public bool?IsMessageAllow { get; set; }
//         public bool?IsWhatsappAllow { get; set; }
//         public string?TimeSlot { get; set; }
//         public string?ContactPriorityStatus { get; set; }
//         public string?ContactLastShortingOrder { get; set; }
//         public byte? IsActive { get; set; } = 1;
//         public byte? IsDeleted { get; set; } = 0;
//         public string? ModifiedBy { get; set; }
//         public DateTime? ModifiedOn { get; set; } = DateTime.Now;
//         public string? CompanyCode { get; set; } = "COM-101";
//         public string? LocationCode { get; set; }="LOC-101";
//         public string? BranchCode { get; set; }="BRA-101";
//         public string? NodeCode { get; set; }="NOC-101";
//         public string? FinancialYearId { get; set; }="FY-101";
//         public string?SessionId { get; set; }
//         public int? RecordNumber { get; set; }
//
//         internal class CreateContactCommunicationInfoHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<CreateContactCommunicationInfoCommand, ApiResponse<string>>
//         {
//             public async Task<ApiResponse<string>> Handle(CreateContactCommunicationInfoCommand request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     string message = string.Empty;
//                     string contactBookId = Guid.NewGuid().ToString();
//                     var organizationId = applicationDbContext.CrmMstContact
//                         .AsQueryable().FirstOrDefault(x => x.ContactId == request.ContactPersonId)
//                         ?.OrganizationId;
//                     CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                     string? organizationName = string.Empty;
//                     if (!string.IsNullOrEmpty(organizationId))
//                     {
//                         organizationName =
//                             crmMstOrganizationUtility.GetOrganizationName(organizationId, applicationDbContext);
//                     }
//                     CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//
//                         var mobileNoStatus = applicationDbContext.CrmMstContactBook
//                             .AsQueryable().FirstOrDefault(x =>
//                                 x.CommunicationDetail == request.CommunicationDetail &&
//                                 x.CommunicationType == request.CommunicationType);
//                         if (mobileNoStatus == null)
//                         {
//                             var crmMstContactBookEntity = new CrmMstContactBookEntity
//                             {
//                                 ContactBookId = contactBookId,
//                                 CommunicationType = request.CommunicationType,
//                                 CommunicationDetail = request.CommunicationDetail,
//                                 ContactPersonId = request.ContactPersonId,
//                                 ContactPersonName =
//                                     crmMstContactPersonUtility.GetContactPerson(request.ContactPersonId,
//                                         applicationDbContext),
//                                 OrganizationId = organizationId,
//                                 OrganizationName = organizationName,
//                                 IsCallAllow = request.IsCallAllow,
//                                 IsMessageAllow = request.IsMessageAllow,
//                                 IsWhatsappAllow = request.IsWhatsappAllow,
//                                 ContactPriorityStatus = request.ContactPriorityStatus,
//                                 ContactLastShortingOrder = request.ContactLastShortingOrder,
//                             };
//                             await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
//                                 crmMstContactBookEntity,
//                                 cancellationToken: cancellationToken);
//                             message =  "Mobile No Update";
//                         }
//                         else
//                         {
//                             message = "Mobile No Not Update Already Exist";
//                         }
//
//
//
//
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.ContactPersonId.ToString(),
//                         "SAVE","Communication detail create sucessfully","SUCCESS");
//
//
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
