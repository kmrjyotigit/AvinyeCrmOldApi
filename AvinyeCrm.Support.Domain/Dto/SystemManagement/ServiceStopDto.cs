

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SystemManagement;

public class ServiceStopDto
{
    [JsonPropertyName("serviceStopLogId")]
    public string? ServiceStopLogId { get; set; }
    [JsonPropertyName("serviceStopBy")]
    public string? ServiceStopBy { get; set; }
    [JsonPropertyName("serviceStopDate")]
    public DateTime? ServiceStopDate { get; set; }
    [JsonPropertyName("serviceStopReason")]
    public string? ServiceStopReason { get; set; }
    [JsonPropertyName("serviceStopRemarks")]
    public string? ServiceStopRemarks { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
}
