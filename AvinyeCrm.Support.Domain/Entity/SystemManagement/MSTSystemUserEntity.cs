using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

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
    [BsonElement("support_activity_statuss")] public  MstSupportTicketPriorityes SupportActivityStatuss { get; set; }
}
public class MstSupportTicketPriority
{
    [BsonElement("PriorityTicketTransfer")] public  string?  PriorityTicketTransfer { get; set; }
    [BsonElement("PriorityTicketTransferRank")] public  int?  PriorityTicketTransferRank { get; set; }
    [BsonElement("PriorityTicketTransferDetail")] public  string?  PriorityTicketTransferDetail { get; set; }
    [BsonElement("PriorityTicketTransferStatus")] public  bool?  PriorityTicketTransferStatus { get; set; }


}
public class MstSupportActivityStatus
{
    [BsonElement("support_activity_type_id")] public  string?  SupportActivityTypeId { get; set; }
    [BsonElement("ranking")] public  int?  Ranking { get; set; }
}

public class MstSupportTicketPriorityes
{
    [BsonElement("highPriorityTicketTransfer")] public  string?  HighPriorityTicketTransfer { get; set; }
    [BsonElement("highPriorityTicketTransferRank")] public  int?  HighPriorityTicketTransferRank { get; set; }
    [BsonElement("highPriorityTicketTransferDetail")] public  priorityTicketTransferDetail?  HighPriorityTicketTransferDetail { get; set; }
    [BsonElement("highPriorityTicketTransferStatus")] public  bool?  HighPriorityTicketTransferStatus { get; set; }
    [BsonElement("priorityTicketTransfer")] public  string?  PriorityTicketTransfer { get; set; }
    [BsonElement("priorityTicketTransferRank")] public  int?  PriorityTicketTransferRank { get; set; }
    [BsonElement("priorityTicketTransferDetail")] public  priorityTicketTransferDetail?  PriorityTicketTransferDetail { get; set; }
    [BsonElement("priorityTicketTransferStatus")] public  bool?  PriorityTicketTransferStatus { get; set; }

    [BsonElement("prioritySelf")] public  string?  PrioritySelf { get; set; }
    [BsonElement("prioritySelfRank")] public  int?  PrioritySelfRank { get; set; }
    [BsonElement("prioritySelfDetail")] public  List<prioritySelfDetail>? PrioritySelfDetail { get; set; }
    [BsonElement("prioritySelfStatus")] public  bool?  PrioritySelfStatus { get; set; }

    [BsonElement("priorityShuffle")] public  string?  PriorityShuffle { get; set; }
    [BsonElement("priorityShuffleSelfRank")] public  int?  PriorityShuffleSelfRank { get; set; }
    [BsonElement("priorityShuffleSelfDetail")] public  List<priorityShuffleSelfDetail>?  PriorityShuffleSelfDetail { get; set; }
    [BsonElement("priorityShuffleSelfStatus")] public  bool?  PriorityShuffleSelfStatus { get; set; }
}
public class priorityTicketTransferDetail
{
    [BsonElement("activityTypeId")] public  string?  ActivityTypeId { get; set; }
    [BsonElement("ranking")] public  int?  Ranking { get; set; }
}
public class prioritySelfDetail
{
    [BsonElement("activityTypeId")] public  string?  ActivityTypeId { get; set; }
    [BsonElement("ranking")] public  int?  Ranking { get; set; }
}
public class priorityShuffleSelfDetail
{
    [BsonElement("shuffleIndex")] public  int?  ShuffleIndex { get; set; }
    [BsonElement("activityTypeId")] public  string?  SupportActivityTypeId { get; set; }
    [BsonElement("ranking")] public  int?  Ranking { get; set; }
    [BsonElement("count")] public  int?  Count { get; set; }
}

