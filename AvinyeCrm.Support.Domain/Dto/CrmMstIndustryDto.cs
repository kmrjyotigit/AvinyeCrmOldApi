

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstIndustryDto
{
    [JsonPropertyName("industryId")]
    public string? IndustryId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("industry")]
    public string? Industry { get; set; }
    [JsonPropertyName("masterIndustryId")]
    public string? MasterIndustryId { get; set; }
    [JsonPropertyName("masterIndustry")]
    public string? MasterIndustry { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstIndustryAutoCompDto
{
    [JsonPropertyName("industryId")]
    public string? IndustryId { get; set; }
    [JsonPropertyName("industry")]
    public string? Industry { get; set; }

}
