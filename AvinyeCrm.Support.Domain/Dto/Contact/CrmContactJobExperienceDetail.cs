using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Contact;
// public class CrmMstCommunicationAutoCompleteDto
// {
//     [JsonPropertyName("contact_book_detail_id")]
//     public string? ContactBookDetailId { get; set; }
//     [JsonPropertyName("communication_detail")]
//     public string? CommunicationDetail { get; set; }
//
// }
public class CrmContactJobExperienceDetailDto
{
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("designationId")]
    public string? DesignationId { get; set; }
    [JsonPropertyName("designationName")]
    public string? DesignationName { get; set; }
    [JsonPropertyName("departmentId")]
    public string? DepartmentId { get; set; }
    [JsonPropertyName("departmentName")]
    public string? DepartmentName { get; set; }
    [JsonPropertyName("professionId")]
    public string? ProfessionId { get; set; }
    [JsonPropertyName("professionName")]
    public string? ProfessionName { get; set; }
    [JsonPropertyName("jobStartDate")]
    public DateTime? JobStartDate { get; set; }
    [JsonPropertyName("jobEndDate")]
    public DateTime? JobEndDate { get; set; }
    [JsonPropertyName("iSPrimary")]
    public Boolean? IsPrimary { get; set; }
    [JsonPropertyName("iSCurrent")]
    public Boolean? IsCurrent { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
