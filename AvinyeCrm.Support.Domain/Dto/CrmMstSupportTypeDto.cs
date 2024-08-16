using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstSupportTypeDto
{
    [JsonPropertyName("supportTypeId")]
    public string? SupportTypeId { get; set; }
    [JsonPropertyName("supportType")]
    public string?SupportType { get; set; }
    [JsonPropertyName("masterSupportTypeId")]
    public string? MasterSupportTypeId { get; set; }
    [JsonPropertyName("masterSupportType")]
    public string? MasterSupportType { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
public class CrmMstSupportTypeAutoCompDto
{
    [JsonPropertyName("supportTypeId")]
    public string? SupportTypeId { get; set; }
    [JsonPropertyName("supportType")]
    public string? SupportType { get; set; }

}
