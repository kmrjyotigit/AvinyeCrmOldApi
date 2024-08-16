
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportActivityEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_activity_id")] public  string?  SupportActivityId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_activity_code")] public  string?  SupportActivityCode { get; set; }
    [BsonElement("support_activity_type")] public  string?  SupportActivityType { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("support_activity")] public  string?  SupportActivity { get; set; }
    [BsonElement("master_support_activity_id")] public  string?  MasterSupportActivityId { get; set; }
    [BsonElement("support_sys_code")] public  string?  SupportSysCode { get; set; }
    [BsonElement("support_priority")] public  string?  SupportPriority { get; set; }
}
