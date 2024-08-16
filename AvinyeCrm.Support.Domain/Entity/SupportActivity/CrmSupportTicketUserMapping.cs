using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity
{

    public class CrmSupportTicketUserMappingEntity:BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("ticket_mapping_id")] public required string TicketMappingId { get; set; }
        [BsonElement("ticket_id")] public required string TicketId { get; set; }
        [BsonElement("ticket_create_source")] public required string TicketCreateSource { get; set; }
        [BsonElement("ticket_created_by")] public string? TicketCreatedBy { get; set; }
        [BsonElement("ticket_transfer_to")] public string? TicketTransferTo { get; set; }
        [BsonElement("ticket_transfer_mode")] public string? TicketTransferMode { get; set; }
        [BsonElement("ticket_transfer_datetime")] public DateTime? TicketTransferDatetime { get; set; }
        [BsonElement("ticket_transfer_remarks")] public string? TicketTransferRemarks { get; set; }
        [BsonElement("ticket_transfer_by")] public  string? TicketTransferBy { get; set; }
        [BsonElement("ticket_priority_status")] public  string? TicketPriorityStatus { get; set; }
        [BsonElement("ticket_transfer_reason")] public  string? TicketTransferReason { get; set; }
        [BsonElement("ticket_transfer_system_code")] public  string? TicketTransferSystemCode { get; set; }
        [BsonElement("ticket_current_status")] public  string? TicketCurrentStatus { get; set; }
        [BsonElement("ticket_current_activity")] public  string? TicketCurrentActivity { get; set; }
        [BsonElement("ticket_row_status")] public  string? TicketRowStatus { get; set; }
        [BsonElement("last_activity_session_id")] public string? LastActivitySessionId { get; set; }
    }
}
