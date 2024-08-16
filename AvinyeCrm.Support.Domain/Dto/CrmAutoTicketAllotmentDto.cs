using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmAutoTicketAllotmentDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }

}

