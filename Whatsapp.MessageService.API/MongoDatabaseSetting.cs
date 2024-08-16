namespace Whatsapp.MessageService.API;

public class MongoDatabaseConnection
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string CrmCommunicationScheduleCollectionName { get; set; } = null!;
    public string CrmSystemWhatsAppApiConfigCollectionName { get; set; } = null!;
    public string CrmSystemWhatsAppTemplateCollectionName { get; set; } = null!;
    public string CrmSupTicketCollectionName { get; set; } = null!;
    public string CrmMstContactBookCollectionName { get; set; } = null!;
    public string CrmMstSupportActivityTypeCollectionName { get; set; } = null!;
    public string MstSystemUserEntityCollectionName { get; set; } = null!;
}
