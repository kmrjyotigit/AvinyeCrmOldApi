
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstActivityReasonEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("activity_reason_id")] public  string?  ActivityCategoryId { get; set; }
    [BsonElement("activity_reason")] public  string?  ActivityCategory { get; set; }
    [BsonElement("activity_reason_code")] public  string?  ActivityCategoryCode { get; set; }
    [BsonElement("activity_reason_sys_code")] public  string?  ActivityCategorySysCode { get; set; }
    [BsonElement("support_activity_type_id")] public  string?  SupportActivityTypeId { get; set; }
}

