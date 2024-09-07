using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class SpamCommunicationEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("CommunicationDetail")] public  string?  CommunicationDetail { get; set; }
    [BsonElement("CommunicationId")] public  string?  CommunicationId { get; set; }
    [BsonElement("StopBy")] public  string?  ServiceStopBy { get; set; }
    [BsonElement("StopDate")] public  DateTime?  ServiceStopDate { get; set; }
    [BsonElement("StopReason")] public  string?  ServiceStopReason { get; set; }
    [BsonElement("StopRemarks")] public  string?  ServiceStopRemarks { get; set; }
    [BsonElement("StartBy")] public  string?  ServiceStartBy { get; set; }
    [BsonElement("StartDate")] public  string?  ServiceStartDate { get; set; }
    [BsonElement("serviceStartReason")] public  string?  ServiceStartReason { get; set; }
    [BsonElement("serviceStartRemarks")] public  string?  ServiceStartRemarks { get; set; }
    [BsonElement("serviceStopActionType")] public  string?  ServiceStopActionType { get; set; }
    [BsonElement("sessionId")] public  string?  SessionId { get; set; }
    [BsonElement("serviceStopStatus")] public  string?  ServiceStopStatus { get; set; }
    [BsonElement("iSActive")] public  int?  IsActive { get; set; }
}
