using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.PrimaryInfo
{
    public class UpdateContactPrimaryInfoCommand : IRequest<ApiResponse<string>>
    {
        public string? PrimaryMobileNo { get; set; }
        public string? PrimaryPhoneNo { get; set; }
        public string? PrimaryEmailId { get; set; }
        public string? PrimarySkype { get; set; }
        public string? FirstName { get; set; }
        public string? ContactPersonId { get; set; }
        public string? ContactBookId { get; set; }
        public string? CommunicationType { get; set; }
        public byte? IsActive { get; set; } = 1;
        public byte? IsDeleted { get; set; } = 0;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; } = DateTime.Now;
        public string? SessionId { get; set; }
        public int? RecordNumber { get; set; }

        internal class UpdateContactPrimaryInfoCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<UpdateContactPrimaryInfoCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            private const string MobileCommunicationType = "PRIMARY_MOBILE";
            private const string PhoneCommunicationType = "PRIMARY_PHONE";
            private const string EmailCommunicationType = "PRIMARY_EMAIL";
            private const string SkypeCommunicationType = "PRIMARY_SKYPE";

            public async Task<ApiResponse<string>> Handle(UpdateContactPrimaryInfoCommand request, CancellationToken cancellationToken)
            {
                var startSession = new DatabaseSession(applicationDbContext);
                var session = await startSession.StartDatabaseSession(cancellationToken);

                try
                {
                    var systemCheck = new SystemSettingsSessionCheckUtility();
                    var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.ModifiedBy, request.SessionId);
                    if (systemSessionDetails == null)
                    {
                        return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                    }
                    var organizationId = GetOrganizationId(request.ContactPersonId);
                    var organizationName = GetOrganizationName(organizationId);
                    string message = string.Empty;
                    message += await UpdateCommunicationDetail(request.PrimaryMobileNo, request.ContactPersonId, organizationId, organizationName, MobileCommunicationType, "PrimaryMobileNo", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryPhoneNo, request.ContactPersonId, organizationId, organizationName, PhoneCommunicationType, "PrimaryPhoneNo", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryEmailId, request.ContactPersonId, organizationId, organizationName, EmailCommunicationType, "PrimaryEmailId", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimarySkype, request.ContactPersonId, organizationId, organizationName, SkypeCommunicationType, "PrimarySkypeId", cancellationToken, session, systemSessionDetails, request.ModifiedBy);

                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(
                        request.PrimaryMobileNo  ?? string.Empty,
                        "Saved",
                        "Record saved successfully",
                        "SUCCESS"
                    );
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(string.Empty, "Error", "Something went wrong", "ERROR");
                }
            }

            private string GetOrganizationId(string? contactPersonId)
            {
                return applicationDbContext.CrmMstContact
                    .AsQueryable().FirstOrDefault(x => x.ContactId == contactPersonId)
                    ?.OrganizationId ?? string.Empty;
            }

            private string? GetOrganizationName(string organizationId)
            {
                if (string.IsNullOrEmpty(organizationId))
                    return string.Empty;

                var crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                return crmMstOrganizationUtility.GetOrganizationName(organizationId, applicationDbContext);
            }

            private async Task<string> UpdateCommunicationDetail(string? communicationDetail, string? contactPersonId, string? organizationId, string? organizationName, string communicationType, string updateField, CancellationToken cancellationToken, IClientSessionHandle session, SystemSessionDetail systemSessionDetails, string modifiedBy)
            {
                var auditService = new AuditService(applicationDbContext,session);
                if (string.IsNullOrEmpty(communicationDetail))
                    return string.Empty;

                var existingCommunication = applicationDbContext.CrmMstContactBook
                    .AsQueryable().FirstOrDefault(x => x.CommunicationDetail == communicationDetail);

                if (existingCommunication != null)
                    return $"{updateField.Replace("Id", " ")} Not Update Already Exist";

                var crmMstContactPersonUtility = new CrmMstContactPersonUtility();
                var contactBookId = Guid.NewGuid().ToString();
                var crmMstContactBookEntity = new CrmMstContactBookEntity
                {
                    ContactBookId = contactBookId,
                    CommunicationType = communicationType,
                    CommunicationDetail = communicationDetail,
                    ContactPersonId = contactPersonId,
                    ContactPersonName = crmMstContactPersonUtility.GetContactPerson(contactPersonId, applicationDbContext),
                    OrganizationId = organizationId,
                    OrganizationName = organizationName,
                    CompanyCode = systemSessionDetails.CompanyCode,
                    LocationCode = systemSessionDetails.LocationCode,
                    BranchCode = systemSessionDetails.BranchCode,
                    NodeCode = systemSessionDetails.NodeCode,
                    FinancialYearId = systemSessionDetails.FinancialYearId,
                    CreatedBy = systemSessionDetails.UserId,
                    CreatedOn = DateTime.Now,
                    SessionId = systemSessionDetails.SessionId,
                };

                await applicationDbContext.CrmMstContactBook.InsertOneAsync(session, crmMstContactBookEntity, cancellationToken: cancellationToken);
                await auditService.LogEntityChangesAsync(modifiedBy, "CREATE_CONTACT_BOOK_UPDATE_CONTACT_PRIMARY_INFO", contactPersonId, null, crmMstContactBookEntity, systemSessionDetails, cancellationToken);
                var oldContact = applicationDbContext.CrmMstContact
                    .AsQueryable().FirstOrDefault(x => x.ContactId == contactPersonId);
                var newContact = oldContact;

                if (newContact != null)
                {
                    newContact.GetType().GetProperty(updateField)?.SetValue(newContact, communicationDetail);
                    newContact.CompanyCode = systemSessionDetails.CompanyCode;
                    newContact.LocationCode = systemSessionDetails.LocationCode;
                    newContact.BranchCode = systemSessionDetails.BranchCode;
                    newContact.NodeCode = systemSessionDetails.NodeCode;
                    newContact.FinancialYearId = systemSessionDetails.FinancialYearId;
                    newContact.LastModifiedBy = modifiedBy;
                    newContact.LastModifiedOn = DateTime.Now;
                    newContact.SessionId = systemSessionDetails.SessionId;

                    var filterContact = Builders<CrmMstContactEntity>.Filter.Eq(x => x.ContactId, contactPersonId);
                    await applicationDbContext.CrmMstContact.ReplaceOneAsync(session, filterContact, newContact, cancellationToken: cancellationToken);

                    await auditService.LogEntityChangesAsync(modifiedBy, "UPDATE_CONTACT_PRIMARY_INFO", contactPersonId, oldContact, newContact, systemSessionDetails, cancellationToken);
                }
                return $"{updateField.Replace("Id", " ")} Update";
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
// using System.Threading;
// using System.Threading.Tasks;
// using AvinyeCrm.Support.Application.Features.Utility.Audit;
// using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
// using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
// using AvinyeCrm.Support.Domain.Dto.SystemSettings;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Commands.PrimaryInfo
// {
//     public class UpdateContactPrimaryInfoCommand : IRequest<ApiResponse<string>>
//     {
//         public string? PrimaryMobileNo { get; set; }
//         public string? PrimaryPhoneNo { get; set; }
//         public string? PrimaryEmailId { get; set; }
//         public string? PrimarySkype { get; set; }
//         public string? FirstName { get; set; }
//         public string? ContactPersonId { get; set; }
//         public string? ContactBookId { get; set; }
//         public string? CommunicationType { get; set; }
//         public byte? IsActive { get; set; } = 1;
//         public byte? IsDeleted { get; set; } = 0;
//         public string? ModifiedBy { get; set; }
//         public DateTime? ModifiedOn { get; set; } = DateTime.Now;
//         public string? SessionId { get; set; }
//         public int? RecordNumber { get; set; }
//
//         internal class UpdateContactPrimaryInfoCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<UpdateContactPrimaryInfoCommand, ApiResponse<string>>
//         {
//             private readonly IMapper _mapper = mapper;
//             private const string MobileCommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818";
//             private const string PhoneCommunicationType = "e545d555-73ca-4254-aea9-554fggfg45re";
//             private const string EmailCommunicationType = "435fdf4eg-90ed-2456-aer9-9659abcydefg";
//             private const string SkypeCommunicationType = "3456fd4sd-73ca-4254-aea9-4545cfggfdrg";
//
//             public async Task<ApiResponse<string>> Handle(UpdateContactPrimaryInfoCommand request, CancellationToken cancellationToken)
//             {
//
//                 var startSession = new DatabaseSession(applicationDbContext);
//                 var session =await startSession.StartDatabaseSession(cancellationToken);
//                 //var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TRADE");
//                 try
//                 {
//                     var systemCheck = new SystemSettingsSessionCheckUtility();
//                     var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.ModifiedBy, request.SessionId);
//                     if (systemSessionDetails == null)
//                     {
//                         return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
//                     }
//                     var organizationId = GetOrganizationId(request.ContactPersonId);
//                     var organizationName = GetOrganizationName(organizationId);
//                     string message = string.Empty;
//                     message += await UpdateCommunicationDetail(request.PrimaryMobileNo, request.ContactPersonId, organizationId, organizationName, MobileCommunicationType, "PrimaryMobileNo", cancellationToken, session,systemSessionDetails,request.ModifiedBy);
//                     message += await UpdateCommunicationDetail(request.PrimaryPhoneNo, request.ContactPersonId, organizationId, organizationName, PhoneCommunicationType, "PrimaryPhoneNo", cancellationToken, session,systemSessionDetails,request.ModifiedBy);
//                     message += await UpdateCommunicationDetail(request.PrimaryEmailId, request.ContactPersonId, organizationId, organizationName, EmailCommunicationType, "PrimaryEmailId", cancellationToken, session,systemSessionDetails,request.ModifiedBy);
//                     message += await UpdateCommunicationDetail(request.PrimarySkype, request.ContactPersonId, organizationId, organizationName, SkypeCommunicationType, "PrimarySkypeId", cancellationToken, session,systemSessionDetails,request.ModifiedBy);
//
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.PrimaryPhoneNo??"", message);
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(ex.Message, "Error");
//                 }
//             }
//             private string GetOrganizationId(string? contactPersonId)
//             {
//                 return applicationDbContext.CrmMstContact
//                     .AsQueryable().FirstOrDefault(x => x.ContactId == contactPersonId)
//                     ?.OrganizationId ?? string.Empty;
//             }
//
//             private string? GetOrganizationName(string organizationId)
//             {
//                 if (string.IsNullOrEmpty(organizationId))
//                     return string.Empty;
//
//                 var crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                 return crmMstOrganizationUtility.GetOrganizationName(organizationId, applicationDbContext);
//             }
//
//             private async Task<string> UpdateCommunicationDetail(string? communicationDetail, string? contactPersonId, string? organizationId, string? organizationName, string communicationType, string updateField, CancellationToken cancellationToken, IClientSessionHandle session,SystemSessionDetail systemSessionDetails,string modifiedBy)
//             {
//                 var auditService = new AuditService(applicationDbContext);
//                 if (string.IsNullOrEmpty(communicationDetail))
//                     return string.Empty;
//
//                 var existingCommunication = applicationDbContext.CrmMstContactBook
//                     .AsQueryable().FirstOrDefault(x => x.CommunicationDetail == communicationDetail && x.CommunicationType == communicationType);
//
//                 if (existingCommunication != null)
//                     return $"{updateField.Replace("Id", " ")}Not Update Already Exist";
//
//                 var crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                 var contactBookId = Guid.NewGuid().ToString();
//                 var crmMstContactBookEntity = new CrmMstContactBookEntity
//                 {
//                     ContactBookId = contactBookId,
//                     CommunicationType = communicationType,
//                     CommunicationDetail = communicationDetail,
//                     ContactPersonId = contactPersonId,
//                     ContactPersonName = crmMstContactPersonUtility.GetContactPerson(contactPersonId, applicationDbContext),
//                     OrganizationId = organizationId,
//                     OrganizationName = organizationName,
//                     CompanyCode = systemSessionDetails.CompanyCode,
//                     LocationCode = systemSessionDetails.LocationCode,
//                     BranchCode = systemSessionDetails.BranchCode,
//                     NodeCode = systemSessionDetails.NodeCode,
//                     FinancialYearId = systemSessionDetails.FinancialYearId,
//                     CreatedBy = systemSessionDetails.UserId,
//                     CreatedOn = DateTime.Now,
//                     SessionId = systemSessionDetails.SessionId,
//                 };
//
//                 await applicationDbContext.CrmMstContactBook.InsertOneAsync(session, crmMstContactBookEntity, cancellationToken: cancellationToken);
//
//                 var oldContact = applicationDbContext.CrmMstContact
//                     .AsQueryable().FirstOrDefault(x => x.ContactId == contactPersonId);
//                 var filterContact = Builders<CrmMstContactEntity>.Filter.Eq(x => x.ContactId, contactPersonId);
//                 if (filterContact != null)
//                 {
//                     var updateContact = Builders<CrmMstContactEntity>.Update
//                         .Set(updateField, communicationDetail)
//                         .Set(x => x.CompanyCode, systemSessionDetails.CompanyCode)
//                         .Set(x => x.LocationCode, systemSessionDetails.LocationCode)
//                         .Set(x => x.BranchCode, systemSessionDetails.BranchCode)
//                         .Set(x => x.NodeCode, systemSessionDetails.NodeCode)
//                         .Set(x => x.FinancialYearId, systemSessionDetails.FinancialYearId)
//                         .Set(x => x.LastModifiedBy, modifiedBy)
//                         .Set(x => x.LastModifiedOn, DateTime.Now)
//                         .Set(x => x.SessionId, systemSessionDetails.SessionId);
//                     await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact, updateContact, cancellationToken: cancellationToken);
//                     await auditService.LogEntityChangesAsync<CrmMstContactEntity>(modifiedBy, "CREATE_BUSINESS_TRADE", contactPersonId, oldContact, updateContact,systemSessionDetails, cancellationToken);
//                 }
//                 return $"{updateField.Replace("Id", " ")}Update";
//             }
//         }
//     }
// }




