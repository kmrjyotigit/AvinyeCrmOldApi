

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstOrganizationGroupDto
{
    [JsonPropertyName("organizationGroupId")]
    public string? OrganizationGroupId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("organizationGroup")]
    public string? OrganizationGroup { get; set; }
    [JsonPropertyName("masterOrganizationGroupId")]
    public string? MasterOrganizationGroupId { get; set; }
    [JsonPropertyName("masterOrganizationGroup")]
    public string? MasterOrganizationGroup { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
       

}
public class CrmMstOrganizationGroupAutoCompDto
{
    [JsonPropertyName("organizationGroupId")]
    public string? OrganizationGroupId { get; set; }
    [JsonPropertyName("organizationGroup")]
    public string? OrganizationGroup { get; set; }

}
