

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity;

public class CrmActivityEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("activity_id")] public required string  ActivityId { get; set; }
    [BsonElement("ticket_id")] public required string TicketId { get; set; }
    [BsonElement("contact_no")] public required string? ContactNo { get; set; }
    [BsonElement("contact_book_id")] public required string? ContactBookId { get; set; }
    [BsonElement("organization_id")] public required string? OrganizationId { get; set; }
    [BsonElement("child_organization_id")] public required string? ChildOrganizationId { get; set; }
    [BsonElement("organization_name")] public required string? OrganizationName { get; set; }
    [BsonElement("contact_person_id")] public  string? ContactPersonId { get; set; }
    [BsonElement("contact_person_name")] public  string? ContactPersonName { get; set; }
    [BsonElement("contact_person_other")] public  string? ContactPersonOther { get; set; }
    [BsonElement("contact_person_other_")] public  string? ContactPersonOthers { get; set; }
    [BsonElement("activity_source_id")] public  string? ActivitySourceId { get; set; }
    [BsonElement("activity_remarks")] public  string? ActivityRemarks { get; set; }
    [BsonElement("activity_main_category_id")] public  string? ActivityMainCategoryId { get; set; }
    [BsonElement("last_activity_reference_type_id")] public  string? LastActivityReferenceTypeId { get; set; }
    [BsonElement("last_activity_reference_id")] public  string? LastActivityReferenceId { get; set; }
    [BsonElement("last_activity_status_id")] public string? LastActivityStatusId { get; set; }
    [BsonElement("last_activity_type_id")] public string? LastActivityTypeId { get; set; }
    [BsonElement("last_activity_reason_id")] public string? LastActivityReason { get; set; }
    [BsonElement("last_activity_datetime")] public  DateTime? LastActivityDateTime { get; set; }
    [BsonElement("last_activity_by_id")] public string? LastActivityById { get; set; }
}
