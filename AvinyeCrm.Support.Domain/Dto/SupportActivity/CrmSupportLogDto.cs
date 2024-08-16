using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SupportActivity;

public class CrmSupportLogDto
{
    [JsonPropertyName("organization")]
    public string? Organization { get; set; }
    [JsonPropertyName("childOrganization")]
    public string? ChildOrganization { get; set; }
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("mobileNo")]
    public string? MobileNo { get; set; }
    [JsonPropertyName("supportCategory")]
    public string? SupportCategory { get; set; }
    [JsonPropertyName("userRemarks")]
    public string?UserRemarks { get; set; }
    [JsonPropertyName("solutionProvide")]
    public string?SolutionProvide { get; set; }
    [JsonPropertyName("amount")]
    public decimal?Amount { get; set; }
    [JsonPropertyName("supportStatus")]
    public string?SupportStatus { get; set; }
    [JsonPropertyName("activityBy")]
    public string?ActivityBy { get; set; }
    [JsonPropertyName("activityDate")]
    public DateTime? ActivityDate { get; set; }
}


