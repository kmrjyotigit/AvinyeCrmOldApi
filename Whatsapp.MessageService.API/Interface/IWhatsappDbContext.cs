using MongoDB.Driver;
using Whatsapp.MessageService.API.Entity;

namespace Whatsapp.MessageService.API.Interface;

public interface IWhatsappDbContext
{
    public string ConnectionStrings { get; set; }
    IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationScheduleEntity { get; }
    IMongoCollection<CrmSystemWhatsAppApiConfig> CrmSystemWhatsAppApiConfig { get; }
    IMongoCollection<CrmSystemWhatsAppTemplate> CrmSystemWhatsAppTemplate { get; }
    IMongoCollection<CrmSupportTicketEntity> CrmSupportTicket { get; set; }
    IMongoCollection<CrmMstContactBookEntity> CrmMstContactBook { get; set; }
    IMongoCollection<CrmMstSupportActivityType> CrmMstSupportActivityType { get; set; }
    IMongoCollection<MstSystemUserEntity> MstSystemUserEntity { get; set; }
}
