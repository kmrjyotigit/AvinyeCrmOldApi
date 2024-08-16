using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Whatsapp.MessageService.API.Entity;
using Whatsapp.MessageService.API.Interface;

namespace Whatsapp.MessageService.API;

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
        CrmCommunicationScheduleEntity = mongoDatabase.GetCollection<CrmCommunicationScheduleEntity>(
            mongoDatabaseSetting.Value.CrmCommunicationScheduleCollectionName);
        CrmSystemWhatsAppApiConfig = mongoDatabase.GetCollection<CrmSystemWhatsAppApiConfig>(
            mongoDatabaseSetting.Value.CrmSystemWhatsAppApiConfigCollectionName);
        CrmSystemWhatsAppTemplate = mongoDatabase.GetCollection<CrmSystemWhatsAppTemplate>(
            mongoDatabaseSetting.Value.CrmSystemWhatsAppTemplateCollectionName);
        CrmSupportTicket = mongoDatabase.GetCollection<CrmSupportTicketEntity>(
            mongoDatabaseSetting.Value.CrmSupTicketCollectionName);

        CrmMstSupportActivityType = mongoDatabase.GetCollection<CrmMstSupportActivityType>(
            mongoDatabaseSetting.Value.CrmMstSupportActivityTypeCollectionName);
        CrmMstContactBook = mongoDatabase.GetCollection<CrmMstContactBookEntity>(
            mongoDatabaseSetting.Value.CrmMstContactBookCollectionName);
        MstSystemUserEntity = mongoDatabase.GetCollection<MstSystemUserEntity>(
            mongoDatabaseSetting.Value.MstSystemUserEntityCollectionName);
    }
    public string ConnectionStrings { get; set; }
    public IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationScheduleEntity { get; }
    public IMongoCollection<CrmSystemWhatsAppApiConfig> CrmSystemWhatsAppApiConfig { get; }
    public IMongoCollection<CrmSystemWhatsAppTemplate> CrmSystemWhatsAppTemplate { get; }
    public IMongoCollection<CrmSupportTicketEntity> CrmSupportTicket { get; set; }
    public IMongoCollection<CrmMstContactBookEntity> CrmMstContactBook { get; set; }

    public IMongoCollection<CrmMstSupportActivityType> CrmMstSupportActivityType { get; set; }
    public IMongoCollection<MstSystemUserEntity> MstSystemUserEntity { get; set; }
}

