namespace IVR.Service.Domain.Entity.DB;

public class MongoDatabaseConnection
{
        public string ConnectionString { get; set; } = "mongodb+srv://kmrjyoti:VIzhoYqWNPyFQ2cg@cluster0.q3laozz.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0";
        public string DatabaseName { get; set; } = "avinyacrmDemo1";
        public string CrmActivityEntityCollectionName { get; set; } = "CrmActivity";
        public string CrmCommunicationEntityCollectionName { get; set; } = "CrmCommunication";
        public string CrmSupportPrefixEntityCollectionName { get; set; } = "CrmSupportPrefix";
        public string CrmSupportTicketEntityCollectionName { get; set; } = "CrmSupportTicket";
        public string CrmMstContactBookEntityCollectionName { get; set; } = "CrmMstContactBook";
        public string CrmIvrApiLogEntityCollectionName { get; set; } = "CrmIvrApiLog";
        public string ConfigApiDetailEntityCollectionName { get; set; } = "ConfigApiDetail";
        public string CrmMstContactBookDetailEntityCollectionName { get; set; } = "CrmMstContactBookDetail";
        public string CrmCommunicationScheduleEntityCollectionName { get; set; } = "CrmCommunicationSchedule";
        public string CrmSupportPriorityEntityCollectionName { get; set; } = "CrmSupportPriority";

}
