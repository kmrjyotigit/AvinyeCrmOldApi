using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Contact;
public class CrmContactJobExperienceEntity:BaseEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_Job_experience_id")] public  string?  ContactJobExperienceId { get; set; }
    [BsonElement("contact_book_id")] public  string?  ContactBookId { get; set; }
    [BsonElement("ledger_id")] public  string?  LedgerId { get; set; }
    [BsonElement("contact_person_id")] public  string?  ContactPersonId { get; set; }
    [BsonElement("organization_id")] public  string?  OrganizationId { get; set; }
    [BsonElement("designation_id")] public  string?  DesignationId { get; set; }
    [BsonElement("department_id")] public  string?  DepartmentId { get; set; }
    [BsonElement("profession_id")] public  string?  ProfessionId { get; set; }
    [BsonElement("is_primary")] public  bool?  IsPrimary { get; set; }
    [BsonElement("is_current")] public  bool?  IsCurrent { get; set; }
    [BsonElement("job_start_date")] public required DateTime?  JobStartDate { get; set; }
    [BsonElement("job_end_date")] public required DateTime?  JobEndDate { get; set; }
}
