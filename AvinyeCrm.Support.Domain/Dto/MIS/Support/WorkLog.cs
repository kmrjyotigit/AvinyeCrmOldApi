using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.MIS.Support;

public class WorkLogDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("activityType")]
    public string? ActivityType { get; set; }
    [JsonPropertyName("activityStart")]
    public DateTime? ActivityStart { get; set; }
    [JsonPropertyName("remarks")]
    public string? Remarks { get; set; }
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("activityStartDate")]
    public string? ActivityStartDate { get; set; } = null!;
    [JsonPropertyName("activityStartTime")]
    public string? ActivityStartTime { get; set; } = null!;
    [JsonPropertyName("activityEndDate")]
    public string? ActivityEndDate { get; set; }
    [JsonPropertyName("activityEndTime")]
    public string? ActivityEndTime { get; set; }
    [JsonPropertyName("callerNo")]
    public string? CallerNo { get; set; }
    [JsonPropertyName("currentStatus")]
    public string? CurrentStatus { get; set; }
    [JsonPropertyName("ticketNo")]
    public string? TicketNo { get; set; }
    [JsonPropertyName("userName")]
    public string? UserName { get; set; }
    [JsonPropertyName("activityId")]
    public string? ActivityId { get; set; }
    [JsonPropertyName("timeDifference")]
    public string? TimeDifference { get; set; }
    [JsonPropertyName("timeGapDifference")]
    public string? TimeGapDifference { get; set; }
}

public class UserWorkLogDetailDtoActivity
{
    [JsonPropertyName("userName")]
    public string? UserName { get; set; }
    [JsonPropertyName("activityType")]
    public string? ActivityType { get; set; }
    [JsonPropertyName("count")]
    public int? Count { get; set; }
}
public class UserWorkLogWorkTimeDtoActivity
{
    [JsonPropertyName("userName")]
    public string? UserName { get; set; }
    [JsonPropertyName("totalTimeDifference")]
    public TimeSpan TotalTimeDifference { get; set; }
    [JsonPropertyName("totalTimeGapDifference")]
    public TimeSpan TotalTimeGapDifference { get; set; }
}

public class UserWorkLogDetailDto
{
    [JsonPropertyName("userWorkLogActivityCount")]
    public List<UserWorkLogDetailDtoActivity> UserWorkLogActivityCount { get; set; }
    [JsonPropertyName("userWorkLogActivityDetails")]
    public List<WorkLogDto>? WorkLogDto { get; set; }
    [JsonPropertyName("userWorkLogWorkTimeDtoActivity")]
    public List<UserWorkLogWorkTimeDtoActivity>? UserWorkLogWorkTimeDtoActivity { get; set; }
}
