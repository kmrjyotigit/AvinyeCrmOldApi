using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.MIS.Support;

public class LiveTicketDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("ticketNo")]
    public string? TicketNo { get; set; }
    [JsonPropertyName("ticketStatus")]
    public string? TicketStatus { get; set; }
    [JsonPropertyName("activityType")]
    public string? ActivityType { get; set; }
    [JsonPropertyName("executiveName")]
    public string? ExecutiveName { get; set; }
    [JsonPropertyName("workStartedAt")]
    public DateTime? WorkStartedAt { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("ticketCreateDate")]
    public DateTime? TicketCreateDate { get; set; }
}
