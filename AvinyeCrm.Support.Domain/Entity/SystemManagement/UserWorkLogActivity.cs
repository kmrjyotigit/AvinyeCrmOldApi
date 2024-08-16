using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class UserWorkLogEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("user_id")] public  string?  UserId { get; set; }
    [BsonElement("activity_type")] public  string?  ActivityType { get; set; }
    [BsonElement("activity_start_time")] public  DateTime?  ActivityStartTime { get; set; }
    [BsonElement("ticket_code")] public  string?  TicketCode { get; set; }
    [BsonElement("ticket_id")] public  string?  TicketId { get; set; }
    [BsonElement("start_activity_status_id")] public string? StartActivityStatusId { get; set; }
    [BsonElement("start_activity_type_id")] public string? StartActivityTypeId { get; set; }
    [BsonElement("end_activity_status_id")] public string? EndActivityStatusId { get; set; }
    [BsonElement("end_activity_type_id")] public string? EndActivityTypeId { get; set; }
    [BsonElement("start_ticket_activity_status_id")] public string? StartTicketActivityStatusId { get; set; }
    [BsonElement("start_ticket_activity_type_id")] public string? StartTicketActivityTypeId { get; set; }
    [BsonElement("end_ticket_activity_status_id")] public string? EndTicketActivityStatusId { get; set; }
    [BsonElement("end_ticket_activity_type_id")] public string? EndTicketActivityTypeId { get; set; }
    [BsonElement("activity_end_time")] public  DateTime?  ActivityEndTme { get; set; }
    [BsonElement("activity_session_id")] public  string?  ActivitySessionId { get; set; }
    [BsonElement("activity_source_form")] public  string?  ActivitySourceForm { get; set; }
}
