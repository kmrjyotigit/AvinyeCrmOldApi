using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Whatsapp.MessageService.API.Entity;

public class MstSystemUserEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("user_id")] public  string?  UserId { get; set; }
    [BsonElement("first_name")] public  string?  FirstName { get; set; }
    [BsonElement("middle_name")] public  string?  MiddleName { get; set; }
    [BsonElement("last_name")] public  string?  LastName { get; set; }
    [BsonElement("role_code")] public  string?  RoleCode { get; set; }
    [BsonElement("login_id")] public  string?  LoginId { get; set; }
    [BsonElement("login_password")] public  string?  LoginPassword { get; set; }
    [BsonElement("email_id")] public  string?  EmailId { get; set; }
    [BsonElement("mobile_no")] public  string?  MobileNo { get; set; }
    [BsonElement("pass_code")] public  string?  PassCode { get; set; }
    [BsonElement("ticket_allotment_mode")] public  string?  TicketAllotmentMode { get; set; }
    [BsonElement("new_ticket_status")] public  string?  NewTicketStatus { get; set; }
    [BsonElement("support_activity_status")] public  List<MstSupportActivityStatus> SupportActivityStatus { get; set; }
}
public class MstSupportActivityStatus
{
    [BsonElement("support_activity_type_id")] public  string?  SupportActivityTypeId { get; set; }
    [BsonElement("ranking")] public  int?  Ranking { get; set; }
}
