using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SystemSettings;


public class SystemCommunicationTypeDto
{
     [JsonPropertyName("communicationTypeId")]
     public string? CommunicationTypeId { get; set; }
     [JsonPropertyName("communicationType")]
     public string? CommunicationType { get; set; }
     [JsonPropertyName("CommunicationTypeIcon")]
     public string? CommunicationTypeIcon { get; init;}
}
