using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Whatsapp;

public  class WhatsappMessageLogEntity :BaseEntity
{
    [BsonElement("metadata_phone_number_id")] public  string?  MetadataPhoneNumberId { get; set; }
    [BsonElement("metadata_display_phone_number")] public  int?  MetadataDisplayPhoneNumber { get; set; }
    [BsonElement("messages_id")] public  string?  MessagesId { get; set; }
    [BsonElement("messages_from")] public  string?  MessagesFrom { get; set; }
    [BsonElement("messagestimestamp")] public  string?  MessagesTimestamp { get; set; }
    [BsonElement("parent_message_id")] public  string?  ParentMessageId { get; set; }
    [BsonElement("parent_message_mobile_no")] public  string?  ParentMessageMobileNo { get; set; }
    [BsonElement("message_text_body")] public  string?  MessageTextBody { get; set; }
    [BsonElement("message_detail")] public  string?  MessageDetail { get; set; }
    [BsonElement("messages_type")] public  string?  MessagesType { get; set; }
    [BsonElement("dateCreated")] public  DateTime?  DateCreated { get; set; }
    [BsonElement("syancStatus")] public int? SyancStatus { get; set; } = 0;
    [BsonElement("syancDatetime")] public DateTime? SyancDatetime { get; set; } = null;
    [BsonElement("support_master_global_id")] public string? SupportMasterGlobalId { get; set; } = null;
    [BsonElement("sender_reciver_status")] public string? SenderReciverStatus { get; set; } = null;
    [BsonElement("user_id")] public string? UserId { get; set; }
    [BsonElement("isDeliver")] public int? IsDeliver { get; set; } = 0;
    [BsonElement("isRead")] public int? IsRead { get; set; } = 0;
    [BsonElement("sessionId")] public string? SessionId { get; set; }
}



