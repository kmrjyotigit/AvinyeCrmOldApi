using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity
{

    public class CrmSupportTicketTransfer:BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("ticket_allotment_id")] public required string TicketAllotmentId { get; set; }
        [BsonElement("ticket_id")] public required string TicketId { get; set; }
        [BsonElement("activity_id")] public required string ActivityId { get; set; }
        [BsonElement("ticket_allotment_from_id")] public string? TicketAllotmentFromId { get; set; }
        [BsonElement("ticket_allotment_to_id")] public string? TicketAllotmentToId { get; set; }
        [BsonElement("ticket_allotment_type")] public string? TicketAllotmentType { get; set; }
        [BsonElement("ticket_allotment_category")] public string? TicketAllotmentCategory { get; set; }
        [BsonElement("ticket_allotment_remarks")] public string? TicketAllotmentRemarks { get; set; }
        [BsonElement("ticket_allotment_datetime")] public  DateTime? TicketAllotmentDatetime { get; set; }
        [BsonElement("ticket_priority_status")] public  string? TicketPriorityStatus { get; set; }
        [BsonElement("reminder_datetime")] public  DateTime? ReminderDateTime { get; set; }
        [BsonElement("reminder_status")] public  string? ReminderStatus { get; set; }

    }
}
