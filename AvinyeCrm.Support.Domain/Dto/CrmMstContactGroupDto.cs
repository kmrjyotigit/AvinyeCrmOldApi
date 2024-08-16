

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstContactGroupDto
{
    [JsonPropertyName("contactGroupId")]
    public string? ContactGroupId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("contactGroup")]
    public string? ContactGroup { get; set; }
    [JsonPropertyName("masterContactGroupId")]
    public string? MasterContactGroupId { get; set; }
    [JsonPropertyName("masterContactGroup")]
    public string? MasterContactGroup { get; set; }
    [JsonPropertyName("closureChances")]
    public decimal? ClosureChances { get; set; } = 0;
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstContactGroupAutoCompDto
{
    [JsonPropertyName("contactGroupId")]
    public string? ContactGroupId { get; set; }
    [JsonPropertyName("contactGroup")]
    public string? ContactGroup { get; set; }

}
