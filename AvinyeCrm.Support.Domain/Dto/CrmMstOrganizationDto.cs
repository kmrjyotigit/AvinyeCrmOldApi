using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstOrganizationDto
{
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("businessTrade")]
    public string? BusinessTrade { get; set; }
    [JsonPropertyName("businessType")]
    public string? BusinessType { get; set; }
    [JsonPropertyName("ownerName")]
    public string? OwnerName { get; set; }
    [JsonPropertyName("primaryMobileNo")]
    public string? PrimaryMobileNo { get; set; }
    [JsonPropertyName("primaryEmailId")]
    public string? PrimaryEmailId { get; set; }
    [JsonPropertyName("location")]
    public string? Location { get; set; }
    [JsonPropertyName("pinCode")]
    public string? PinCode { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
    [JsonPropertyName("organizationType")]
    public string?OrganizationType { get; set; }

}
public class CrmMstOrganizationBasicInfoDto
{
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("businessTrade")]
    public string? BusinessTrade { get; set; }
    [JsonPropertyName("businessType")]
    public string? BusinessType { get; set; }
    [JsonPropertyName("ownerName")]
    public string? OwnerName { get; set; }
    [JsonPropertyName("primaryMobileNo")]
    public string? PrimaryMobileNo { get; set; }
    [JsonPropertyName("primaryEmailId")]
    public string? PrimaryEmailId { get; set; }
    [JsonPropertyName("location")]
    public string? Location { get; set; }
    [JsonPropertyName("pinCode")]
    public string? PinCode { get; set; }
    [JsonPropertyName("organizationType")]
    public string? OrganizationType { get; set; }

}
public class CrmMstOrganizationAutoCompDto
{
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }

}
