using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SupportActivity;

public class CrmSupportTicketSolutionDto
{
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("knowledgeBaseCategory")]
    public string?KnowledgeBaseCategory { get; set; }
    [JsonPropertyName("knowledgeBase")]
    public string?KnowledgeBase { get; set; }
    [JsonPropertyName("solutionProvide")]
    public string?SolutionProvide { get; set; }
    [JsonPropertyName("ticketSolutionCreateBy")]
    public string?TicketSolutionCreateBy { get; set; }
    [JsonPropertyName("ticketSolutionCreateDate")]
    public DateTime?TicketSolutionCreateDate { get; set; }
}
