
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportCategoryEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_category_id")] public  string?  SupportCategoryId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_category_code")] public  string?  SupportCategoryCode { get; set; }
    [BsonElement("support_category")] public  string?  SupportCategory { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("master_support_category_Id")] public  string?  MasterSupportCategoryId { get; set; }
    [BsonElement("support_category_sys_code")] public  string?  SupportCategorySysCode { get; set; }
    [BsonElement("priority_index")] public  int?  PriorityIndex { get; set; }
    [BsonElement("support_tat")] public  string?  SupportTat { get; set; }

}
