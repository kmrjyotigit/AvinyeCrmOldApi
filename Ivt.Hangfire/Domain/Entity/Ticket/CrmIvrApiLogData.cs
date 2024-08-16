using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Ivt.Hangfire.Domain.Entity.Ticket;

public class CrmIvrApiLogDataEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("activity_log_id")] public required string  ActivityLogId { get; set; }

    [BsonElement("activity_log_time")][BsonDateTimeOptions(Kind = DateTimeKind.Local)]public required DateTime  ActivityLogTime { get; set; }
    public List<TicketRecQuestMobileNo>? MobileNo { get; set; }
    [BsonElement("request_mobile_no")] public required int  RequestMobileNo { get; set; }
    [BsonElement("unique_mobile_no")] public required int  UniqueMobileNo { get; set; }
    [BsonElement("total_ticket")] public required int  NoOffTicket { get; set; }
    [BsonElement("session_id")] public required int  SessionId { get; set; }
    [BsonElement("session_start_time")] [BsonDateTimeOptions(Kind = DateTimeKind.Local)]public required DateTime  SessionStartTime { get; set; }
    [BsonElement("session_end_time")] [BsonDateTimeOptions(Kind = DateTimeKind.Local)]public required DateTime  SessionEndTime { get; set; }
}
public class TicketRecQuestMobileNo
{
    public required string MobileNo { get; set; }
}
