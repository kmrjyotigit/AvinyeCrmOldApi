using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstSupportGroupDto
{
    [JsonPropertyName("supportGroupId")]
    public string? SupportGroupId { get; set; }
    [JsonPropertyName("supportGroup")]
    public string?SupportGroup { get; set; }
    [JsonPropertyName("priorityIndex")]
    public int?PriorityIndex { get; set; }
    [JsonPropertyName("masterSupportGroupId")]
    public string? MasterSupportGroupId { get; set; }
    [JsonPropertyName("masterSupportGroup")]
    public string? MasterSupportGroup { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
public class CrmMstSupportGroupAutoCompDto
{
    [JsonPropertyName("supportGroupId")]
    public string? SupportGroupId { get; set; }
    [JsonPropertyName("supportGroup")]
    public string? SupportGroup { get; set; }

}
