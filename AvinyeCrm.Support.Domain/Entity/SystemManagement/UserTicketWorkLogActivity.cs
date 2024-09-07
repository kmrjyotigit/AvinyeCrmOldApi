using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class UserTicketWorkLogActivity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("TicketId")] public  string?  TicketId { get; set; }
    [BsonElement("ContactBookId")] public  string?  ContactBookId { get; set; }
    [BsonElement("ContactPersonId")] public  string?  ContactPersonId { get; set; }
    [BsonElement("OrganizationId")] public  string?  OrganizationId { get; set; }
    [BsonElement("ChildOrganizationId")] public  string?  ChildOrganizationId { get; set; }
    [BsonElement("WorkLogUniqId")] public  string?  WorkLogUniqId { get; set; }
    [BsonElement("WorkActivityStartDateTime")] public DateTime? WorkActivityStartDateTime { get; set; }
    [BsonElement("WorkActivityEndDateTime")] public DateTime? WorkActivityEndDateTime { get; set; }
    [BsonElement("CloseMode")] public string? CloseMode { get; set; }
    [BsonElement("CurrentStatus")] public string? CurrentStatus { get; set; }
    [BsonElement("UserId")] public string? UserId { get; set; }
    [BsonElement("ActivityDetail")] public  List<UserTicketWorkLogActivityDetail>? ActivityDetail { get; set; }
}
public class UserTicketWorkLogActivityDetail
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("ActTicketId")] public  string?  ActivityTicketId { get; set; }
    [BsonElement("ActWorkLogUniqId")] public  string?  ActivityWorkLogUniqId { get; set; }
    [BsonElement("ActSessionId")] public  string?  ActivitySessionId { get; set; }
    [BsonElement("ActActivityId")] public string? ActivityActivityId { get; set; }
    [BsonElement("ActActivityStatusCode")] public string? ActivityStatusCode { get; set; }
    [BsonElement("ActActivityTypeCode")] public string? ActivityTypeCode { get; set; }
    [BsonElement("ActActivityContactBookId")] public  string?  ActivityContactBookId { get; set; }
    [BsonElement("ActActivityContactPersonId")] public  string?  ActivityContactPersonId { get; set; }
    [BsonElement("ActActivityOrganizationId")] public  string?  ActivityOrganizationId { get; set; }
    [BsonElement("ActActivityChildOrganizationId")] public  string?  ActivityChildOrganizationId { get; set; }
    [BsonElement("ActUserId")] public string? ActivityUserId { get; set; }
}
