using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Organization
{
    public class CrmOrganizationBusinessInfoDto
    {

        [JsonPropertyName("businessTradeId")]
        public string? BusinessTradeId { get; set; }
        [JsonPropertyName("businessTrade")]
        public string? BusinessTrade { get; set; }
        [JsonPropertyName("businessTypeId")]
        public string? BusinessTypeId { get; set; }
        [JsonPropertyName("businessType")]
        public string? BusinessType { get; set; }
        [JsonPropertyName("organizationTypeId")]
        public string? OrganizationTypeId { get; set; }
        [JsonPropertyName("organizationType")]
        public string? OrganizationType { get; set; }
        [JsonPropertyName("organizationGroupId")]
        public string? OrganizationGroupId { get; set; }
        [JsonPropertyName("organizationGroup")]
        public string? OrganizationGroup { get; set; }


    }
}
