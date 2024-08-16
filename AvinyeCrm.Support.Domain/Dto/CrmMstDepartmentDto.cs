

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstDepartmentDto
{
    [JsonPropertyName("departmentId")]
    public string? DepartmentId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("department")]
    public string? Department { get; set; }
    [JsonPropertyName("masterDepartmentId")]
    public string? MasterDepartmentId { get; set; }
    [JsonPropertyName("masterDepartment")]
    public string? MasterDepartment { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstDepartmentAutoCompDto
{
    [JsonPropertyName("departmentId")]
    public string? DepartmentId { get; set; }
    [JsonPropertyName("department")]
    public string? Department { get; set; }

}
