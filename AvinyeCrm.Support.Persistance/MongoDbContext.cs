// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
// using AvinyeCrm.Support.Domain.Entity.Master;
// using AvinyeCrm.Support.Domain.Entity.Schedule;
// using AvinyeCrm.Support.Domain.Entity.SupportActivity;
// using AvinyeCrm.Support.Domain.Entity.SystemManagement;
// using AvinyeCrm.Support.Domain.Entity.SystemSettings;
// using Microsoft.Extensions.Options;
// using MongoDB.Driver;
// namespace AvinyeCrm.Support.Persistance;
// public class CrmDbContext : ICrMDbContext
// {
//     public CrmDbContext(IOptions<MongoDatabaseConnection> mongoDatabaseSetting)
//     {
//         try
//         {
//             var mongoClient = new MongoClient(
//                 mongoDatabaseSetting.Value.ConnectionString);
//             var mongoDatabase = mongoClient.GetDatabase(
//                 mongoDatabaseSetting.Value.DatabaseName);
//             var session = mongoClient.StartSession();
//             ConnectionStrings = mongoDatabaseSetting.Value.ConnectionString;
//             CrmMstBudget = mongoDatabase.GetCollection<CrmMstBudgetEntity>(
//                 mongoDatabaseSetting.Value.MstBudgetCollectionName);
//
//             CrmMstBusinessTrade = mongoDatabase.GetCollection<CrmMstBusinessTradeEntity>(
//                 mongoDatabaseSetting.Value.MstMstBusinessTradeCollectionName);
//             var indexKeysDefinition = Builders<CrmMstBusinessTradeEntity>.IndexKeys.Ascending(u => u.BusinessTrade);
//             var indexOptions = new CreateIndexOptions { Unique = true };
//             var indexModel = new CreateIndexModel<CrmMstBusinessTradeEntity>(indexKeysDefinition, indexOptions);
//             CrmMstBusinessTrade.Indexes.CreateOne(indexModel);
//
//             CrmMstBusinessType = mongoDatabase.GetCollection<CrmMstBusinessTypeEntity>(
//                 mongoDatabaseSetting.Value.MstMstBusinessTypeCollectionName);
//             var indexKeysCrmMstBusinessType = Builders<CrmMstBusinessTypeEntity>.IndexKeys.Ascending(u => u.BusinessType);
//             var indexCrmMstBusinessTypeOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstBusinessTypeModel =
//                 new CreateIndexModel<CrmMstBusinessTypeEntity>(indexKeysCrmMstBusinessType, indexCrmMstBusinessTypeOptions);
//             CrmMstBusinessType.Indexes.CreateOne(indexCrmMstBusinessTypeModel);
//
//             CrmMstContactGroup = mongoDatabase.GetCollection<CrmMstContactGroupEntity>(
//                 mongoDatabaseSetting.Value.MstContactGroupCollectionName);
//             var indexKeysCrmMstContactGroup = Builders<CrmMstContactGroupEntity>.IndexKeys.Ascending(u => u.ContactGroup);
//             var indexCrmMstContactGroupOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstContactGroupModel =
//                 new CreateIndexModel<CrmMstContactGroupEntity>(indexKeysCrmMstContactGroup, indexCrmMstContactGroupOptions);
//             CrmMstContactGroup.Indexes.CreateOne(indexCrmMstContactGroupModel);
//
//             CrmMstContactType = mongoDatabase.GetCollection<CrmMstContactTypeEntity>(
//                 mongoDatabaseSetting.Value.MstContactTypeCollectionName);
//             var indexKeysCrmMstContactType = Builders<CrmMstContactTypeEntity>.IndexKeys.Ascending(u => u.ContactType);
//             var indexCrmMstContactTypeOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstContactTypeModel =
//                 new CreateIndexModel<CrmMstContactTypeEntity>(indexKeysCrmMstContactType, indexCrmMstContactTypeOptions);
//             CrmMstContactType.Indexes.CreateOne(indexCrmMstContactTypeModel);
//
//             CrmMstLeadSource = mongoDatabase.GetCollection<CrmMstLeadSourceEntity>(
//                 mongoDatabaseSetting.Value.MstLeadSourceCollectionName);
//             var indexKeysCrmMstLeadSource = Builders<CrmMstLeadSourceEntity>.IndexKeys.Ascending(u => u.LeadSource);
//             var indexCrmMstLeadSourceOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstLeadSourceModel =
//                 new CreateIndexModel<CrmMstLeadSourceEntity>(indexKeysCrmMstLeadSource, indexCrmMstLeadSourceOptions);
//             CrmMstLeadSource.Indexes.CreateOne(indexCrmMstLeadSourceModel);
//
//             CrmMstLeadType = mongoDatabase.GetCollection<CrmMstLeadTypeEntity>(
//                 mongoDatabaseSetting.Value.MstLeadTypeCollectionName);
//             var indexKeysCrmMstLeadType = Builders<CrmMstLeadTypeEntity>.IndexKeys.Ascending(u => u.LeadType);
//             var indexCrmMstLeadTypeOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstLeadTypeModel =
//                 new CreateIndexModel<CrmMstLeadTypeEntity>(indexKeysCrmMstLeadType, indexCrmMstLeadTypeOptions);
//             CrmMstLeadType.Indexes.CreateOne(indexCrmMstLeadTypeModel);
//
//             CrmMstOrganizationType = mongoDatabase.GetCollection<CrmMstOrganizationTypeEntity>(
//                 mongoDatabaseSetting.Value.MstOrganizationTypeCollectionName);
//             var indexKeysCrmMstOrganizationType =
//                 Builders<CrmMstOrganizationTypeEntity>.IndexKeys.Ascending(u => u.OrganizationType);
//             var indexCrmMstOrganizationTypeOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstOrganizationTypeModel =
//                 new CreateIndexModel<CrmMstOrganizationTypeEntity>(indexKeysCrmMstOrganizationType,
//                     indexCrmMstOrganizationTypeOptions);
//             CrmMstOrganizationType.Indexes.CreateOne(indexCrmMstOrganizationTypeModel);
//
//             CrmMstProfession = mongoDatabase.GetCollection<CrmMstProfessionEntity>(
//                 mongoDatabaseSetting.Value.MstProfessionCollectionName);
//             var indexKeysCrmMstProfession = Builders<CrmMstProfessionEntity>.IndexKeys.Ascending(u => u.Profession);
//             var indexCrmMstProfessionOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstProfessionModel =
//                 new CreateIndexModel<CrmMstProfessionEntity>(indexKeysCrmMstProfession, indexCrmMstProfessionOptions);
//             CrmMstProfession.Indexes.CreateOne(indexCrmMstProfessionModel);
//
//             CrmMstContact = mongoDatabase.GetCollection<CrmMstContactEntity>(
//                 mongoDatabaseSetting.Value.MstContactCollectionName);
//             var indexKeysCrmMstContact = Builders<CrmMstContactEntity>.IndexKeys.Ascending(u => u.PrimaryMobileNo);
//             var indexCrmMstContactOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstContactModel =
//                 new CreateIndexModel<CrmMstContactEntity>(indexKeysCrmMstContact, indexCrmMstContactOptions);
//             CrmMstContact.Indexes.CreateOne(indexCrmMstContactModel);
//
//             CrmMstOrganization = mongoDatabase.GetCollection<CrmMstOrganizationEntity>(
//                 mongoDatabaseSetting.Value.MstOrganizationCollectionName);
//             // var indexKeysCrmMstOrganization =
//             //     Builders<CrmMstOrganizationEntity>.IndexKeys.Ascending(u => u.OrganizationName && u.PrimaryMobileNo);
//             // var indexCrmMstOrganizationOptions = new CreateIndexOptions { Unique = true };
//             // var indexCrmMstOrganizationModel =
//             //     new CreateIndexModel<CrmMstOrganizationEntity>(indexKeysCrmMstOrganization, indexCrmMstOrganizationOptions);
//             // CrmMstOrganization.Indexes.CreateOne(indexCrmMstOrganizationModel);
//
//             CrmMstContactBook = mongoDatabase.GetCollection<CrmMstContactBookEntity>(
//                 mongoDatabaseSetting.Value.MstContactBookCollectionName);
//             var indexKeysCrmMstContactBook = Builders<CrmMstContactBookEntity>.IndexKeys.Ascending(u => u.CommunicationDetail);
//             var indexCrmMstContactBookOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstContactBookModel =
//                 new CreateIndexModel<CrmMstContactBookEntity>(indexKeysCrmMstContactBook, indexCrmMstContactBookOptions);
//             CrmMstContactBook.Indexes.CreateOne(indexCrmMstContactBookModel);
//
//             CrmSupportTicket = mongoDatabase.GetCollection<CrmSupportTicketEntity>(
//                 mongoDatabaseSetting.Value.CrmSupTicketCollectionName);
//             var indexKeysCrmSupTicket = Builders<CrmSupportTicketEntity>.IndexKeys.Ascending(u => u.UserTicketCode);
//             var indexCrmSupTicketOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmSupTicketModel =
//                 new CreateIndexModel<CrmSupportTicketEntity>(indexKeysCrmSupTicket, indexCrmSupTicketOptions);
//             CrmSupportTicket.Indexes.CreateOne(indexCrmSupTicketModel);
//
//             CrmMstSupportActivity = mongoDatabase.GetCollection<CrmMstSupportActivityEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportActivityCollectionName);
//             var indexKeysCrmSupMstActivity =
//                 Builders<CrmMstSupportActivityEntity>.IndexKeys.Ascending(u => u.SupportActivity);
//             var indexCrmSupMstActivityOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmSupMstActivityModel =
//                 new CreateIndexModel<CrmMstSupportActivityEntity>(indexKeysCrmSupMstActivity,
//                     indexCrmSupMstActivityOptions);
//             CrmMstSupportActivity.Indexes.CreateOne(indexCrmSupMstActivityModel);
//
//             CrmMstSupportCategory = mongoDatabase.GetCollection<CrmMstSupportCategoryEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportCategoryCollectionName);
//             var indexKeysCrmMstSupportCategory =
//                 Builders<CrmMstSupportCategoryEntity>.IndexKeys.Ascending(u => u.SupportCategory);
//             var indexCrmMstSupportCategoryOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstSupportCategoryModel =
//                 new CreateIndexModel<CrmMstSupportCategoryEntity>(indexKeysCrmMstSupportCategory,
//                     indexCrmMstSupportCategoryOptions);
//             CrmMstSupportCategory.Indexes.CreateOne(indexCrmMstSupportCategoryModel);
//
//             CrmMstSupportType = mongoDatabase.GetCollection<CrmMstSupportTypeEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportTypeCollectionName);
//             var indexKeysCrmMstSupportType = Builders<CrmMstSupportTypeEntity>.IndexKeys.Ascending(u => u.SupportType);
//             var indexCrmMstSupportTypeOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstSupportTypeModel =
//                 new CreateIndexModel<CrmMstSupportTypeEntity>(indexKeysCrmMstSupportType, indexCrmMstSupportTypeOptions);
//             CrmMstSupportType.Indexes.CreateOne(indexCrmMstSupportTypeModel);
//
//             CrmMstSupportGroup = mongoDatabase.GetCollection<CrmMstSupportGroupEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportGroupCollectionName);
//             var indexKeysCrmMstSupportGroup = Builders<CrmMstSupportGroupEntity>.IndexKeys.Ascending(u => u.SupportGroup);
//             var indexCrmMstSupportGroupOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstSupportGroupModel =
//                 new CreateIndexModel<CrmMstSupportGroupEntity>(indexKeysCrmMstSupportGroup, indexCrmMstSupportGroupOptions);
//             CrmMstSupportGroup.Indexes.CreateOne(indexCrmMstSupportGroupModel);
//
//             CrmMstKnowledgeBaseCategory = mongoDatabase.GetCollection<CrmMstKnowledgeBaseCategoryEntity>(
//                 mongoDatabaseSetting.Value.CrmMstKnowledgeBaseCollectionName);
//             var indexKeysCrmKnowledgeBaseCategory =
//                 Builders<CrmMstKnowledgeBaseCategoryEntity>.IndexKeys.Ascending(u => u.KnowledgeBaseCategory);
//             var indexCrmKnowledgeBaseCategoryOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmKnowledgeBaseCategoryModel =
//                 new CreateIndexModel<CrmMstKnowledgeBaseCategoryEntity>(indexKeysCrmKnowledgeBaseCategory,
//                     indexCrmKnowledgeBaseCategoryOptions);
//             CrmMstKnowledgeBaseCategory.Indexes.CreateOne(indexCrmKnowledgeBaseCategoryModel);
//
//             CrmMstPaymentType = mongoDatabase.GetCollection<CrmMstPaymentTypeEntity>(
//                 mongoDatabaseSetting.Value.CrmMstPaymentTypeCollectionName);
//             var indexKeysCrmMstPaymentType = Builders<CrmMstPaymentTypeEntity>.IndexKeys.Ascending(u => u.PaymentType);
//             var indexCrmMstPaymentTypeOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstPaymentTypeModel =
//                 new CreateIndexModel<CrmMstPaymentTypeEntity>(indexKeysCrmMstPaymentType, indexCrmMstPaymentTypeOptions);
//             CrmMstPaymentType.Indexes.CreateOne(indexCrmMstPaymentTypeModel);
//
//             CrmMstActivityCategory = mongoDatabase.GetCollection<CrmMstActivityCategoryEntity>(
//                 mongoDatabaseSetting.Value.CrmMstActivityCategoryCollectionName);
//             var indexKeysCrmMstActivityCategory= Builders<CrmMstActivityCategoryEntity>.IndexKeys.Ascending(u => u.ActivityCategory);
//             var indexCrmMstActivityCategoryOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstActivityCategoryModel =
//                 new CreateIndexModel<CrmMstActivityCategoryEntity>(indexKeysCrmMstActivityCategory, indexCrmMstActivityCategoryOptions);
//             CrmMstActivityCategory.Indexes.CreateOne(indexCrmMstActivityCategoryModel);
//
//             MstSystemUser = mongoDatabase.GetCollection<MstSystemUserEntity>(
//                 mongoDatabaseSetting.Value.MstSystemUserCollectionName);
//             var indexKeysMstSystemUser = Builders<MstSystemUserEntity>.IndexKeys.Ascending(u => u.MobileNo);
//             var indexMstSystemUserOptions = new CreateIndexOptions { Unique = true };
//             var indexMstSystemUserModel =
//                 new CreateIndexModel<MstSystemUserEntity>(indexKeysMstSystemUser, indexMstSystemUserOptions);
//             MstSystemUser.Indexes.CreateOne(indexMstSystemUserModel);
//
//             CrmMstSupportChildCategory = mongoDatabase.GetCollection<CrmMstSupportChildCategoryEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportChildCategoryCollectionName);
//             var indexKeysCrmMstSupportChildCategory =
//                 Builders<CrmMstSupportChildCategoryEntity>.IndexKeys.Ascending(u => u.SupportChildCategory);
//             var indexCrmMstSupportChildCategoryOptions = new CreateIndexOptions { Unique = true };
//             var indexCrmMstSupportChildCategoryModel =
//                 new CreateIndexModel<CrmMstSupportChildCategoryEntity>(indexKeysCrmMstSupportChildCategory,
//                     indexCrmMstSupportChildCategoryOptions);
//             CrmMstSupportChildCategory.Indexes.CreateOne(indexCrmMstSupportChildCategoryModel);
//
//             CrmSupportPrefix = mongoDatabase.GetCollection<CrmSupportPrefixEntity>(
//                 mongoDatabaseSetting.Value.CrmSupportPrefixCollectionName);
//             var indexKeysCrmSupportPrefix = Builders<CrmSupportPrefixEntity>.IndexKeys.Ascending(u => u.TicketPrefix);
//             var indexCrmSupportPrefixOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//
//             };
//             var indexCrmSupportPrefixModel =
//                 new CreateIndexModel<CrmSupportPrefixEntity>(indexKeysCrmSupportPrefix, indexCrmSupportPrefixOptions);
//             CrmSupportPrefix.Indexes.CreateOne(indexCrmSupportPrefixModel);
//
//             CrmMstSupportStatus = mongoDatabase.GetCollection<CrmMstSupportStatusEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportStatusCollectionName);
//             var indexKeysCrmSupportStatusPrefix = Builders<CrmMstSupportStatusEntity>.IndexKeys.Ascending(u => u.SupportStatus);
//             var indexCrmSupportStatusPrefixOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmSupportStatusPrefixModel =
//                 new CreateIndexModel<CrmMstSupportStatusEntity>(indexKeysCrmSupportStatusPrefix, indexCrmSupportStatusPrefixOptions);
//             CrmMstSupportStatus.Indexes.CreateOne(indexCrmSupportStatusPrefixModel);
//
//
//             CrmMstDepartment = mongoDatabase.GetCollection<CrmMstDepartmentEntity>(
//                 mongoDatabaseSetting.Value.CrmMstDepartmentCollectionName);
//             var indexKeysCrmMstDepartmentPrefix = Builders<CrmMstDepartmentEntity>.IndexKeys.Ascending(u => u.Department);
//             var indexCrmMstDepartmentOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmMstDepartmentModel =
//                 new CreateIndexModel<CrmMstDepartmentEntity>(indexKeysCrmMstDepartmentPrefix, indexCrmMstDepartmentOptions);
//             CrmMstDepartment.Indexes.CreateOne(indexCrmMstDepartmentModel);
//
//             CrmMstDesignation = mongoDatabase.GetCollection<CrmMstDesignationEntity>(
//                 mongoDatabaseSetting.Value.CrmMstDesignationCollectionName);
//             var indexKeysCrmMstDesignationPrefix = Builders<CrmMstDesignationEntity>.IndexKeys.Ascending(u => u.Designation);
//             var indexCrmMstDesignationOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmMstDesignationModel =
//                 new CreateIndexModel<CrmMstDesignationEntity>(indexKeysCrmMstDesignationPrefix, indexCrmMstDesignationOptions);
//             CrmMstDesignation.Indexes.CreateOne(indexCrmMstDesignationModel);
//
//             CrmMstOrganizationCategory = mongoDatabase.GetCollection<CrmMstOrganizationCategoryEntity>(
//                 mongoDatabaseSetting.Value.CrmMstOrganizationCategoryCollectionName);
//             var indexKeysCrmMstOrganizationCategoryPrefix = Builders<CrmMstOrganizationCategoryEntity>.IndexKeys.Ascending(u => u.OrganizationCategory);
//             var indexCrmMstOrganizationCategoryOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmMstOrganizationCategoryModel =
//                 new CreateIndexModel<CrmMstOrganizationCategoryEntity>(indexKeysCrmMstOrganizationCategoryPrefix, indexCrmMstOrganizationCategoryOptions);
//             CrmMstOrganizationCategory.Indexes.CreateOne(indexCrmMstOrganizationCategoryModel);
//
//             CrmMstOrganizationGroup = mongoDatabase.GetCollection<CrmMstOrganizationGroupEntity>(
//                 mongoDatabaseSetting.Value.CrmMstOrganizationGroupCollectionName);
//             var indexKeysCrmMstOrganizationGroupPrefix = Builders<CrmMstOrganizationGroupEntity>.IndexKeys.Ascending(u => u.OrganizationGroup);
//             var indexCrmMstOrganizationGroupOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmMstOrganizationGroupModel =
//                 new CreateIndexModel<CrmMstOrganizationGroupEntity>(indexKeysCrmMstOrganizationGroupPrefix, indexCrmMstOrganizationGroupOptions);
//             CrmMstOrganizationGroup.Indexes.CreateOne(indexCrmMstOrganizationGroupModel);
//
//             CrmSystemCommunicationType = mongoDatabase.GetCollection<CrmSystemCommunicationType>(
//                 mongoDatabaseSetting.Value.CrmSystemCommunicationTypeCollectionName);
//             var indexKeysCrmMstCommunicationTypePrefix = Builders<CrmSystemCommunicationType>.IndexKeys.Ascending(u => u.CommunicationType);
//             var indexCrmMstCommunicationTypeOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmMstCommunicationTypeModel =
//                 new CreateIndexModel<CrmSystemCommunicationType>(indexKeysCrmMstCommunicationTypePrefix, indexCrmMstCommunicationTypeOptions);
//             CrmSystemCommunicationType.Indexes.CreateOne(indexCrmMstCommunicationTypeModel);
//
//             CrmMstIndustry = mongoDatabase.GetCollection<CrmMstIndustryEntity>(
//                 mongoDatabaseSetting.Value.CrmMasterIndustryCollectionName);
//             var indexKeysCrmMstIndustryPrefix = Builders<CrmMstIndustryEntity>.IndexKeys.Ascending(u => u.Industry);
//             var indexCrmMstIndustryOptions = new CreateIndexOptions
//             {
//                 Unique = true,
//             };
//             var indexCrmMstIndustryModel =
//                 new CreateIndexModel<CrmMstIndustryEntity>(indexKeysCrmMstIndustryPrefix, indexCrmMstIndustryOptions);
//             CrmMstIndustry.Indexes.CreateOne(indexCrmMstIndustryModel);
//
//
//
//
//             CrmSupportTicketIssue = mongoDatabase.GetCollection<CrmSupportTicketIssueEntity>(
//                 mongoDatabaseSetting.Value.CrmSupportTicketIssueCollectionName);
//             CrmActivity = mongoDatabase.GetCollection<CrmActivityEntity>(
//                 mongoDatabaseSetting.Value.CrmActivityCollectionName);
//             CrmCommunication = mongoDatabase.GetCollection<CrmCommunicationEntity>(
//                 mongoDatabaseSetting.Value.CrmCrmCommunicationCollectionName);
//             CrmAddressDetail = mongoDatabase.GetCollection<CrmAddressDetailEntity>(
//                 mongoDatabaseSetting.Value.AddressDetailCollectionName);
//             CrmSupportTicketSolution = mongoDatabase.GetCollection<CrmSupportTicketSolutionEntity>(
//                 mongoDatabaseSetting.Value.CrmSupportTicketSolutionCollectionName);
//             UserSessionManagement = mongoDatabase.GetCollection<UserSessionManagementEntity>(
//                 mongoDatabaseSetting.Value.UserSessionManagementCollectionName);
//
//             CrmMstSupportActivityStatus = mongoDatabase.GetCollection<CrmMstSupportActivityStatusEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportActivityStatusCollectionName);
//
//             CrmMstSupportActivityType = mongoDatabase.GetCollection<CrmMstSupportActivityTypeEntity>(
//                 mongoDatabaseSetting.Value.CrmMstSupportActivityTypeCollectionName);
//
//             UserWorkLog = mongoDatabase.GetCollection<UserWorkLogEntity>(
//                 mongoDatabaseSetting.Value.CrmUserWorkLogCollectionName);
//
//             CrmSupportTicketLog = mongoDatabase.GetCollection<CrmSupportTicketLog>(
//                 mongoDatabaseSetting.Value.CrmSupportLogCollectionName);
//
//             CrmMstContactBookDetail = mongoDatabase.GetCollection<CrmMstContactBookDetailEntity>(
//                 mongoDatabaseSetting.Value.CrmMstContactBookDetailCollectionName);
//
//             CrmSupportTicketTransfer = mongoDatabase.GetCollection<CrmSupportTicketTransfer>(
//                 mongoDatabaseSetting.Value.CrmSupportTicketTransferCollectionName);
//
//             CrmContactJobExperience = mongoDatabase.GetCollection<CrmContactJobExperienceEntity>(
//                 mongoDatabaseSetting.Value.CrmContactJobExperienceCollectionName);
//             CrmSystemAddressType = mongoDatabase.GetCollection<CrmSystemAddressType>(
//                 mongoDatabaseSetting.Value.CrmSystemAddressTypeCollectionName);
//             CrmSystemVisitTimeSlot = mongoDatabase.GetCollection<CrmSystemVisitTimeSlot>(
//                 mongoDatabaseSetting.Value.CrmSystemVisitTimeSlotCollectionName);
//             CrmCommunicationSchedule = mongoDatabase.GetCollection<CrmCommunicationScheduleEntity>(
//                 mongoDatabaseSetting.Value.CrmCommunicationScheduleCollectionName);
//             CrmSystemAuditLog = mongoDatabase.GetCollection<CrmSystemAuditLog>(
//                 mongoDatabaseSetting.Value.CrmAuditLogCollectionName);
//             UserStatusWiseTicketTransfer = mongoDatabase.GetCollection<UserStatusWiseTicketTransferEntity>(
//                 mongoDatabaseSetting.Value.UserStatusWiseTicketTransferCollectionName);
//             CrmSupportTicketUserMapping = mongoDatabase.GetCollection<CrmSupportTicketUserMappingEntity>(
//                 mongoDatabaseSetting.Value.CrmSupportTicketUserMappingCollectionName);
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             throw;
//         }
//     }
//
//     public string ConnectionStrings { get; set; }
//     public IMongoCollection<CrmMstBudgetEntity> CrmMstBudget { get; }
//     public IMongoCollection<CrmMstBusinessTradeEntity> CrmMstBusinessTrade { get; set; }
//     public IMongoCollection<CrmMstBusinessTypeEntity> CrmMstBusinessType { get; set; }
//     public IMongoCollection<CrmMstContactGroupEntity> CrmMstContactGroup { get; set; }
//     public IMongoCollection<CrmMstContactTypeEntity> CrmMstContactType { get; set; }
//     public IMongoCollection<CrmMstLeadSourceEntity> CrmMstLeadSource { get; set; }
//     public IMongoCollection<CrmMstLeadTypeEntity> CrmMstLeadType { get; set; }
//     public IMongoCollection<CrmMstOrganizationTypeEntity> CrmMstOrganizationType { get; set; }
//     public IMongoCollection<CrmMstProfessionEntity> CrmMstProfession { get; set; }
//     public IMongoCollection<CrmMstContactEntity> CrmMstContact { get; set; }
//     public IMongoCollection<CrmMstOrganizationEntity> CrmMstOrganization { get; set; }
//     public IMongoCollection<CrmMstContactBookEntity> CrmMstContactBook { get; set; }
//     public IMongoCollection<CrmSupportTicketEntity> CrmSupportTicket { get; set; }
//     public IMongoCollection<CrmMstSupportActivityEntity> CrmMstSupportActivity { get; set; }
//     public IMongoCollection<CrmMstSupportCategoryEntity> CrmMstSupportCategory { get; set; }
//     public IMongoCollection<CrmMstSupportTypeEntity> CrmMstSupportType { get; set; }
//     public IMongoCollection<CrmMstSupportGroupEntity> CrmMstSupportGroup { get; set; }
//     public IMongoCollection<CrmActivityEntity> CrmActivity { get; set; }
//     public IMongoCollection<CrmCommunicationEntity> CrmCommunication { get; set; }
//     public IMongoCollection<CrmAddressDetailEntity> CrmAddressDetail { get; set; }
//     public IMongoCollection<CrmMstKnowledgeBaseCategoryEntity> CrmMstKnowledgeBaseCategory { get; set; }
//     public IMongoCollection<CrmSupportTicketIssueEntity> CrmSupportTicketIssue { get; set; }
//     public IMongoCollection<CrmMstPaymentTypeEntity> CrmMstPaymentType { get; set; }
//     public IMongoCollection<CrmMstActivityCategoryEntity> CrmMstActivityCategory { get; set; }
//     public IMongoCollection<CrmSupportTicketSolutionEntity> CrmSupportTicketSolution { get; set; }
//     public IMongoCollection<MstSystemUserEntity> MstSystemUser { get; set; }
//     public IMongoCollection<UserSessionManagementEntity> UserSessionManagement { get; set; }
//     public IMongoCollection<CrmMstSupportChildCategoryEntity> CrmMstSupportChildCategory { get; set; }
//     public IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefix { get; set; }
//     public IMongoCollection<CrmMstSupportStatusEntity> CrmMstSupportStatus { get; set; }
//     public IMongoCollection<CrmMstSupportActivityStatusEntity> CrmMstSupportActivityStatus { get; set; }
//     public IMongoCollection<CrmMstSupportActivityTypeEntity> CrmMstSupportActivityType { get; set; }
//     public IMongoCollection<UserWorkLogEntity> UserWorkLog { get; set; }
//     public IMongoCollection<CrmSupportTicketLog> CrmSupportTicketLog { get; set; }
//     public IMongoCollection<CrmMstDepartmentEntity> CrmMstDepartment{ get; set; }
//     public IMongoCollection<CrmMstDesignationEntity> CrmMstDesignation { get; set; }
//     public IMongoCollection<CrmMstOrganizationCategoryEntity> CrmMstOrganizationCategory { get; set; }
//     public IMongoCollection<CrmMstOrganizationGroupEntity> CrmMstOrganizationGroup { get; set; }
//     public IMongoCollection<CrmMstContactBookDetailEntity> CrmMstContactBookDetail { get; set; }
//     public IMongoCollection<CrmSystemCommunicationType> CrmSystemCommunicationType { get; set; }
//     public IMongoCollection<CrmSupportTicketTransfer> CrmSupportTicketTransfer { get; set; }
//     public IMongoCollection<CrmContactJobExperienceEntity> CrmContactJobExperience { get; set; }
//     public IMongoCollection<CrmSystemAddressType> CrmSystemAddressType { get; set; }
//     public IMongoCollection<CrmSystemVisitTimeSlot> CrmSystemVisitTimeSlot { get; set; }
//     public IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationSchedule { get; set; }
//     public IMongoCollection<CrmSystemAuditLog> CrmSystemAuditLog { get; set; }
//     public IMongoCollection<UserStatusWiseTicketTransferEntity> UserStatusWiseTicketTransfer { get; set; }
//     public IMongoCollection<CrmSupportTicketUserMappingEntity> CrmSupportTicketUserMapping { get; set; }
//     public IMongoCollection<CrmMstIndustryEntity> CrmMstIndustry { get; set; }
// }




