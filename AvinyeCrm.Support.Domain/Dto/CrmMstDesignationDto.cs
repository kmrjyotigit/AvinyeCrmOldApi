

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstDesignationDto
{
    [JsonPropertyName("designationId")]
    public string? DesignationId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("designation")]
    public string? Designation { get; set; }
    [JsonPropertyName("masterDesignationId")]
    public string? MasterDesignationId { get; set; }
    [JsonPropertyName("masterDesignation")]
    public string? MasterDesignation { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstDesignationAutoCompDto
{
    [JsonPropertyName("designationId")]
    public string? DesignationId { get; set; }
    [JsonPropertyName("designation")]
    public string? Designation { get; set; }

}
