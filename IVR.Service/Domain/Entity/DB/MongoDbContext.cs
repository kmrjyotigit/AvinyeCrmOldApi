using IVR.Service.Domain.Entity.Ticket;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ConfigApiDetailEntity = IVR.Service.Domain.Entity.Ticket.ConfigApiDetailEntity;
using CrmActivityEntity = IVR.Service.Domain.Entity.Ticket.CrmActivityEntity;
using CrmCommunicationEntity = IVR.Service.Domain.Entity.Ticket.CrmCommunicationEntity;
using CrmIvrApiLogDataEntity = IVR.Service.Domain.Entity.Ticket.CrmIvrApiLogDataEntity;
using CrmMstContactBookEntity = IVR.Service.Domain.Entity.Ticket.CrmMstContactBookEntity;
using CrmSupportPrefixEntity = IVR.Service.Domain.Entity.Ticket.CrmSupportPrefixEntity;
using CrmSupportTicketEntity = IVR.Service.Domain.Entity.Ticket.CrmSupportTicketEntity;

namespace IVR.Service.Domain.Entity.DB;

public class MongoDbContext 
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IMongoDatabase mongoDatabase)
    {
        var client = new MongoClient( "mongodb+srv://kmrjyoti:VIzhoYqWNPyFQ2cg@cluster0.q3laozz.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
        _database = client.GetDatabase("avinyacrmDemo1");

        // Initialize collections
        CrmActivityEntity = _database.GetCollection<CrmActivityEntity>("CrmActivity");
        CrmCommunicationEntity = _database.GetCollection<CrmCommunicationEntity>("CrmCommunication");
        CrmSupportPrefixEntity = _database.GetCollection<CrmSupportPrefixEntity>("CrmSupportPrefix");
        CrmSupportTicketEntity = _database.GetCollection<CrmSupportTicketEntity>("CrmSupportTicket");
        CrmMstContactBookEntity = _database.GetCollection<CrmMstContactBookEntity>("CrmMstContactBook");
        CrmIvrApiLogDataEntity = _database.GetCollection<CrmIvrApiLogDataEntity>("CrmIvrApiLogData");
        ConfigApiDetailEntity = _database.GetCollection<ConfigApiDetailEntity>("ConfigApiDetail");
        CrmContactBookDetailEntity = _database.GetCollection<CrmMstContactBookDetailEntity>("CrmMstContactBookDetail");
        CrmCommunicationScheduleEntity = _database.GetCollection<CrmCommunicationScheduleEntity>("CrmCommunicationSchedule");
        CrmSupportPriorityEntity = _database.GetCollection<CrmSupportPriorityEntity>("CrmSupportPriority");
    }

    public IMongoCollection<CrmActivityEntity> CrmActivityEntity { get; }
    public IMongoCollection<CrmCommunicationEntity> CrmCommunicationEntity { get; }
    public IMongoCollection<CrmSupportPrefixEntity> CrmSupportPrefixEntity { get; }
    public IMongoCollection<CrmSupportTicketEntity> CrmSupportTicketEntity { get; }
    public IMongoCollection<CrmMstContactBookEntity> CrmMstContactBookEntity { get; }
    public IMongoCollection<CrmIvrApiLogDataEntity> CrmIvrApiLogDataEntity { get; }
    public IMongoCollection<ConfigApiDetailEntity> ConfigApiDetailEntity { get; }
    public IMongoCollection<CrmMstContactBookDetailEntity> CrmContactBookDetailEntity { get; }
    public IMongoCollection<CrmCommunicationScheduleEntity> CrmCommunicationScheduleEntity { get; }
    public IMongoCollection<CrmSupportPriorityEntity> CrmSupportPriorityEntity { get; }
}

