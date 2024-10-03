using Ivt.Hangfire.Domain.Entity.Ticket;
using MongoDB.Driver;



namespace Ivt.Hangfire.Interface;

public interface ICrMDbContext
{
    public string ConnectionStrings { get; set; }
    IMongoCollection<CrmActivityEntity> CrmActivityEntity { get; }
    IMongoCollection<CrmCommunicationEntity> CrmCommunicationEntity { get; set; }
    IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefixEntity { get; set; }
    IMongoCollection<CrmSupportTicketEntity> CrmSupportTicketEntity { get; set; }
    IMongoCollection<CrmMstContactBookEntity> CrmMstContactBookEntity { get; set; }
    IMongoCollection<CrmIvrApiLogDataEntity> CrmIvrApiLogDataEntity { get; set; }
    IMongoCollection<ConfigApiDetailEntity> ConfigApiDetailEntity { get; set; }
    IMongoCollection<CrmMstContactBookDetailEntity> CrmContactBookDetailEntity { get; set; }
    IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationScheduleEntity { get; set; }
    IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get; set; }
}
