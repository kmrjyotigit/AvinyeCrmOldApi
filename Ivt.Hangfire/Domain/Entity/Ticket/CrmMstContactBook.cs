using Ivt.Hangfire.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Ivt.Hangfire.Domain.Entity.Ticket;

public class CrmMstContactBookEntity:BaseEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_book_id")] public  string?  ContactBookId { get; init; }
    [BsonElement("communication_type")] public required string?  CommunicationType { get; set; }
    [BsonElement("communication_detail")] public required string?  CommunicationDetail { get; set; }
    [BsonElement("contact_person_name")] public  string?  ContactPersonName { get; init; }
    [BsonElement("contact_person_id")] public  string?  ContactPersonId { get; init; }
    [BsonElement("organization_name")] public string?  OrganizationName { get; init; }
    [BsonElement("organization_id")] public  string?  OrganizationId { get; init; }
    [BsonElement("ledger_name")] public string?  LedgerName { get; set; }
    [BsonElement("ledger_id")] public  string?  LedgerId { get; set; }
    [BsonElement("contact_row_id")] public  string?  ContactRowId { get; set; }
    [BsonElement("company_row_id")] public  string?  CompanyRowId { get; set; }
    [BsonElement("is_call_allow")] public bool? IsCallAllow { get; set; } = true;
    [BsonElement("is_message_allow")] public bool? IsMessageAllow { get; set; } = true;
    [BsonElement("is_whatsapp_allow")] public bool? IsWhatsappAllow { get; set; } = true;
    [BsonElement("time_slot")] public  string?  TimeSlot { get; set; }
    [BsonElement("contact_priority_status")] public  string?  ContactPriorityStatus { get; set; }
    [BsonElement("contact_last_shorting_order")] public  string?  ContactLastShortingOrder { get; set; }
    [BsonElement("ticket_no")] public  string?  TicketNo { get; set; }
    [BsonElement("ticket_id")] public  string?  TicketId { get; set; }
    [BsonElement("last_activity_reference_type_id")] public  string? LastActivityReferenceTypeId { get; set; }
    [BsonElement("last_activity_reference_id")] public  string? LastActivityReferenceId { get; set; }
    [BsonElement("last_activity_status_id")] public string? LastActivityStatusId { get; set; }
    [BsonElement("last_activity_type_id")] public string? LastActivityTypeId { get; set; }
    [BsonElement("last_activity_datetime")] public  DateTime? LastActivityDateTime { get; set; }
    [BsonElement("last_activity_by_id")] public string? LastActivityById { get; set; }
    [BsonElement("SpamStatus")] public string? SpamStatus { get; set; }
    // [BsonElement("ticket_last_activity_date")] public  DateTime?  TicketLastActivityDate { get; set; }
    // [BsonElement("ticket_last_status_id")] public  string?  TicketLastStatusId { get; set; }
    // [BsonElement("ticket_last_activity_id")] public  string?  TicketLastActivityId { get; set; }
}
