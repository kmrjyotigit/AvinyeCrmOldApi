using MongoDB.Driver;
using Whatsapp.SupportTicket.API.Entity.Ticket;


namespace Whatsapp.SupportTicket.API.Interface;

public interface IWhatsappDbContext
{
    public string ConnectionStrings { get; set; }
    IMongoCollection<CrmActivityEntity> CrmActivityEntity { get; }
    IMongoCollection<CrmCommunicationEntity> CrmCommunicationEntity { get; }
    IMongoCollection<CrmMstContactBookEntity> CrmMstContactBookEntity { get; }
    IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefixEntity { get; }
    IMongoCollection<CrmSupportTicketEntity> CrmSupportTicketEntity { get; }
    IMongoCollection<CrmCommunicationSchedule> CrmCommunicationScheduleEntity { get; }
    IMongoCollection<WhatsAppMessageLog> WhatsAppMessageLogEntity { get; }
    IMongoCollection<MessageWorkflowsEntity> MessageWorkflowsEntity { get; }
    IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get; }
}
