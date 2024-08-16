

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class AddressDto
{
    [JsonPropertyName("addressId")]
    public string?AddressId { get; set; }
    [JsonPropertyName("addressTypeCode")]
    public string?AddressTypeCode { get; set; }
    [JsonPropertyName("addressType")]
    public string? AddressType { get; set; }
    [JsonPropertyName("address")]
    public string? Address { get; set; }
    [JsonPropertyName("pincode")]
    public string? PinCode { get; set; }
    [JsonPropertyName("location")]
    public string? Location { get; set; }
    [JsonPropertyName("nearestLandMark")]
    public string? NearestLandMark { get; set; }
    [JsonPropertyName("visitTimeSlot")]
    public string? VisitTimeSlot { get; set; }
    [JsonPropertyName("visitTimeSlotCode")]
    public string? VisitTimeSlotCode { get; set; }
    [JsonPropertyName("longitude")]
    public string? Longitude { get; set; }
    [JsonPropertyName("latitude")]
    public string?Latitude { get; set; }
}