using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.Schedule;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;

namespace AvinyeCrm.Support.Persistance
{
    public class CrmDbContext : ICrMDbContext
    {
        public CrmDbContext(IOptions<MongoDatabaseConnection> mongoDatabaseSettings)
        {
            try
            {
                var mongoClient = new MongoClient(mongoDatabaseSettings.Value.ConnectionString);
                var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseSettings.Value.DatabaseName);
                InitializeCollections(mongoDatabase, mongoDatabaseSettings.Value);
               // CreateIndexes();
            }
            catch (Exception e)
            {
                 Console.WriteLine(e);
                throw;
            }
        }

        public string ConnectionStrings { get; set; }
        public IMongoCollection<CrmMstBudgetEntity> CrmMstBudget { get; private set; }
        public IMongoCollection<CrmMstBusinessTradeEntity> CrmMstBusinessTrade { get; set; }
        public IMongoCollection<CrmMstBusinessTypeEntity> CrmMstBusinessType { get; set; }
        public IMongoCollection<CrmMstContactGroupEntity> CrmMstContactGroup { get; set; }
        public IMongoCollection<CrmMstContactTypeEntity> CrmMstContactType { get; set; }
        public IMongoCollection<CrmMstLeadSourceEntity> CrmMstLeadSource { get; set; }
        public IMongoCollection<CrmMstLeadTypeEntity> CrmMstLeadType { get; set; }
        public IMongoCollection<CrmMstOrganizationTypeEntity> CrmMstOrganizationType { get; set; }
        public IMongoCollection<CrmMstProfessionEntity> CrmMstProfession { get; set; }
        public IMongoCollection<CrmMstContactEntity> CrmMstContact { get; set; }
        public IMongoCollection<CrmMstOrganizationEntity> CrmMstOrganization { get; set; }
        public IMongoCollection<CrmMstContactBookEntity> CrmMstContactBook { get;  set; }
        public IMongoCollection<CrmSupportTicketEntity> CrmSupportTicket { get;  set; }
        public IMongoCollection<CrmMstSupportActivityEntity> CrmMstSupportActivity { get;  set; }
        public IMongoCollection<CrmMstSupportCategoryEntity> CrmMstSupportCategory { get;  set; }
        public IMongoCollection<CrmMstSupportTypeEntity> CrmMstSupportType { get;  set; }
        public IMongoCollection<CrmMstSupportGroupEntity> CrmMstSupportGroup { get;  set; }
        public IMongoCollection<CrmMstKnowledgeBaseCategoryEntity> CrmMstKnowledgeBaseCategory { get;  set; }
        public IMongoCollection<CrmMstPaymentTypeEntity> CrmMstPaymentType { get;  set; }
        public IMongoCollection<CrmMstActivityCategoryEntity> CrmMstActivityCategory { get;  set; }
        public IMongoCollection<MstSystemUserEntity> MstSystemUser { get;  set; }
        public IMongoCollection<CrmMstSupportChildCategoryEntity> CrmMstSupportChildCategory { get;  set; }
        public IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefix { get;  set; }
        public IMongoCollection<CrmMstSupportStatusEntity> CrmMstSupportStatus { get;  set; }
        public IMongoCollection<CrmMstDepartmentEntity> CrmMstDepartment { get;  set; }
        public IMongoCollection<CrmMstDesignationEntity> CrmMstDesignation { get;  set; }
        public IMongoCollection<CrmMstOrganizationCategoryEntity> CrmMstOrganizationCategory { get;  set; }
        public IMongoCollection<CrmMstOrganizationGroupEntity> CrmMstOrganizationGroup { get;  set; }
        public IMongoCollection<CrmSystemCommunicationType> CrmSystemCommunicationType { get;  set; }
        public IMongoCollection<CrmMstIndustryEntity> CrmMstIndustry { get;  set; }
        public IMongoCollection<CrmSupportPriorityLogEntity> CrmSupportPriorityLog { get; set; }
        public IMongoCollection<WhatsAppMessageLog> WhatsAppMessageLog { get; set; }
        public IMongoCollection<ServiceStopEntity> ServiceStop { get; set; }
        public IMongoCollection<SpamCommunicationEntity> SpamCommunicationEntity { get; set; }
        public IMongoCollection<UserTicketWorkLogActivity> UserTicketWorkLogActivity { get; set; }
        public IMongoCollection<CrmSupportTicketIssueEntity> CrmSupportTicketIssue { get;  set; }
        public IMongoCollection<CrmActivityEntity> CrmActivity { get;  set; }
        public IMongoCollection<CrmCommunicationEntity> CrmCommunication { get;  set; }
        public IMongoCollection<CrmAddressDetailEntity> CrmAddressDetail { get;  set; }
        public IMongoCollection<CrmSupportTicketSolutionEntity> CrmSupportTicketSolution { get;  set; }
        public IMongoCollection<UserSessionManagementEntity> UserSessionManagement { get;  set; }
        public IMongoCollection<CrmMstSupportActivityStatusEntity> CrmMstSupportActivityStatus { get;  set; }
        public IMongoCollection<CrmMstSupportActivityTypeEntity> CrmMstSupportActivityType { get;  set; }
        public IMongoCollection<UserWorkLogEntity> UserWorkLog { get;  set; }
        public IMongoCollection<CrmSupportTicketLog> CrmSupportTicketLog { get;  set; }
        public IMongoCollection<CrmMstContactBookDetailEntity> CrmMstContactBookDetail { get;  set; }
        public IMongoCollection<CrmSupportTicketTransfer> CrmSupportTicketTransfer { get;  set; }
        public IMongoCollection<CrmContactJobExperienceEntity> CrmContactJobExperience { get;  set; }
        public IMongoCollection<CrmSystemAddressType> CrmSystemAddressType { get;  set; }
        public IMongoCollection<CrmSystemVisitTimeSlot> CrmSystemVisitTimeSlot { get;  set; }
        public IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationSchedule { get;  set; }
        public IMongoCollection<CrmSystemAuditLog> CrmSystemAuditLog { get;  set; }
        public IMongoCollection<UserStatusWiseTicketTransferEntity> UserStatusWiseTicketTransfer { get;  set; }
       public IMongoCollection<CrmSupportTicketUserMappingEntity> CrmSupportTicketUserMapping { get;  set; }
       public IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get;  set; }


        private void InitializeCollections(IMongoDatabase mongoDatabase, MongoDatabaseConnection mongoDatabaseSettings)
        {
            ConnectionStrings = mongoDatabaseSettings.ConnectionString;

            CrmMstBudget = mongoDatabase.GetCollection<CrmMstBudgetEntity>(mongoDatabaseSettings.MstBudgetCollectionName);
            CrmMstBusinessTrade = mongoDatabase.GetCollection<CrmMstBusinessTradeEntity>(mongoDatabaseSettings.MstMstBusinessTradeCollectionName);
            CrmMstBusinessType = mongoDatabase.GetCollection<CrmMstBusinessTypeEntity>(mongoDatabaseSettings.MstMstBusinessTypeCollectionName);
            CrmMstContactGroup = mongoDatabase.GetCollection<CrmMstContactGroupEntity>(mongoDatabaseSettings.MstContactGroupCollectionName);
            CrmMstContactType = mongoDatabase.GetCollection<CrmMstContactTypeEntity>(mongoDatabaseSettings.MstContactTypeCollectionName);
            CrmMstLeadSource = mongoDatabase.GetCollection<CrmMstLeadSourceEntity>(mongoDatabaseSettings.MstLeadSourceCollectionName);
            CrmMstLeadType = mongoDatabase.GetCollection<CrmMstLeadTypeEntity>(mongoDatabaseSettings.MstLeadTypeCollectionName);
            CrmMstOrganizationType = mongoDatabase.GetCollection<CrmMstOrganizationTypeEntity>(mongoDatabaseSettings.MstOrganizationTypeCollectionName);
            CrmMstProfession = mongoDatabase.GetCollection<CrmMstProfessionEntity>(mongoDatabaseSettings.MstProfessionCollectionName);
            CrmMstContact = mongoDatabase.GetCollection<CrmMstContactEntity>(mongoDatabaseSettings.MstContactCollectionName);
            CrmMstOrganization = mongoDatabase.GetCollection<CrmMstOrganizationEntity>(mongoDatabaseSettings.MstOrganizationCollectionName);
            CrmMstContactBook = mongoDatabase.GetCollection<CrmMstContactBookEntity>(mongoDatabaseSettings.MstContactBookCollectionName);
            CrmSupportTicket = mongoDatabase.GetCollection<CrmSupportTicketEntity>(mongoDatabaseSettings.CrmSupTicketCollectionName);
            CrmMstSupportActivity = mongoDatabase.GetCollection<CrmMstSupportActivityEntity>(mongoDatabaseSettings.CrmMstSupportActivityCollectionName);
            CrmMstSupportCategory = mongoDatabase.GetCollection<CrmMstSupportCategoryEntity>(mongoDatabaseSettings.CrmMstSupportCategoryCollectionName);
            CrmMstSupportType = mongoDatabase.GetCollection<CrmMstSupportTypeEntity>(mongoDatabaseSettings.CrmMstSupportTypeCollectionName);
            CrmMstSupportGroup = mongoDatabase.GetCollection<CrmMstSupportGroupEntity>(mongoDatabaseSettings.CrmMstSupportGroupCollectionName);
            CrmMstKnowledgeBaseCategory = mongoDatabase.GetCollection<CrmMstKnowledgeBaseCategoryEntity>(mongoDatabaseSettings.CrmMstKnowledgeBaseCollectionName);
            CrmMstPaymentType = mongoDatabase.GetCollection<CrmMstPaymentTypeEntity>(mongoDatabaseSettings.CrmMstPaymentTypeCollectionName);
            CrmMstActivityCategory = mongoDatabase.GetCollection<CrmMstActivityCategoryEntity>(mongoDatabaseSettings.CrmMstActivityCategoryCollectionName);
            MstSystemUser = mongoDatabase.GetCollection<MstSystemUserEntity>(mongoDatabaseSettings.MstSystemUserCollectionName);
            CrmMstSupportChildCategory = mongoDatabase.GetCollection<CrmMstSupportChildCategoryEntity>(mongoDatabaseSettings.CrmMstSupportChildCategoryCollectionName);
            CrmSupportPrefix = mongoDatabase.GetCollection<CrmSupportPrefixEntity>(mongoDatabaseSettings.CrmSupportPrefixCollectionName);
            CrmMstSupportStatus = mongoDatabase.GetCollection<CrmMstSupportStatusEntity>(mongoDatabaseSettings.CrmMstSupportStatusCollectionName);
            CrmMstDepartment = mongoDatabase.GetCollection<CrmMstDepartmentEntity>(mongoDatabaseSettings.CrmMstDepartmentCollectionName);
            CrmMstDesignation = mongoDatabase.GetCollection<CrmMstDesignationEntity>(mongoDatabaseSettings.CrmMstDesignationCollectionName);
            CrmMstOrganizationCategory = mongoDatabase.GetCollection<CrmMstOrganizationCategoryEntity>(mongoDatabaseSettings.CrmMstOrganizationCategoryCollectionName);
            CrmMstOrganizationGroup = mongoDatabase.GetCollection<CrmMstOrganizationGroupEntity>(mongoDatabaseSettings.CrmMstOrganizationGroupCollectionName);
            CrmSystemCommunicationType = mongoDatabase.GetCollection<CrmSystemCommunicationType>(mongoDatabaseSettings.CrmSystemCommunicationTypeCollectionName);
            CrmMstIndustry = mongoDatabase.GetCollection<CrmMstIndustryEntity>(mongoDatabaseSettings.CrmMasterIndustryCollectionName);
            CrmSupportTicketIssue = mongoDatabase.GetCollection<CrmSupportTicketIssueEntity>(mongoDatabaseSettings.CrmSupportTicketIssueCollectionName);
            CrmActivity = mongoDatabase.GetCollection<CrmActivityEntity>(mongoDatabaseSettings.CrmActivityCollectionName);
            CrmCommunication = mongoDatabase.GetCollection<CrmCommunicationEntity>(mongoDatabaseSettings.CrmCrmCommunicationCollectionName);
            CrmAddressDetail = mongoDatabase.GetCollection<CrmAddressDetailEntity>(mongoDatabaseSettings.AddressDetailCollectionName);
            CrmSupportTicketSolution = mongoDatabase.GetCollection<CrmSupportTicketSolutionEntity>(mongoDatabaseSettings.CrmSupportTicketSolutionCollectionName);
            UserSessionManagement = mongoDatabase.GetCollection<UserSessionManagementEntity>(mongoDatabaseSettings.UserSessionManagementCollectionName);
            CrmMstSupportActivityStatus = mongoDatabase.GetCollection<CrmMstSupportActivityStatusEntity>(mongoDatabaseSettings.CrmMstSupportActivityStatusCollectionName);
            CrmMstSupportActivityType = mongoDatabase.GetCollection<CrmMstSupportActivityTypeEntity>(mongoDatabaseSettings.CrmMstSupportActivityTypeCollectionName);
            UserWorkLog = mongoDatabase.GetCollection<UserWorkLogEntity>(mongoDatabaseSettings.CrmUserWorkLogCollectionName);
            CrmSupportTicketLog = mongoDatabase.GetCollection<CrmSupportTicketLog>(mongoDatabaseSettings.CrmSupportLogCollectionName);
            CrmMstContactBookDetail = mongoDatabase.GetCollection<CrmMstContactBookDetailEntity>(mongoDatabaseSettings.CrmMstContactBookDetailCollectionName);
            CrmSupportTicketTransfer = mongoDatabase.GetCollection<CrmSupportTicketTransfer>(mongoDatabaseSettings.CrmSupportTicketTransferCollectionName);
            CrmContactJobExperience = mongoDatabase.GetCollection<CrmContactJobExperienceEntity>(mongoDatabaseSettings.CrmContactJobExperienceCollectionName);
            CrmSystemAddressType = mongoDatabase.GetCollection<CrmSystemAddressType>(mongoDatabaseSettings.CrmSystemAddressTypeCollectionName);
            CrmSystemVisitTimeSlot = mongoDatabase.GetCollection<CrmSystemVisitTimeSlot>(mongoDatabaseSettings.CrmSystemVisitTimeSlotCollectionName);
            CrmCommunicationSchedule = mongoDatabase.GetCollection<CrmCommunicationScheduleEntity>(mongoDatabaseSettings.CrmCommunicationScheduleCollectionName);
            CrmSystemAuditLog = mongoDatabase.GetCollection<CrmSystemAuditLog>(mongoDatabaseSettings.CrmAuditLogCollectionName);
            UserStatusWiseTicketTransfer = mongoDatabase.GetCollection<UserStatusWiseTicketTransferEntity>(mongoDatabaseSettings.UserStatusWiseTicketTransferCollectionName);
            CrmSupportTicketUserMapping = mongoDatabase.GetCollection<CrmSupportTicketUserMappingEntity>(mongoDatabaseSettings.CrmSupportTicketUserMappingCollectionName);
            CrmSupportPriorityLog = mongoDatabase.GetCollection<CrmSupportPriorityLogEntity>(mongoDatabaseSettings.CrmSupportPriorityLogCollectionName);
            WhatsAppMessageLog = mongoDatabase.GetCollection<WhatsAppMessageLog>(mongoDatabaseSettings.WhatsAppMessageLogCollectionName);
            ServiceStop = mongoDatabase.GetCollection<ServiceStopEntity>(mongoDatabaseSettings.ServiceStopCollectionName);
            SpamCommunicationEntity = mongoDatabase.GetCollection<SpamCommunicationEntity>(mongoDatabaseSettings.ServiceStopCollectionName);
            UserTicketWorkLogActivity = mongoDatabase.GetCollection<UserTicketWorkLogActivity>(mongoDatabaseSettings.UserTicketWorkLogActivityCollectionName);
            CrmSupportPriorityEntity = mongoDatabase.GetCollection<CrmSupportPriorityEntity>(mongoDatabaseSettings.CrmSupportPriorityCollectionName);

        }

        private void CreateIndexes()
        {
            var budgetIndexKeys = Builders<CrmMstBudgetEntity>.IndexKeys.Ascending(x => x.BudgetCode);
            var budgetIndexModel = new CreateIndexModel<CrmMstBudgetEntity>(budgetIndexKeys);
            CrmMstBudget.Indexes.CreateOne(budgetIndexModel);

            // var businessTradeIndexKeys = Builders<CrmMstBusinessTradeEntity>.IndexKeys.Ascending(x => x.BusinessTradeId);
            // var businessTradeIndexModel = new CreateIndexModel<CrmMstBusinessTradeEntity>(businessTradeIndexKeys);
            // var businessUniqKeys = Builders<CrmMstBusinessTradeEntity>.IndexKeys.Ascending(x => x.BusinessTrade);
            // var businessUniqIndexModel = new CreateIndexModel<CrmMstBusinessTradeEntity>(businessUniqKeys, new CreateIndexOptions { Unique = true });
            // CrmMstBusinessTrade.Indexes.CreateMany(new[] { businessTradeIndexModel, businessUniqIndexModel });

        }

    }
}
