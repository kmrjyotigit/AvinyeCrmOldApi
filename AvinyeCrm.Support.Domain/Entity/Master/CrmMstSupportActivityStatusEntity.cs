

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportActivityStatusEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_activity_status_id")] public  string?  SupportStatusId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_activity_status_code")] public  string?  SupportStatusCode { get; set; }
    [BsonElement("support_activity_status")] public  string?  SupportStatus { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("master_support_activity_status_Id")] public  string?  MasterSupportStatusId { get; set; }
    [BsonElement("support_activity_status_sys_code")] public  string?  SupportStatusSysCode { get; set; }


}
