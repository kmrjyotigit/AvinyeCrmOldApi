using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SystemSettings;

public class SystemSessionDetail
{
    public string? UserId { get; set; }
    public string? CompanyCode { get; set; }
    public string? LocationCode { get; set; }
    public string? BranchCode { get; set; }
    public string? NodeCode { get; set; }
    public string? FinancialYearId { get; set; }
    public string? SessionId { get; set; }
}
