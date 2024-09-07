using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.MIS.Support;

public class UserWorkLogActivityDto
{
    [JsonPropertyName("userId")]
    public string? UserId { get; set; }
    [JsonPropertyName("userName")]
    public string? UserName { get; set; }
    [JsonPropertyName($"todayWorkStartTime")]
    public string? TodayWorkStartTime { get; set; }
    [JsonPropertyName("currentTicketNo")]
    public string? CurrentTicketNo { get; set; }
    [JsonPropertyName("currentTicketId")]
    public string? CurrentTicketId { get; set; }
    [JsonPropertyName("startTime")]
    public string? StartTime { get; set; }
    [JsonPropertyName("UserPhoto")]
    public string? UserPhoto { get; set; } = null!;
    [JsonPropertyName("todayNoOffTicket")]
    public string? TodayNoOffTicket { get; set; } = null!;
}
