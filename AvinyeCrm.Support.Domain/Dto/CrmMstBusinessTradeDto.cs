

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmMstBusinessTradeDto
{
    [JsonPropertyName("businessTradeId")]
    public string? BusinessTradeId { get; set; }
    [JsonPropertyName("offlineId")]
    public string? OfflineId { get; set; }
    [JsonPropertyName("businessTrade")]
    public string? BusinessTrade { get; set; }
    [JsonPropertyName("masterBusinessTradeId")]
    public string? MasterBusinessTradeId { get; set; }
    [JsonPropertyName("masterBusinessTrade")]
    public string? MasterBusinessTrade { get; set; }
    [JsonPropertyName("closureChances")]
    public decimal? ClosureChances { get; set; } = 0;
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmMstBusinessTradeAutoCompDto
{
    [JsonPropertyName("businessTradeId")]
    public string? BusinessTradeId { get; set; }
    [JsonPropertyName("businessTrade")]
    public string? BusinessTrade { get; set; }

}
