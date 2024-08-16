using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemSettings;

public class CrmSystemAuditLog:BaseEntity
{
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
        [BsonElement("user_id")]  public required string UserId { get; set; }
        [BsonElement("action")] public required string Action { get; set; }
        [BsonElement("entity_id")] public required string EntityId { get; set; }
        [BsonElement("entity_type")] public required string EntityType { get; set; }
        [BsonElement("time_stamp")] public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        [BsonElement("changes")]  public  string? Changes { get; set; }
        [BsonElement("old_data")]  public  string? OldData { get; set; }
        [BsonElement("new_data")]  public string? NewData { get; set; }

}
