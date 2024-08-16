using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;


public class CrmMstContactBookDto
{
     [JsonPropertyName("contactBookId")]
     public string? ContactBookId { get; init; }
     [JsonPropertyName("contactNo")]
     public string? ContactNo { get;init; }
     [JsonPropertyName("contactPersonName")]
     public string? ContactPersonName { get; init;}
     [JsonPropertyName("contactPersonId")]
     public string? ContactPersonId { get; init;}
     [JsonPropertyName("organizationName")]
     public string? OrganizationName { get;init; }
     [JsonPropertyName("organizationId")]
     public string? OrganizationId { get;init; }
     [JsonPropertyName("ledgerId")]
     public string? LedgerId { get; init;}
     [JsonPropertyName("contactRowId")]
     public string? ContactRowId { get;init; }
     [JsonPropertyName("companyRowId")]
     public string? CompanyRowId { get; init;}
     [JsonPropertyName("ticketNo")]
     public string? TicketNo { get; init;}
     [JsonPropertyName("ticketId")]
     public string? TicketId { get;init; }
     [JsonPropertyName("ticketLastStatus")]
     public string? TicketLastStatus { get; init;}
     [JsonPropertyName("ticketLastActivity")]
     public string? TicketLastActivity { get;init; }
}

public class CrmMstContactBookAutoCompDto
{
     [JsonPropertyName("contactBookId")]
     public string? ContactBookId { get; set; }
     [JsonPropertyName("contactNo")]
     public string? ContactNo { get; set; }
     [JsonPropertyName("contactPersonName")]
     public string? ContactPersonName { get; init;}
     [JsonPropertyName("contactPersonId")]
     public string? ContactPersonId { get; init;}
     [JsonPropertyName("organizationName")]
     public string? OrganizationName { get;init; }
     [JsonPropertyName("organizationId")]
     public string? OrganizationId { get;init; }
}
