

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstOrganizationTypeDto
{
    [JsonPropertyName("organizationTypeId")]
    public string? OrganizationTypeId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("organizationType")]
    public string? OrganizationType { get; set; }
    [JsonPropertyName("masterOrganizationTypeId")]
    public string? MasterOrganizationTypeId { get; set; }
    [JsonPropertyName("masterOrganizationType")]
    public string? MasterOrganizationType { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
       

}
public class CrmMstOrganizationTypeAutoCompDto
{
    [JsonPropertyName("organizationTypeId")]
    public string? OrganizationTypeId { get; set; }
    [JsonPropertyName("organizationType")]
    public string? OrganizationType { get; set; }

}
