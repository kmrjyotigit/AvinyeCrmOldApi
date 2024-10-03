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


public class whatsAppMessageLogDetail
{
    public string Id { get; set; }
    public string? metadata_phone_number_id { get; set; }
    public string? metadata_display_phone_number { get; set; }
    public string? messages_id { get; set; }
    public string? messages_from { get; set; }
    public string? messagestimestamp { get; set; }
    public string? parent_message_id { get; set; }
    public string? parent_message_mobile_no { get; set; }
    public string? message_text_body { get; set; }
    public string? message_detail { get; set; }
    public string? messages_type { get; set; }
    public DateTime dateCreated { get; set; }
    public int? syancStatus { get; set; } = 0;
    public DateTime? syancDatetime { get; set; } = null;
    public string? support_master_global_id { get; set; }
    public string? sender_reciver_status { get; set; } = "R";
    public string?user_id { get; set; }
    public int isDeliver { get; set; } = 0;
    public int isRead { get; set; } = 0;
    public string sessionId { get; set; } = "NEW";
}

