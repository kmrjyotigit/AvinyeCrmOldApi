using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;

public class WhatsAppMessageLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("messageLogId")] public  string?  MessageLogId { get; set; }
    [BsonElement("ticketId")] public  string?  TicketId { get; set; }
    [BsonElement("phoneNoId")] public  string?  PhoneNoId { get; set; }
    [BsonElement("parentMessageId")] public  string?  ParentMessageId { get; set; }
    [BsonElement("messageFrom")] public  string?  MessageFrom { get; set; }
    [BsonElement("messageType")] public  string?  MessageType { get; set; }
    [BsonElement("messageText")] public  string?  MessageText { get; set; }
    [BsonElement("messageAttachment")] public string? MessageAttachment { get; set; } = "";
    [BsonElement("messageTime")] public DateTime? MessageTime { get; set; } = DateTime.Now;
    [BsonElement("userId")] public  string?  UserId { get; set; }
    [BsonElement("createDate")] public DateTime? CreateDate { get; set; } = DateTime.Now;
    [BsonElement("isDeliver")] public int? IsDeliver { get; set; } = 0;
    [BsonElement("isRead")] public int? IsRead { get; set; } = 0;
    [BsonElement("contactBookId")] public  string?  ContactBookId { get; set; }
    [BsonElement("messageSource")] public string? MessageSource { get; set; } = "";
}
