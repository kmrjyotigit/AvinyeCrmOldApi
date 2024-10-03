using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.Schedule;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.Whatsapp;
using AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;
using MongoDB.Driver;


namespace AvinyeCrm.Support.Application.Shared.Interface;

public interface IWhatsappDbContext
{
    public string ConnectionStrings { get; set; }
    IMongoCollection<WhatsappMessageLogEntity> WhatsappMessageLog{ get; }
}