// using AutoMapper;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
// using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Commands.PrimaryInfo
// {
//     public class UpdateContactPrimaryInfoCommand : IRequest<ApiResponse<string>>
//     {
//         public  string?  PrimaryMobileNo { get; set; }
//         public  string?  PrimaryPhoneNo { get; set; }
//         public  string?  PrimaryEmailId { get; set; }
//         public  string?  PrimarySkype { get; set; }
//         public string? FirstName { get; set; }
//         public string?ContactPersonId { get; set; }
//         public string?ContactBookId { get; set; }
//         public string?CommunicationType { get; set; }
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
//         internal class UpdateContactPrimaryInfoCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<UpdateContactPrimaryInfoCommand, ApiResponse<string>>
//         {
//             public async Task<ApiResponse<string>> Handle(UpdateContactPrimaryInfoCommand request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//
//                     string contactBookId = Guid.NewGuid().ToString();
//                     var organizationId = applicationDbContext.CrmMstContact
//                         .AsQueryable().FirstOrDefault(x => x.ContactId == request.ContactPersonId)
//                         ?.OrganizationId;
//                     CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
//                     string? organizationName = string.Empty;
//                     var filterContact = Builders<CrmMstContactEntity>.Filter
//                         .Eq(x => x.ContactId, request.ContactPersonId);
//                     if (!string.IsNullOrEmpty(organizationId))
//                     {
//                         organizationName =
//                             crmMstOrganizationUtility.GetOrganizationName(organizationId, applicationDbContext);
//                     }
//                     CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
//                     string message = string.Empty;
//                     if (!string.IsNullOrEmpty(request.PrimaryMobileNo))
//                     {
//                         var mobileNoStatus = applicationDbContext.CrmMstContactBook
//                             .AsQueryable().FirstOrDefault(x =>
//                                 x.CommunicationDetail == request.PrimaryMobileNo &&
//                                 x.CommunicationType == "e7a18059-73ca-4254-aea9-69a199afb818");
//                         if (mobileNoStatus == null)
//                         {
//                             var crmMstContactBookEntity = new CrmMstContactBookEntity
//                             {
//                                 ContactBookId = contactBookId,
//                                 CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
//                                 CommunicationDetail = request.PrimaryMobileNo,
//                                 ContactPersonId = request.ContactPersonId,
//                                 ContactPersonName =
//                                     crmMstContactPersonUtility.GetContactPerson(request.ContactPersonId,
//                                         applicationDbContext),
//                                 OrganizationId = organizationId,
//                                 OrganizationName = organizationName,
//                             };
//                             await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
//                                 crmMstContactBookEntity,
//                                 cancellationToken: cancellationToken);
//                             if (filterContact != null)
//                             {
//                                 var updateContact = Builders<CrmMstContactEntity>.Update
//                                     .Set(x => x.PrimaryMobileNo, request.PrimaryMobileNo);
//                                 await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
//                                     updateContact,
//                                     cancellationToken: cancellationToken);
//                             }
//
//                             message += "Mobile No Update";
//                         }
//                         else
//                         {
//                             message += "Mobile No Not Update Already Exist";
//                         }
//                     }
//
//                     if (!string.IsNullOrEmpty(request.PrimaryPhoneNo))
//                     {
//                         var phoneNoStatus = applicationDbContext.CrmMstContactBook
//                             .AsQueryable().FirstOrDefault(x =>
//                                 x.CommunicationDetail == request.PrimaryPhoneNo &&
//                                 x.CommunicationType == "e545d555-73ca-4254-aea9-554fggfg45re");
//                         contactBookId = Guid.NewGuid().ToString();
//                         if (phoneNoStatus == null)
//                         {
//                             var crmMstContactBookEntity = new CrmMstContactBookEntity
//                             {
//                                 ContactBookId = contactBookId,
//                                 CommunicationType = "e545d555-73ca-4254-aea9-554fggfg45re",
//                                 CommunicationDetail = request.PrimaryPhoneNo,
//                                 ContactPersonId = request.ContactPersonId,
//                                 ContactPersonName =
//                                     crmMstContactPersonUtility.GetContactPerson(request.ContactPersonId,
//                                         applicationDbContext),
//                                 OrganizationId = organizationId,
//                                 OrganizationName = organizationName,
//                             };
//                             await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
//                                 crmMstContactBookEntity,
//                                 cancellationToken: cancellationToken);
//
//                             if (filterContact != null)
//                             {
//                                 var updateContact = Builders<CrmMstContactEntity>.Update
//                                     .Set(x => x.PrimaryPhoneNo, request.PrimaryPhoneNo);
//                                 await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
//                                     updateContact,
//                                     cancellationToken: cancellationToken);
//                             }
//
//                             message += "Phone  No Update";
//
//                         }
//                         else
//                         {
//                             message += "Phone No Not Update Already Exist";
//                         }
//                     }
//
//                     if (!string.IsNullOrEmpty(request.PrimaryEmailId))
//                     {
//                         var emiIdIdStatus = applicationDbContext.CrmMstContactBook
//                             .AsQueryable().FirstOrDefault(x =>
//                                 x.CommunicationDetail == request.PrimaryEmailId &&
//                                 x.CommunicationType == "435fdf4eg-90ed-2456-aer9-9659abcydefg");
//                         contactBookId = Guid.NewGuid().ToString();
//                         if (emiIdIdStatus == null)
//                         {
//                             var crmMstContactBookEntity = new CrmMstContactBookEntity
//                             {
//                                 ContactBookId = contactBookId,
//                                 CommunicationType = "435fdf4eg-90ed-2456-aer9-9659abcydefg",
//                                 CommunicationDetail = request.PrimaryEmailId,
//                                 ContactPersonId = request.ContactPersonId,
//                                 ContactPersonName =
//                                     crmMstContactPersonUtility.GetContactPerson(request.ContactPersonId,
//                                         applicationDbContext),
//                                 OrganizationId = organizationId,
//                                 OrganizationName = organizationName,
//                             };
//                             await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
//                                 crmMstContactBookEntity,
//                                 cancellationToken: cancellationToken);
//                             if (filterContact != null)
//                             {
//                                 var updateContact = Builders<CrmMstContactEntity>.Update
//                                     .Set(x => x.PrimaryEmailId, request.PrimaryEmailId);
//                                 await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
//                                     updateContact,
//                                     cancellationToken: cancellationToken);
//                             }
//
//                             message += "Email Id   Update";
//                         }
//                         else
//                         {
//                             message += "Email Id Not Update Already Exist";
//                         }
//                     }
//
//                     if (!string.IsNullOrEmpty(request.PrimarySkype))
//                     {
//                         var skypeStatus = applicationDbContext.CrmMstContactBook
//                             .AsQueryable().FirstOrDefault(x =>
//                                 x.CommunicationDetail == request.PrimarySkype &&
//                                 x.CommunicationType == "3456fd4sd-73ca-4254-aea9-4545cfggfdrg");
//                         contactBookId = Guid.NewGuid().ToString();
//                         if (skypeStatus == null)
//                         {
//                             var crmMstContactBookEntity = new CrmMstContactBookEntity
//                             {
//                                 ContactBookId = contactBookId,
//                                 CommunicationType = "435fdf4eg-90ed-2456-aer9-9659abcydefg",
//                                 CommunicationDetail = request.PrimarySkype,
//                                 ContactPersonId = request.ContactPersonId,
//                                 ContactPersonName =
//                                     crmMstContactPersonUtility.GetContactPerson(request.ContactPersonId,
//                                         applicationDbContext),
//                                 OrganizationId = organizationId,
//                                 OrganizationName = organizationName,
//                             };
//                             await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
//                                 crmMstContactBookEntity,
//                                 cancellationToken: cancellationToken);
//                             if (filterContact != null)
//                             {
//                                 var updateContact = Builders<CrmMstContactEntity>.Update
//                                     .Set(x => x.PrimarySkypeId, request.PrimarySkype);
//                                 await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
//                                     updateContact,
//                                     cancellationToken: cancellationToken);
//                             }
//
//                             message += "Skype Id  Update";
//                         }
//                         else
//                         {
//                             message += "Skype Id Not Update Already Exist";
//                         }
//                     }
//
//                     await session.CommitTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(request.PrimaryPhoneNo.ToString(),
//                         message);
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
