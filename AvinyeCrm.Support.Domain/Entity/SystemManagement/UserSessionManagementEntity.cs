using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class UserSessionManagementEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("user_id")] public  string?  UserId { get; set; }
    [BsonElement("session_id")] public  string?  SessionId { get; set; }
    [BsonElement("primary_session_id")] public  string?  PrimarySessionId { get; set; }
    [BsonElement("company_code")] public  string?  CompanyCode { get; set; }
    [BsonElement("location_code")] public  string?  LocationCode { get; set; }
    [BsonElement("branch_code")] public  string?  BranchCode { get; set; }
    [BsonElement("node_code")] public  string?  NodeCode { get; set; }
    [BsonElement("financial_year_id")] public  string?  FinancialYearId { get; set; }
    [BsonElement("session_token")] public  string?  SessionToken { get; set; }
    [BsonElement("session_life")] public  DateTime  SessionLife { get; set; }
    [BsonElement("ip_address")] public  string?  IpAddress { get; set; }
    [BsonElement("longitude")] public  string?  Longitude { get; set; }
    [BsonElement("latitude")] public  string?  Latitude { get; set; }
    [BsonElement("session_create_datetime")] public  DateTime?  SessionCreateDateTime { get; set; }
    [BsonElement("session_end_datetime")] public  DateTime?  SessionEndDateTime { get; set; }
    [BsonElement("session_is_active")] public  string?  SessionIsActive { get; set; }
    [BsonElement("session_abandon_status")] public  string?  SessionAbandonStatus { get; set; }
}
