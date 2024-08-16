using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Ivt.Hangfire.Domain.Entity.Ticket;

public class ConfigApiDetailEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("api_type")] public required string  ApiType { get; set; }
    [BsonElement("provider_name")] public required string  ProviderName { get; set; }
    // [BsonElement("api_id")] public required string  ApiId { get; set; }
    // [BsonElement("api_type")] public required string  ApiType { get; set; }
    // [BsonElement("api_base_url")] public required string  ApiBaseUrl { get; set; }
    // [BsonElement("api_version")] public required string  ApiVersion { get; set; }
    // [BsonElement("api_user_id")] public required string  ApiUserId { get; set; }
    // [BsonElement("api_password")] public required string  ApiPassword { get; set; }
    // [BsonElement("api_token")] public required string  ApiToken { get; set; }
    // [BsonElement("api_token_type")] public required string  ApiTokenType { get; set; }
    // [BsonElement("api_phone_no")] public required string  ApiPhoneNo { get; set; }
    // [BsonElement("api_phone_no_id")] public required string  ApiPhoneNoId { get; set; }
    // [BsonElement("api_security_key")] public required string  ApiSecurityKey { get; set; }

}

public class IvrKnowlarityApiDetail
{
     [BsonElement("header_channel_name")] public required string  HeaderChannelName { get; set; }
     [BsonElement("header_channel_value")] public required string  HeaderChannelValue { get; set; }
     [BsonElement("header_channel_apikey_name")] public required string  HeaderChannelApikeyName { get; set; }
     [BsonElement("header_channel_apikey_value")] public required string  HeaderChannelApikeyValue { get; set; }
     // [BsonElement("header_channel_apikey_value")] public required string  HeaderChannelApikeyValue { get; set; }
}
