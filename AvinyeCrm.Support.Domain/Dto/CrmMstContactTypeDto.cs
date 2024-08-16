

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstContactTypeDto
{
    [JsonPropertyName("contactTypeId")]
    public string? ContactTypeId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("contactType")]
    public string? ContactType { get; set; }
    [JsonPropertyName("masterContactTypeId")]
    public string? MasterContactTypeId { get; set; }
    [JsonPropertyName("masterContactType")]
    public string? MasterContactType { get; set; }
    [JsonPropertyName("closureChances")]
    public decimal? ClosureChances { get; set; } = 0;
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstContactTypeAutoCompDto
{
    [JsonPropertyName("contactTypeId")]
    public string? ContactTypeId { get; set; }
    [JsonPropertyName("contactType")]
    public string? ContactType { get; set; }

}
