

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstLeadTypeDto
{
    [JsonPropertyName("leadTypeId")]
    public string? LeadTypeId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("leadType")]
    public string? LeadType { get; set; }
    [JsonPropertyName("masterLeadTypeId")]
    public string? MasterLeadTypeId { get; set; }
    [JsonPropertyName("masterLeadType")]
    public string? MasterLeadType { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
    [JsonPropertyName("closureChances")]
    public decimal ?ClosureChances { get; set; } = 0;

}
public class CrmMstLeadTypeAutoCompDto
{
    [JsonPropertyName("leadTypeId")]
    public string? LeadTypeId { get; set; }
    [JsonPropertyName("leadType")]
    public string? LeadType { get; set; }

}
