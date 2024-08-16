using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity;

public class CrmSupportTicketLog:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("user_id")] public  string?  UserId { get; set; }
    [BsonElement("ticket_id")] public  string?  TicketId { get; set; }
    [BsonElement("activity_type")] public  string?  ActivityType { get; set; }
    [BsonElement("activity_start_time")] public  DateTime?  ActivityStartTime { get; set; }
    [BsonElement("last_activity_status_id")] public string? LastActivityStatusId { get; set; }
    [BsonElement("last_activity_type_id")] public string? LastActivityTypeId { get; set; }
    [BsonElement("activity_end_time")] public  DateTime?  ActivityEndTme { get; set; }
    [BsonElement("activity_session_id")] public  string?  ActivitySessionId { get; set; }
}
