
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstActivityCategoryEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("activity_category_id")] public  string?  ActivityCategoryId { get; set; }
    [BsonElement("activity_category")] public  string?  ActivityCategory { get; set; }
    [BsonElement("activity_category_code")] public  string?  ActivityCategoryCode { get; set; }
    [BsonElement("activity_category_sys_code")] public  string?  ActivityCategorySysCode { get; set; }
}
