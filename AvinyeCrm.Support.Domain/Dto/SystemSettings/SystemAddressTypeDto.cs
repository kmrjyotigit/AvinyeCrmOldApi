

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SystemSettings;


public class SystemAddressTypeDto
{
    [JsonPropertyName("addressTypeId")]
    public string? AddressTypeId { get; set; }
    [JsonPropertyName("addressType")]
    public string? AddressType { get; set; }

}
