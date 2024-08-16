using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity;

public class CrmCommunicationEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("communication_id")] public required string  CommunicationId { get; set; }
    [BsonElement("communication_category")] public required string  CommunicationCategory { get; set; }
    [BsonElement("activity_id")] public required string  ActivityId { get; set; }
    [BsonElement("ticket_id")] public required string TicketId { get; set; }
    [BsonElement("mobile_email_to")] public required string? MobileEmailTo { get; set; }
    [BsonElement("mobile_email_from")] public required string? MobileEmailFrom { get; set; }
    [BsonElement("communication_time"),BsonRepresentation(BsonType.DateTime)] public required DateTime CommunicationTime { get; set; }
    [BsonElement("contact_person_to")] public required string? ContactPersonTo { get; set; }
    [BsonElement("contact_person_from")] public required string? ContactPersonFrom { get; set; }
    [BsonElement("communication_type")] public required string CommunicationType { get; set; }
    [BsonElement("communication_status")] public required string CommunicationStatus { get; set; }
    [BsonElement("created_by")] public string? CreatedBy { get; set; } = null;
    [BsonElement("system_session_id")] public string? SystemSessionId { get; set; } = null;
    [BsonElement("created_on"),BsonRepresentation(BsonType.DateTime)] public DateTime? CreatedOn { get; set; } = null;
    [BsonElement("communication_main_category")] public string? CommunicationMainCategory { get; set; } = null;
    [BsonElement("communication_system_category")] public string? CommunicationSystemCategory { get; set; } = null;
}
