using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemManagement;

public class UserStatusWiseTicketTransferEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("support_activity_type_id")] public  string?  SupportActivityTypeId { get; set; }
    [BsonElement("user_id")] public  string?  UserId { get; set; }
    [BsonElement("tanking")] public  string?  Ranking { get; set; }
}
