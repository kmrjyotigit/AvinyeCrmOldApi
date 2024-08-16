

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportGroupEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_group_id")] public  string?  SupportGroupId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_group_code")] public  string?  SupportGroupCode { get; set; }
    [BsonElement("support_group")] public  string?  SupportGroup { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("master_support_group_Id")] public  string?  MasterSupportGroupId { get; set; }
    [BsonElement("support_group_sys_code")] public  string?  SupportGroupSysCode { get; set; }


}
