using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Schedule;

public class CrmCommunicationScheduleEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_book_id")] public required string  ContactBookId { get; set; }
    [BsonElement("contact_id")] public required string? ContactId { get; set; }
    [BsonElement("ledger_id")] public required string? LedgerId { get; set; }
    [BsonElement("organization_id")] public required string? OrganizationId { get; set; }
    [BsonElement("ticket_id")] public required string? TicketId { get; set; }
    [BsonElement("activity_type_id")] public  string? ActivityTypeId { get; set; }
    [BsonElement("activity_status_id")] public  string? ActivityStatusId { get; set; }
    [BsonElement("communication_detail")] public  string? CommunicationDetail { get; set; }
    [BsonElement("communication_type")] public  string? CommunicationType { get; set; }
    [BsonElement("schedule_create_by")] public  string? ScheduleCreateBy { get; set; }
    [BsonElement("schedule_create_date")] public  DateTime? ScheduleCreateDate { get; set; }
    [BsonElement("schedule_status")] public  string? ScheduleStatus { get; set; }
    [BsonElement("schedule_completed_date")] public  DateTime? ScheduleCompletedDate { get; set; }
}
