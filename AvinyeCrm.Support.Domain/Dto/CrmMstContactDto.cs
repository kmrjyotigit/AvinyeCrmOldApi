using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto
{
    public class CrmMstContactDto
    {
        [JsonPropertyName("contactId")]
        public string? ContactId { get; set; }
        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }
        [JsonPropertyName("organizationName")]
        public string? OrganizationName { get; set; }
        [JsonPropertyName("profession")]
        public string? Profession { get; set; }
        [JsonPropertyName("designation")]
        public string? Designation { get; set; }
        [JsonPropertyName("department")]
        public string? Department { get; set; }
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

    }
    public class CrmMstContactBasicInfoDto
    {
        [JsonPropertyName("contactId")]
        public string? ContactId { get; set; }
        [JsonPropertyName("contactType")]
        public string? ContactType { get; set; }
        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }
        [JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }
        [JsonPropertyName("organizationName")]
        public string? OrganizationName { get; set; }
        [JsonPropertyName("professionId")]
        public string? ProfessionId { get; set; }
        [JsonPropertyName("profession")]
        public string? Profession { get; set; }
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

    }
    public class CrmMstContactAutoCompDto
    {
        [JsonPropertyName("contactId")]
        public string? ContactId { get; set; }
        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

    }
    public class CrmMstContactDashboardHeaderDto
    {
        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }
        [JsonPropertyName("primaryMobileNo")]
        public string? PrimaryMobileNo { get; set; }
        [JsonPropertyName("PrimaryWhatsappNo")]
        public string? PrimaryWhatsappNo { get; set; }
        [JsonPropertyName("primaryPhoneNo")]
        public string? PrimaryPhoneNo { get; set; }
        [JsonPropertyName("primaryPhoneNoExt")]
        public string? PrimaryPhoneNoExt { get; set; }
        [JsonPropertyName("primaryEmailId")]
        public string? PrimaryEmailId { get; set; }
        [JsonPropertyName("whatsAppNo")]
        public string? WhatsAppNo { get; set; }
        [JsonPropertyName("profession")]
        public string? Profession { get; set; }
        [JsonPropertyName("designation")]
        public string? Designation { get; set; }
        [JsonPropertyName("department")]
        public string? Department { get; set; }
        [JsonPropertyName("contactType")]
        public string? ContactType { get; set; }
        [JsonPropertyName("organizationName")]
        public string? OrganizationName { get; set; }
        [JsonPropertyName("location")]
        public string? Location { get; set; }
        [JsonPropertyName("pinCode")]
        public string? PinCode { get; set; }
        [JsonPropertyName("iSActive")]
        public string? IsActive { get; set; }

    }
}
