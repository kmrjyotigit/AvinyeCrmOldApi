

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
    [JsonPropertyName("mobileNo")]
    public string? MobileNo { get; set; }
    [JsonPropertyName("emailId")]
    public string? EmailId { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
