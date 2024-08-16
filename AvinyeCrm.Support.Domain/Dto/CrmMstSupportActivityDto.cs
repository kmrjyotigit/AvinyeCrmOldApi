using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstSupportActivityDto
{
    [JsonPropertyName("supportActivityId")]
    public string? SupportActivityId { get; set; }
    [JsonPropertyName("supportActivity")]
    public string?SupportActivity { get; set; }
    [JsonPropertyName("supportActivityType")]
    public string?SupportActivityType { get; set; }
    [JsonPropertyName("supportPriority")]
    public string?SupportPriority { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("profession")]
    public string? Profession { get; set; }
    [JsonPropertyName("masterSupportActivityId")]
    public string? MasterSupportActivityId { get; set; }
    [JsonPropertyName("masterSupportActivity")]
    public string? MasterSupportActivity { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
public class CrmMstSupportActivityAutoCompDto
{
    [JsonPropertyName("supportActivityId")]
    public string? SupportActivityId { get; set; }
    [JsonPropertyName("supportActivity")]
    public string? SupportActivity { get; set; }

}
