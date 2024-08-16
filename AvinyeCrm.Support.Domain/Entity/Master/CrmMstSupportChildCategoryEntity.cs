
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportChildCategoryEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_child_category_id")] public  string?  SupportChildCategoryId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_child_category_code")] public  string?  SupportChildCategoryCode { get; set; }
    [BsonElement("support_child_category")] public  string?  SupportChildCategory { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("support_category_Id")] public  string?  SupportCategoryId { get; set; }
    [BsonElement("master_support_child_category_Id")] public  string?  MasterSupportChildCategoryId { get; set; }
    [BsonElement("support_child_category_sys_code")] public  string?  SupportChildCategorySysCode { get; set; }
    [BsonElement("priority_index")] public  int?  PriorityIndex { get; set; }
    [BsonElement("support_tat")] public  string?  SupportTat { get; set; }

}
