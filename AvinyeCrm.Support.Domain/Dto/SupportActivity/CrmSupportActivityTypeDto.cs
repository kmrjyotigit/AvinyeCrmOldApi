

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SupportActivity;

public class SupportActivityTypeDto
{
    [JsonPropertyName("supportActivityTypeId")]
    public string? SupportActivityTypeId { get; set; }
    [JsonPropertyName("supportActivityType")]
    public string? SupportActivityType { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

    [JsonPropertyName("priorityPoint")] public int? PriorityPoint { get; set; } = 0;
}

