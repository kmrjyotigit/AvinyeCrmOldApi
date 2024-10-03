using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.WhatsAppMessage;

public class WhatsAppMessageDetailDto
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    [JsonPropertyName("messageTime")]
    public DateTime? MessageTime { get; set; }
    [JsonPropertyName("messageType")]
    public string? MessageType { get; set; }
    [JsonPropertyName("messageSource")]
    public string?MessageSource { get; set; }
    [JsonPropertyName("messageFrom")]
    public string?MessageFrom { get; set; }

}
