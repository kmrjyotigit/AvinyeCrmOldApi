

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstSupportActivityTypeEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_activity_type_id")] public  string?  SupportTypeId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("support_activity_type_code")] public  string?  SupportTypeCode { get; set; }
    [BsonElement("support_activity_type")] public  string?  SupportType { get; set; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
    [BsonElement("master_support_activity_type_Id")] public  string?  MasterSupportTypeId { get; set; }
    [BsonElement("support_activity_type_sys_code")] public  string?  SupportTypeSysCode { get; set; }
    [BsonElement("whatsapp_template_id")] public  string?  WhatsappTemplateId { get; set; }
    [BsonElement("support_visibility_status")] public  string?  SupportVisibilityStatus { get; set; }



}
