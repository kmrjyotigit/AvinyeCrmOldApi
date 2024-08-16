using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Organization
{
    public class CrmOrganizationPrimaryInfoDto
    {

        [JsonPropertyName("organizationName")]
        public string? OrganizationName { get; set; }
        [JsonPropertyName("ownerName")]
        public string? OwnerName { get; set; }
        [JsonPropertyName("primaryMobileNo")]
        public string? PrimaryMobileNo { get; set; }
        [JsonPropertyName("primaryPhoneNo")]
        public string? PrimaryPhoneNo { get; set; }
        [JsonPropertyName("primaryEmailId")]
        public string? PrimaryEmailId { get; set; }
        [JsonPropertyName("primarySkypeId")]
        public string? PrimarySkypeId { get; set; }
        [JsonPropertyName("primaryWebsite")]
        public string? PrimaryWebsite { get; set; }
        [JsonPropertyName("primaryWhatsappNo")]
        public string? PrimaryWhatsappNo { get; set; }

    }
}
