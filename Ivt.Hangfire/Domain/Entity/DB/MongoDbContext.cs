using Ivt.Hangfire.Domain.Entity.Ticket;
using Ivt.Hangfire.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ConfigApiDetailEntity = Ivt.Hangfire.Domain.Entity.Ticket.ConfigApiDetailEntity;
using CrmActivityEntity = Ivt.Hangfire.Domain.Entity.Ticket.CrmActivityEntity;
using CrmCommunicationEntity = Ivt.Hangfire.Domain.Entity.Ticket.CrmCommunicationEntity;
using CrmIvrApiLogDataEntity = Ivt.Hangfire.Domain.Entity.Ticket.CrmIvrApiLogDataEntity;
using CrmMstContactBookEntity = Ivt.Hangfire.Domain.Entity.Ticket.CrmMstContactBookEntity;
using CrmSupportPrefixEntity = Ivt.Hangfire.Domain.Entity.Ticket.CrmSupportPrefixEntity;
using CrmSupportTicketEntity = Ivt.Hangfire.Domain.Entity.Ticket.CrmSupportTicketEntity;

namespace Ivt.Hangfire.Domain.Entity.DB;

public class CrmDbContext : ICrMDbContext
{
    public CrmDbContext(IOptions<MongoDatabaseConnection> mongoDatabaseSetting)
    {
        var mongoClient = new MongoClient(
            mongoDatabaseSetting.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(
            mongoDatabaseSetting.Value.DatabaseName);
        var session = mongoClient.StartSession();
        ConnectionStrings = mongoDatabaseSetting.Value.ConnectionString;
        CrmActivityEntity = mongoDatabase.GetCollection<CrmActivityEntity>(
            mongoDatabaseSetting.Value.CrmActivityEntityCollectionName);

        CrmCommunicationEntity = mongoDatabase.GetCollection<CrmCommunicationEntity>(
            mongoDatabaseSetting.Value.CrmCommunicationEntityCollectionName);
        // var indexKeysComunicationIdDefinition = Builders<CrmCommunicationEntity>.IndexKeys.Ascending(u => u.CommunicationId);
        // var comunicationIdOptions = new CreateIndexOptions { Unique = true };
        // var comunicationIdModel = new CreateIndexModel<CrmCommunicationEntity>(indexKeysComunicationIdDefinition, comunicationIdOptions);
        // CrmCommunicationEntity.Indexes.CreateOne(comunicationIdModel);

        CrmSupportPrefixEntity = mongoDatabase.GetCollection<CrmSupportPrefixEntity>(
            mongoDatabaseSetting.Value.CrmSupportPrefixEntityCollectionName);
        // var indexKeysSupportPrefixDefinition = Builders<CrmSupportPrefixEntity>.IndexKeys.Ascending(u => u.TicketPrefix);
        // var supportPrefixOptions = new CreateIndexOptions { Unique = true };
        // var supportPrefixModel = new CreateIndexModel<CrmSupportPrefixEntity>(indexKeysSupportPrefixDefinition, supportPrefixOptions);
        // CrmSupportPrefixEntity.Indexes.CreateOne(supportPrefixModel);

        CrmSupportTicketEntity = mongoDatabase.GetCollection<CrmSupportTicketEntity>(
            mongoDatabaseSetting.Value.CrmSupportTicketEntityCollectionName);
        // var indexKeysSupportTicketDefinition = Builders<CrmSupportTicketEntity>.IndexKeys.Ascending(u => u.TicketId);
        // var supportTicketOptions = new CreateIndexOptions { Unique = true };
        // var supportTicketModel = new CreateIndexModel<CrmSupportTicketEntity>(indexKeysSupportTicketDefinition, supportTicketOptions);
        // CrmSupportTicketEntity.Indexes.CreateOne(supportTicketModel);

        CrmMstContactBookEntity = mongoDatabase.GetCollection<CrmMstContactBookEntity>(
            mongoDatabaseSetting.Value.CrmMstContactBookEntityCollectionName);
        // var indexKeyContactBookContactNoDefinition = Builders<CrmMstContactBookEntity>.IndexKeys.Ascending(u => u.CommunicationDetail);
        // var contactBookContactNoOptions = new CreateIndexOptions { Unique = true };
        // var contactBookContactNoModel = new CreateIndexModel<CrmMstContactBookEntity>(indexKeyContactBookContactNoDefinition, contactBookContactNoOptions);
        // CrmMstContactBookEntity.Indexes.CreateOne(contactBookContactNoModel);
        CrmIvrApiLogDataEntity = mongoDatabase.GetCollection<CrmIvrApiLogDataEntity>(
            mongoDatabaseSetting.Value.CrmIvrApiLogEntityCollectionName);
        ConfigApiDetailEntity = mongoDatabase.GetCollection<ConfigApiDetailEntity>(
            mongoDatabaseSetting.Value.ConfigApiDetailEntityCollectionName);
        CrmContactBookDetailEntity = mongoDatabase.GetCollection<CrmMstContactBookDetailEntity>(
            mongoDatabaseSetting.Value.CrmMstContactBookDetailEntityCollectionName);
        CrmCommunicationScheduleEntity = mongoDatabase.GetCollection<CrmCommunicationScheduleEntity>(
            mongoDatabaseSetting.Value.CrmCommunicationScheduleEntityCollectionName);
        CrmSupportPriorityEntity = mongoDatabase.GetCollection<CrmSupportPriorityEntity>(
            mongoDatabaseSetting.Value.CrmSupportPriorityEntityCollectionName);
    }
    public string ConnectionStrings { get; set; }
    public IMongoCollection<CrmActivityEntity> CrmActivityEntity { get; }
    public IMongoCollection<CrmCommunicationEntity> CrmCommunicationEntity { get; set; }
    public IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefixEntity { get; set; }
    public IMongoCollection<CrmSupportTicketEntity> CrmSupportTicketEntity { get; set; }
    public IMongoCollection<CrmMstContactBookEntity> CrmMstContactBookEntity { get; set; }
    public IMongoCollection<CrmIvrApiLogDataEntity> CrmIvrApiLogDataEntity { get; set; }
    public IMongoCollection<ConfigApiDetailEntity> ConfigApiDetailEntity { get; set; }
    public IMongoCollection<CrmMstContactBookDetailEntity> CrmContactBookDetailEntity { get; set; }
    public IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationScheduleEntity { get; set; }
    public IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get; set; }
}

