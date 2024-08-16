using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstProfessionDto
{
    [JsonPropertyName("professionId")]
    public string? ProfessionId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("profession")]
    public string? Profession { get; set; }
    [JsonPropertyName("masterProfessionId")]
    public string? MasterProfessionId { get; set; }
    [JsonPropertyName("masterProfession")]
    public string? MasterProfession { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }

}
public class CrmMstProfessionAutoCompDto
{
    [JsonPropertyName("professionId")]
    public string? ProfessionId { get; set; }
    [JsonPropertyName("profession")]
    public string? Profession { get; set; }

}
