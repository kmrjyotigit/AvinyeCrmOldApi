using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class ServiceStopEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("serviceStopLogId")] public  string?  ServiceStopLogId { get; set; }
    [BsonElement("organizationId")] public  string?  OrganizationId { get; set; }
    [BsonElement("serviceStopBy")] public  string?  ServiceStopBy { get; set; }
    [BsonElement("serviceStopDate")] public  DateTime?  ServiceStopDate { get; set; }
    [BsonElement("serviceStopReason")] public  string?  ServiceStopReason { get; set; }
    [BsonElement("serviceStopRemarks")] public  string?  ServiceStopRemarks { get; set; }
    [BsonElement("serviceStartBy")] public  string?  ServiceStartBy { get; set; }
    [BsonElement("serviceStartDate")] public  string?  ServiceStartDate { get; set; }
    [BsonElement("serviceStartReason")] public  string?  ServiceStartReason { get; set; }
    [BsonElement("serviceStartRemarks")] public  string?  ServiceStartRemarks { get; set; }
    [BsonElement("serviceStopActionType")] public  string?  ServiceStopActionType { get; set; }
    [BsonElement("sessionId")] public  string?  SessionId { get; set; }
    [BsonElement("serviceStopStatus")] public  string?  ServiceStopStatus { get; set; }
    [BsonElement("iSActive")] public  int?  IsActive { get; set; }
}
