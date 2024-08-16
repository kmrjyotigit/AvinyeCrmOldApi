using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstSupportCategoryDto
{
    [JsonPropertyName("supportCategoryId")]
    public string? SupportCategoryId { get; set; }
    [JsonPropertyName("supportCategory")]
    public string?SupportCategory { get; set; }
    [JsonPropertyName("priorityIndex")]
    public int?PriorityIndex { get; set; }
    [JsonPropertyName("supportTat")]
    public string?SupportTat { get; set; }
    [JsonPropertyName("masterSupportCategoryId")]
    public string? MasterSupportCategoryId { get; set; }
    [JsonPropertyName("masterSupportCategory")]
    public string? MasterSupportCategory { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
public class CrmMstSupportCategoryAutoCompDto
{
    [JsonPropertyName("supportCategoryId")]
    public string? SupportCategoryId { get; set; }
    [JsonPropertyName("supportCategory")]
    public string? SupportCategory { get; set; }

}
