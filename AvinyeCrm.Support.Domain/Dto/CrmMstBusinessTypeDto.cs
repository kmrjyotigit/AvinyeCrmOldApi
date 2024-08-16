

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstBusinessTypeDto
{
    [JsonPropertyName("businessTypeId")]
    public string? BusinessTypeId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("businessType")]
    public string? BusinessType { get; set; }
    [JsonPropertyName("masterBusinessType")]
    public string? MasterBusinessType { get; set; }
    [JsonPropertyName("masterBusinessTypeId")]
    public string? MasterBusinessTypeId { get; set; }
    [JsonPropertyName("closureChances")]
    public decimal? ClosureChances { get; set; } = 0;
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstBusinessTypeAutoCompDto
{
    [JsonPropertyName("businessTypeId")]
    public string? BusinessTypeId { get; set; }
    [JsonPropertyName("businessType")]
    public string? BusinessType { get; set; }

}
