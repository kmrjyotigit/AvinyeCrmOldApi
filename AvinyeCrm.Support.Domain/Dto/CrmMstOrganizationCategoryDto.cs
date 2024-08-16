

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstOrganizationCategoryDto
{
    [JsonPropertyName("organizationCategoryId")]
    public string? OrganizationCategoryId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("organizationCategory")]
    public string? OrganizationCategory { get; set; }
    [JsonPropertyName("masterOrganizationCategoryId")]
    public string? MasterOrganizationCategoryId { get; set; }
    [JsonPropertyName("masterOrganizationCategory")]
    public string? MasterOrganizationCategory { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
       

}
public class CrmMstOrganizationCategoryAutoCompDto
{
    [JsonPropertyName("organizationCategoryId")]
    public string? OrganizationCategoryId { get; set; }
    [JsonPropertyName("organizationCategory")]
    public string? OrganizationCategory { get; set; }

}
