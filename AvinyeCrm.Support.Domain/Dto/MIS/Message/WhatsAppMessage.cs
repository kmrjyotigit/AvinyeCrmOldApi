using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.MIS.Message;

public class WhatsAppMessageDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("ticketNo")]
    public string? TicketNo { get; set; }
    [JsonPropertyName("ticketStatus")]
    public string? TicketStatus { get; set; }
    [JsonPropertyName("activityType")]
    public string? ActivityType { get; set; }
   // [JsonPropertyName("executiveName")]
    // public string? ExecutiveName { get; set; }
    // [JsonPropertyName("workStartedAt")]
   // public DateTime? WorkStartedAt { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("ticketCreateDate")]
    public DateTime? TicketCreateDate { get; set; }
    [JsonPropertyName("messageDetail")]
    public string MessageDetail { get; set; }
    [JsonPropertyName("messageCreatedDate")]
    public DateTime? MessageCreatedDate { get; set; }
    [JsonPropertyName("mobileNumber")]
    public string MobileNumber { get; set; }
}

public class WhatsAppMessageLogDto
{
    [JsonPropertyName("messages_from")]
    public string? MessagesFrom { get; set; }
    [JsonPropertyName("messages_type")]
    public string? MessagesType { get; set; }
    [JsonPropertyName("message_text_body")]
    public string? MessageTextBody { get; set; }
    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }
}