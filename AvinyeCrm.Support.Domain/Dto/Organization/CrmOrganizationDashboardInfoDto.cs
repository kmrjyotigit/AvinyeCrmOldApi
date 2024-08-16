using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Organization
{
    public class CrmOrganizationDashboardInfoDto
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
        [JsonPropertyName("organizationName")]
        public string? OrganizationName { get; set; }
        [JsonPropertyName("designationName")]
        public string? DesignationName { get; set; }
        [JsonPropertyName("departmentName")]
        public string? DepartmentName { get; set; }
        [JsonPropertyName("professionName")]
        public string? ProfessionName { get; set; }
        [JsonPropertyName("jobStartDate")]
        public DateTime? JobStartDate { get; set; }
        [JsonPropertyName("addressType")]
        public string? AddressType { get; set; }
        [JsonPropertyName("pinCode")]
        public string? PinCode { get; set; }
        [JsonPropertyName("location")]
        public string? Location { get; set; }
        [JsonPropertyName("nearestLandMark")]
        public string? NearestLandMark { get; set; }
        [JsonPropertyName("visitTimeSlot")]
        public string? VisitTimeSlot { get; set; }


    }
}
