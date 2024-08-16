using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Whatsapp.MessageService.API.Entity;

public class CrmSystemWhatsAppApiConfig:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("api_end_point")] public required string  ApiEndPoint { get; set; }
    [BsonElement("api_token")] public required string? ApiToken { get; set; }
    [BsonElement("api_token_type")] public required string? ApiTokenType { get; set; }
    [BsonElement("api_version")] public required string? ApiVersion { get; set; }
    [BsonElement("company_id")] public required string? CompanyId { get; set; }
    [BsonElement("host_name")] public  string? HostName { get; set; }
    [BsonElement("phone_no")] public  string? PhoneNo { get; set; }
    [BsonElement("phone_no_id")] public  string? PhoneNoId { get; set; }
}
