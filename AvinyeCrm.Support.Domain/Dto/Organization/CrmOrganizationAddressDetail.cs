using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Organization;

public class CrmOrganizationAddressDetailDto
{
    [JsonPropertyName("address")]
    public string? Address { get; set; }
    [JsonPropertyName("addressType")]
    public string? AddressType { get; set; }
    [JsonPropertyName("pinCode")]
    public string? PinCode { get; set; }
    [JsonPropertyName("location")]
    public string? Location { get; set; }
    [JsonPropertyName("nearestLandMark")]
    public string? NearestLandMark { get; set; }
    [JsonPropertyName("visitTimeSlot")] public string? VisitTimeSlot { get; set; }
    [JsonPropertyName("latitude")] public string? Latitude { get; set; }
    [JsonPropertyName("longitude")] public string? Longitude { get; set; }
    [JsonPropertyName("holidayName")]
    public string? HolidayName { get; set; }
}
