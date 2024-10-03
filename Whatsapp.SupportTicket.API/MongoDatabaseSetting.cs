namespace Whatsapp.SupportTicket.API;

public class MongoDatabaseConnection
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string CrmMstContactBookCollectionName { get; set; } = null!;
    public string CrmCommunicationCollectionName { get; set; } = null!;
    public string CrmActivityCollectionName { get; set; } = null!;
    public string CrmMstContactBookDetailCollectionName { get; set; } = null!;
    public string CrmSupportPrefixCollectionName { get; set; } = null!;
    public string CrmSupportTicketCollectionName { get; set; } = null!;
    public string CrmCommunicationScheduleCollectionName { get; set; } = null!;
    public string WhatsAppMessageLogCollectionName { get; set; } = null!;
    public string MessageWorkflowsCollectionName { get; set; } = null!;
    public string CrmSupportPriorityCollectionName { get; set; } = null!;
}
