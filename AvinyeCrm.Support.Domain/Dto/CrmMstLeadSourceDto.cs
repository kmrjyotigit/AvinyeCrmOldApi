

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstLeadSourceDto
{
    [JsonPropertyName("leadSourceId")]
    public string? LeadSourceId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("leadSource")]
    public string? LeadSource { get; set; }
    [JsonPropertyName("masterLeadSourceId")]
    public string? MasterLeadSourceId { get; set; }
    [JsonPropertyName("masterLeadSource")]
    public string? MasterLeadSource { get; set; }
    [JsonPropertyName("closureChances")]
    public decimal ?ClosureChances { get; set; } = 0;
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
       

}
public class CrmMstLeadSourceAutoCompDto
{
    [JsonPropertyName("leadSourceId")]
    public string? LeadSourceId { get; set; }
    [JsonPropertyName("leadSource")]
    public string? LeadSource { get; set; }

}
