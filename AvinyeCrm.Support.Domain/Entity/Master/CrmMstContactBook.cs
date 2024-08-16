

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstContactBookEntity:BaseEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_book_id")] public  string?  ContactBookId { get; set; }
    [BsonElement("contact_no")] public required string?  ContactNo { get; set; }
    [BsonElement("contact_person_name")] public  string?  ContactPersonName { get; set; }
    [BsonElement("contact_person_id")] public  string?  ContactPersonId { get; set; }
    [BsonElement("organization_name")] public string?  OrganizationName { get; set; }
    [BsonElement("organization_id")] public  string?  OrganizationId { get; set; }
    [BsonElement("ledger_name")] public string?  LedgerName { get; set; }
    [BsonElement("ledger_id")] public  string?  LedgerId { get; set; }
    [BsonElement("contact_row_id")] public  string?  ContactRowId { get; set; }
    [BsonElement("company_row_id")] public  string?  CompanyRowId { get; set; }
    [BsonElement("ticket_no")] public  string?  TicketNo { get; set; }
    [BsonElement("ticket_id")] public  string?  TicketId { get; set; }
    [BsonElement("ticket_last_status_id")] public  string?  TicketLastStatusId { get; set; }
    [BsonElement("support_status_id")] public  string?  SupportStatusId { get; set; }
}
