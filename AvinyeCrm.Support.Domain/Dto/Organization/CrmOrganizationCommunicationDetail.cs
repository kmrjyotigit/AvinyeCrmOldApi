using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.Organization;
// public class CrmMstCommunicationAutoCompleteDto
// {
//     [JsonPropertyName("contact_book_detail_id")]
//     public string? ContactBookDetailId { get; set; }
//     [JsonPropertyName("communication_detail")]
//     public string? CommunicationDetail { get; set; }
//
// }
public class CrmOrganizationCommunicationDetailDto
{
    [JsonPropertyName("contactBookId")]
    public string? ContactBookId { get; set; }
    [JsonPropertyName("communicationType")]
    public string? CommunicationType { get; set; }
    [JsonPropertyName("communicationDetail")]
    public string? CommunicationDetail { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("isCallAllow")] public bool? IsCallAllow { get; set; } = true;
    [JsonPropertyName("isMessageAllow")] public bool? IsMessageAllow { get; set; } = true;
    [JsonPropertyName("isWhatsAppAllow")] public bool? IsWhatsappAllow { get; set; } = true;
    [JsonPropertyName("timeSlot")]
    public string? TimeSlot { get; set; }
    [JsonPropertyName("contactPriorityStatus")]
    public string? ContactPriorityStatus { get; set; }
}
