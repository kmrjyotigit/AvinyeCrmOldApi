
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.KnowledgeBase;

public class CrmMstKnowledgeBaseCategoryEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("knowledge_base_category_id")] public  string?  KnowledgeBaseCategoryId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("knowledge_base_category_code")] public  string?  KnowledgeBaseCategoryCode { get; set; }
    [BsonElement("support_category_id")] public  string?  SupportCategoryId { get; set; }
    [BsonElement("support_child_category_id")] public  string?  SupportChildCategoryId { get; set; }
    [BsonElement("support_category")] public  string?  SupportCategory { get; set; }
    [BsonElement("support_type_id")] public  string?  SupportTypeId { get; set; }
    [BsonElement("support_group_id")] public  string?  SupportGroupId { get; set; }
    [BsonElement("knowledge_base_category")] public  string?  KnowledgeBaseCategory { get; set; }
    [BsonElement("knowledge_base_category_short_detail")] public  string?  KnowledgeBaseCategoryShortDetail { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("priority_index")] public  int?  PriorityIndex { get; set; }
    [BsonElement("support_tat")] public  string?  SupportTat { get; set; }
}
