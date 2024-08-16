using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.PrimaryInfo;

public class UpdateOrganizationPrimaryInfoCommand:IRequest<ApiResponse<string>>
{
        public string? OwnerName { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? PrimaryWhatsApp { get; set; }
        public string? PrimaryPhoneNo { get; set; }
        public string? PrimaryEmailId { get; set; }
        public string? PrimaryWebsite { get; set; }
        public string? PrimarySkype { get; set; }
        public string? OrganizationId { get; set; }
        public string? ContactBookId { get; set; }
        public string? CommunicationType { get; set; }
        public byte? IsActive { get; set; } = 1;
        public byte? IsDeleted { get; set; } = 0;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; } = DateTime.Now;
        public string? SessionId { get; set; }
        public int? RecordNumber { get; set; }

        internal class UpdateOrganizationPrimaryInfoCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<UpdateOrganizationPrimaryInfoCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            private const string OwnerName = "OWNER_NAME";
            private const string WebsiteCommunicationType = "PRIMARY_WEBSITE";
            private const string MobileCommunicationType = "PRIMARY_MOBILE";
            private const string WhatsAppCommunicationType = "PRIMARY_WHATSAPP";
            private const string PhoneCommunicationType = "PRIMARY_PHONE";
            private const string EmailCommunicationType = "PRIMARY_EMAIL";
            private const string SkypeCommunicationType = "PRIMARY_SKYPE";

            public async Task<ApiResponse<string>> Handle(UpdateOrganizationPrimaryInfoCommand request, CancellationToken cancellationToken)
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
                    var contactBookDetail = applicationDbContext.CrmMstContactBook
                        .AsQueryable().FirstOrDefault(x => x.OrganizationId == request.OrganizationId);
                    string message = string.Empty;
                    message += await UpdateCommunicationDetail(request.OwnerName, contactBookDetail?.ContactPersonId, request.OrganizationId, contactBookDetail?.ContactPersonName,contactBookDetail?.OrganizationName, OwnerName, "OwnerName", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryWebsite, contactBookDetail?.ContactPersonId, request.OrganizationId, contactBookDetail?.ContactPersonName,contactBookDetail?.OrganizationName, WebsiteCommunicationType, "PrimaryWebsite", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryMobileNo, contactBookDetail?.ContactPersonId, request.OrganizationId, contactBookDetail?.ContactPersonName,contactBookDetail?.OrganizationName, MobileCommunicationType, "PrimaryWebsite", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryWhatsApp, contactBookDetail?.ContactPersonId, request.OrganizationId, contactBookDetail?.ContactPersonName,contactBookDetail?.OrganizationName, WhatsAppCommunicationType, "PrimaryWhatsApp", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryPhoneNo, contactBookDetail?.ContactPersonId, request.OrganizationId, contactBookDetail?.ContactPersonName,contactBookDetail?.OrganizationName, PhoneCommunicationType, "PrimaryPhoneNo", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimaryEmailId, contactBookDetail?.ContactPersonId, request.OrganizationId,contactBookDetail?.ContactPersonName, contactBookDetail?.OrganizationName, EmailCommunicationType, "PrimaryEmailId", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
                    message += await UpdateCommunicationDetail(request.PrimarySkype, contactBookDetail?.ContactPersonId, request.OrganizationId,contactBookDetail?.ContactPersonName, contactBookDetail?.OrganizationName, SkypeCommunicationType, "PrimarySkypeId", cancellationToken, session, systemSessionDetails, request.ModifiedBy);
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
            private async Task<string> UpdateCommunicationDetail(string? communicationDetail, string? contactPersonId, string? organizationId, string? contactPersonName,string? organizationName, string communicationType, string updateField, CancellationToken cancellationToken, IClientSessionHandle session, SystemSessionDetail systemSessionDetails, string modifiedBy)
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
