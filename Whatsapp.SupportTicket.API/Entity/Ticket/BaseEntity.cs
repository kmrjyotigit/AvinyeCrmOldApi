using MongoDB.Bson.Serialization.Attributes;

namespace Whatsapp.SupportTicket.API.Entity.Ticket;

public class BaseEntity
{
    [BsonElement("is_active")] public  int?  IsActive { get; set; }
    [BsonElement("is_deleted")] public  int?  IsDeleted { get; set; }
    [BsonElement("created_by")] public  string?  CreatedBy { get; set; }
    [BsonElement("created_on")] public  DateTime?  CreatedOn { get; set; }
    [BsonElement("last_modified_by")] public  string?  LastModifiedBy { get; set; }
    [BsonElement("last_modified_on")] public  DateTime?  LastModifiedOn { get; set; }
    [BsonElement("deleted_by")] public  string?  DeletedBy { get; set; }
    [BsonElement("deleted_on")] public  DateTime?  DeletedOn { get; set; }
    [BsonElement("session_id")] public  string?  SessionId { get; set; }
    [BsonElement("company_code")] public  string?  CompanyCode { get; set; }
    [BsonElement("location_code")] public  string?  LocationCode { get; set; }
    [BsonElement("branch_code")] public  string?  BranchCode { get; set; }
    [BsonElement("node_code")] public  string?  NodeCode { get; set; }
    [BsonElement("financial_year_id")] public  string?  FinancialYearId { get; set; }
    [BsonElement("system_session_id")] public string? SystemSessionId { get; set; }
}
