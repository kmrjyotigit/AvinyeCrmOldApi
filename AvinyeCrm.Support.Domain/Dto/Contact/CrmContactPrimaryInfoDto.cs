using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Contact
{
    public class CrmContactPrimaryInfoDto
    {
        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }
        [JsonPropertyName("primaryMobileNo")]
        public string? PrimaryMobileNo { get; set; }
        [JsonPropertyName("primaryPhoneNo")]
        public string? PrimaryPhoneNo { get; set; }
        [JsonPropertyName("primaryEmailId")]
        public string? PrimaryEmailId { get; set; }
        [JsonPropertyName("primarySkypeId")]
        public string? PrimarySkypeId { get; set; }
        [JsonPropertyName("contactId")]
        public string? ContactId { get; set; }

    }
}
