

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SystemSettings;


public class SystemVisitTimeSlotAutoCompleteDto
{
    [JsonPropertyName("visitTimeSlotId")]
    public string? VisitTimeSlotId { get; set; }
    [JsonPropertyName("visitTimeSlot")]
    public string? VisitTimeSlot { get; set; }

}
