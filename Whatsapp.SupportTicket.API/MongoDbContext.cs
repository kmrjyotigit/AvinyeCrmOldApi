using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Whatsapp.SupportTicket.API.Entity.Ticket;
using Whatsapp.SupportTicket.API.Interface;
using CrmMstContactBookEntity = Whatsapp.SupportTicket.API.Entity.Ticket.CrmMstContactBookEntity;
using CrmSupportTicketEntity = Whatsapp.SupportTicket.API.Entity.Ticket.CrmSupportTicketEntity;


namespace Whatsapp.SupportTicket.API;

public class WhatsappDbContext : IWhatsappDbContext
{
    public WhatsappDbContext(IOptions<MongoDatabaseConnection> mongoDatabaseSetting)
    {

        var mongoClient = new MongoClient(
            mongoDatabaseSetting.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(
            mongoDatabaseSetting.Value.DatabaseName);
        var session = mongoClient.StartSession();
        ConnectionStrings = mongoDatabaseSetting.Value.ConnectionString;
        CrmActivityEntity = mongoDatabase.GetCollection<CrmActivityEntity>(
            mongoDatabaseSetting.Value.CrmActivityCollectionName);
        CrmCommunicationEntity = mongoDatabase.GetCollection<CrmCommunicationEntity>(
            mongoDatabaseSetting.Value.CrmCommunicationCollectionName);
        CrmMstContactBookEntity = mongoDatabase.GetCollection<CrmMstContactBookEntity>(
            mongoDatabaseSetting.Value.CrmMstContactBookCollectionName);

        CrmSupportPrefixEntity = mongoDatabase.GetCollection<CrmSupportPrefixEntity>(
            mongoDatabaseSetting.Value.CrmSupportPrefixCollectionName);
        CrmSupportTicketEntity = mongoDatabase.GetCollection<CrmSupportTicketEntity>(
            mongoDatabaseSetting.Value.CrmSupportTicketCollectionName);
        CrmCommunicationScheduleEntity = mongoDatabase.GetCollection<CrmCommunicationSchedule>(
            mongoDatabaseSetting.Value.CrmCommunicationScheduleCollectionName);
        WhatsAppMessageLogEntity = mongoDatabase.GetCollection<WhatsAppMessageLog>(
            mongoDatabaseSetting.Value.WhatsAppMessageLogCollectionName);
        MessageWorkflowsEntity = mongoDatabase.GetCollection<MessageWorkflowsEntity>(
            mongoDatabaseSetting.Value.MessageWorkflowsCollectionName);
        CrmSupportPriorityEntity = mongoDatabase.GetCollection<CrmSupportPriorityEntity>(
            mongoDatabaseSetting.Value.CrmSupportPriorityCollectionName);
    }
    public string ConnectionStrings { get; set; }
    public IMongoCollection<CrmActivityEntity> CrmActivityEntity { get; }
    public IMongoCollection<CrmCommunicationEntity> CrmCommunicationEntity { get; }
    public IMongoCollection<CrmMstContactBookEntity> CrmMstContactBookEntity { get; }

    public IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefixEntity { get; }
    public IMongoCollection<CrmSupportTicketEntity> CrmSupportTicketEntity { get; }
    public IMongoCollection<CrmCommunicationSchedule> CrmCommunicationScheduleEntity { get; }
    public IMongoCollection<WhatsAppMessageLog> WhatsAppMessageLogEntity { get; }
    public IMongoCollection<MessageWorkflowsEntity> MessageWorkflowsEntity { get; }
    public IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get; }
}

