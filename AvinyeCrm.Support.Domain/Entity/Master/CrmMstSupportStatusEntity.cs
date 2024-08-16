
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportStatusEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_status_id")] public  string?  SupportStatusId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_status_code")] public  string?  SupportStatusCode { get; set; }
    [BsonElement("support_status_type")] public  string?  SupportStatusType { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("support_status")] public  string?  SupportStatus { get; set; }
    [BsonElement("master_support_status_id")] public  string?  MasterSupportStatusId { get; set; }
    [BsonElement("support_sys_code")] public  string?  SupportSysCode { get; set; }
    [BsonElement("support_priority")] public  string?  SupportPriority { get; set; }
}
