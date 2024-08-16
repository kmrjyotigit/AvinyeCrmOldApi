using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Contact;
public class CrmMstContactBookDetailEntity:BaseEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_book_detail_id")] public  string?  ContactBookDetailId { get; set; }
    [BsonElement("contact_book_id")] public  string?  ContactBookId { get; set; }
    [BsonElement("communication_type")] public required string?  CommunicationType { get; set; }
    [BsonElement("communication_detail")] public required string?  CommunicationDetail { get; set; }
    [BsonElement("contact_person_id")] public  string?  ContactPersonId { get; set; }
    [BsonElement("organization_id")] public  string?  OrganizationId { get; set; }
    [BsonElement("ledger_id")] public  string?  LedgerId { get; set; }
    [BsonElement("contact_row_id")] public  string?  ContactRowId { get; set; }
    [BsonElement("company_row_id")] public  string?  CompanyRowId { get; set; }
    [BsonElement("is_call_allow")] public bool? IsCallAllow { get; set; } = true;
    [BsonElement("is_message_allow")] public bool? IsMessageAllow { get; set; } = true;
    [BsonElement("is_whatsapp_allow")] public bool? IsWhatsappAllow { get; set; } = true;
    [BsonElement("time_slot")] public  string?  TimeSlot { get; set; }
    [BsonElement("contact_priority_status")] public  string?  ContactPriorityStatus { get; set; }
    [BsonElement("contact_last_shorting_order")] public  string?  ContactLastShortingOrder { get; set; }
    [BsonElement("last_activity_date")] public  DateTime?  LastActivityDate { get; set; }

}
