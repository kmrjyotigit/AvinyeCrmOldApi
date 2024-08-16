using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstSupportChildCategoryDto
{
    [JsonPropertyName("supportChildCategoryId")]
    public string? SupportChildCategoryId { get; set; }
    [JsonPropertyName("supportChildCategory")]
    public string?SupportChildCategory { get; set; }
    [JsonPropertyName("supportCategory")]
    public string?SupportCategory { get; set; }
    [JsonPropertyName("supportCategoryId")]
    public string?SupportCategoryId { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
public class CrmMstSupportChildCategoryAutoCompDto
{  [JsonPropertyName("supportChildCategoryId")]
    public string? SupportChildCategoryId { get; set; }
    [JsonPropertyName("supportChildCategory")]
    public string? SupportChildCategory { get; set; }

}
