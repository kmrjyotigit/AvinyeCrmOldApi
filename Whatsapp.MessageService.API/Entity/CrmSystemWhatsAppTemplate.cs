using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Whatsapp.MessageService.API.Entity;

public class CrmSystemWhatsAppTemplate:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("language_code")] public required string  LanguageCode { get; set; }
    [BsonElement("phone_no_id")] public required string? PhoneNoId { get; set; }
    [BsonElement("template_id")] public required string? TemplateId { get; set; }
    [BsonElement("template_sys_code")] public required string? TemplateSysCode { get; set; }
    [BsonElement("whatsapp_api_config_id")] public required string? WhatsappApiConfigId { get; set; }
}
