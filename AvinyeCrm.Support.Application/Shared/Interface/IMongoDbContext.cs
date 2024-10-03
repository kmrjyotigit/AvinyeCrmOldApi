using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.Schedule;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;
using MongoDB.Driver;


namespace AvinyeCrm.Support.Application.Shared.Interface;

public interface ICrMDbContext
{
    public string ConnectionStrings { get; set; }
    IMongoCollection<CrmMstBudgetEntity> CrmMstBudget { get; }
    IMongoCollection<CrmMstBusinessTradeEntity> CrmMstBusinessTrade { get; set; }
    IMongoCollection<CrmMstBusinessTypeEntity> CrmMstBusinessType { get; set; }
    IMongoCollection<CrmMstContactGroupEntity> CrmMstContactGroup { get; set; }
    IMongoCollection<CrmMstContactTypeEntity> CrmMstContactType { get; set; }
    IMongoCollection<CrmMstLeadSourceEntity> CrmMstLeadSource { get; set; }
    IMongoCollection<CrmMstLeadTypeEntity> CrmMstLeadType { get; set; }
    IMongoCollection<CrmMstOrganizationTypeEntity> CrmMstOrganizationType { get; set; }
    IMongoCollection<CrmMstProfessionEntity> CrmMstProfession { get; set; }
    IMongoCollection<CrmMstContactEntity> CrmMstContact { get; set; }
    IMongoCollection<CrmMstOrganizationEntity> CrmMstOrganization { get; set; }
    IMongoCollection<CrmMstContactBookEntity> CrmMstContactBook { get; set; }
    IMongoCollection<CrmSupportTicketEntity> CrmSupportTicket { get; set; }
    IMongoCollection<CrmMstSupportActivityEntity> CrmMstSupportActivity { get; set; }
    IMongoCollection<CrmMstSupportCategoryEntity> CrmMstSupportCategory { get; set; }
    IMongoCollection<CrmMstSupportTypeEntity> CrmMstSupportType { get; set; }
    IMongoCollection<CrmMstSupportGroupEntity> CrmMstSupportGroup { get; set; }
    IMongoCollection<CrmActivityEntity> CrmActivity { get; set; }
    IMongoCollection<CrmCommunicationEntity> CrmCommunication { get; set; }
    IMongoCollection<CrmAddressDetailEntity> CrmAddressDetail { get; set; }
    IMongoCollection<CrmMstKnowledgeBaseCategoryEntity> CrmMstKnowledgeBaseCategory { get; set; }
    IMongoCollection<CrmSupportTicketIssueEntity> CrmSupportTicketIssue { get; set; }
    IMongoCollection<CrmMstPaymentTypeEntity> CrmMstPaymentType { get; set; }
    IMongoCollection<CrmMstActivityCategoryEntity> CrmMstActivityCategory { get; set; }
    IMongoCollection<CrmSupportTicketSolutionEntity> CrmSupportTicketSolution { get; set; }
    IMongoCollection<MstSystemUserEntity> MstSystemUser { get; set; }
    IMongoCollection<UserSessionManagementEntity> UserSessionManagement { get; set; }
    IMongoCollection<CrmMstSupportChildCategoryEntity> CrmMstSupportChildCategory { get; set; }
    IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefix { get; set; }
    IMongoCollection<CrmMstSupportStatusEntity> CrmMstSupportStatus { get; set; }
    IMongoCollection<CrmMstSupportActivityStatusEntity> CrmMstSupportActivityStatus { get; set; }
    IMongoCollection<CrmMstSupportActivityTypeEntity> CrmMstSupportActivityType { get; set; }
    IMongoCollection<UserWorkLogEntity> UserWorkLog { get; set; }
    IMongoCollection<CrmSupportTicketLog> CrmSupportTicketLog { get; set; }
    IMongoCollection<CrmMstDepartmentEntity> CrmMstDepartment { get; set; }
    IMongoCollection<CrmMstDesignationEntity> CrmMstDesignation { get; set; }
    IMongoCollection<CrmMstOrganizationCategoryEntity> CrmMstOrganizationCategory { get; set; }
    IMongoCollection<CrmMstOrganizationGroupEntity> CrmMstOrganizationGroup { get; set; }
    IMongoCollection<CrmMstContactBookDetailEntity> CrmMstContactBookDetail { get; set; }
    IMongoCollection<CrmSystemCommunicationType> CrmSystemCommunicationType { get; set; }
    IMongoCollection<CrmSupportTicketTransfer> CrmSupportTicketTransfer { get; set; }
    IMongoCollection<CrmContactJobExperienceEntity> CrmContactJobExperience { get; set; }
    IMongoCollection<CrmSystemAddressType> CrmSystemAddressType { get; set; }
    IMongoCollection<CrmSystemVisitTimeSlot> CrmSystemVisitTimeSlot { get; set; }
    IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationSchedule { get; set; }
    IMongoCollection<CrmSystemAuditLog> CrmSystemAuditLog { get; set; }
    IMongoCollection<UserStatusWiseTicketTransferEntity> UserStatusWiseTicketTransfer { get; set; }
    IMongoCollection<CrmSupportTicketUserMappingEntity> CrmSupportTicketUserMapping { get; set; }
    IMongoCollection<CrmMstIndustryEntity> CrmMstIndustry { get; set; }
    IMongoCollection<CrmSupportPriorityLogEntity> CrmSupportPriorityLog { get; set; }
    IMongoCollection<WhatsAppMessageLog> WhatsAppMessageLog { get; set; }
    IMongoCollection<ServiceStopEntity> ServiceStop { get; set; }
    IMongoCollection<SpamCommunicationEntity> SpamCommunicationEntity { get; set; }
    IMongoCollection<UserTicketWorkLogActivity> UserTicketWorkLogActivity { get; set; }
    IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get; set; }
}
