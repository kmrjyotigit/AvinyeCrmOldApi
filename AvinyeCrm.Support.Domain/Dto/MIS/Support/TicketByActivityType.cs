using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.MIS.Support;

public class TicketByActivityTypeDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("userTicketCode")]
    public string? UserTicketCode { get; set; }
    [JsonPropertyName("ticketLastActivityType")]
    public string? TicketLastActivityType { get; set; }
    [JsonPropertyName("ticketLastActivityBy")]
    public string? TicketLastActivityBy { get; set; }
    [JsonPropertyName("contactNo")]
    public string? ContactNo { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string? ContactPersonName { get; set; }
    [JsonPropertyName("ticketLastActivityStatus")]
    public string? TicketLastActivityStatus { get; set; }
    [JsonPropertyName("ticketCreateDate")]
    public DateTime? TicketCreateDate { get; set; }
    [JsonPropertyName("ticketLastActivityDate")]
    public DateTime? TicketLastActivityDate { get; set; }


}
