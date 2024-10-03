using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class CrmSupportPriorityEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_person_id")] public required string  ContactPersonId { get; set; }
    [BsonElement("organization_id")] public required string  OrganizationId { get; set; }
    [BsonElement("mobile_no")] public required string  MobileNo { get; set; }
    [BsonElement("priority_support_start_datetime")] public  DateTime?  PrioritySupportStartDateTime { get; set; }
    [BsonElement("priority_support_end_datetime")] public  DateTime?  PrioritySupportEndDateTime { get; set; }
    [BsonElement("support_status")] public required  string SupportStatus { get; set; }
}

