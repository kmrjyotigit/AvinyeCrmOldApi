using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SupportActivity;

public class CrmSupportShortActivityDetailDto
{
    [JsonPropertyName("activityHeading")]
    public string? ActivityHeading { get; set; }
    [JsonPropertyName("activityStatus")]
    public string? ActivityStatus { get; set; }
    [JsonPropertyName("activityType")]
    public string? ActivityType { get; set; }
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("activityTime")]
    public DateTime? ActivityTime { get; set; }
    [JsonPropertyName("currentTicketStatus")]
    public string? CurrentTicketStatus { get; set; }
    [JsonPropertyName("createdBy")]
    public string?CreatedBy { get; set; }
    [JsonPropertyName("activityReferenceTypeCode")]
    public string? ActivityReferenceTypeCode { get; set; }
    [JsonPropertyName("activityReferenceId")]
    public string? ActivityReferenceId { get; set; }
    [JsonPropertyName("activityGlobalId")]
    public string? ActivityGlobalId { get; set; }
}

public class CrmSupportTicketIssueDto
{
    [JsonPropertyName("ticketIssueId")]
    public string? TicketIssueId { get; set; }
    [JsonPropertyName("childOrganizationName")]
    public string? ChildOrganizationName { get; set; }
    [JsonPropertyName("activitySource")]
    public string? ActivitySource { get; set; }
    [JsonPropertyName("activityType")]
    public string? ActivityType { get; set; }
    [JsonPropertyName("activityStatus")]
    public string? ActivityStatus { get; set; }
    [JsonPropertyName("contactPerson")]
    public string? ContactPerson { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("currentTicketIssueStatus")]
    public string? CurrentTicketIssueStatus { get; set; }
    [JsonPropertyName("knowledgeBaseCategory")]
    public string? KnowledgeBaseCategory { get; set; }
    [JsonPropertyName("knowledgeBase")]
    public string? KnowledgeBase { get; set; }
    [JsonPropertyName("solutionProvide")]
    public string? SolutionProvide { get; set; }
    [JsonPropertyName("selfDiagnosticStatus")]
    public string? SelfDiagnosticStatus { get; set; }
    [JsonPropertyName("ticketIssueCreateBy")]
    public string? TicketIssueCreateBy { get; set; }
    [JsonPropertyName("ticketIssueCreateDate")]
    public DateTime? TicketIssueCreateDate { get; set; }
}

public class CrmSupportTicketIssueAllDetailDto
{


    [JsonPropertyName("organizationName")]
    public string? OrganizationName  { get; set; } = null;
    [JsonPropertyName("childOrganizationName")]
    public string?ChildOrganizationName { get; set; }
    [JsonPropertyName("contactId")]
    public string?ContactId { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string?ContactPersonName { get; set; }
    [JsonPropertyName("contactPersonOther")]
    public string?ContactPersonOther { get; set; }
    [JsonPropertyName("knowledgeBaseCategoryId")]
    public string?KnowledgeBaseCategoryId { get; set; }
    [JsonPropertyName("knowledgeBaseCategory")]
    public string?KnowledgeBaseCategory { get; set; }
    [JsonPropertyName("knowledgeBaseId")]
    public string?KnowledgeBaseId { get; set; }
    [JsonPropertyName("knowledgeBase")]
    public string?KnowledgeBase { get; set; }
    [JsonPropertyName("customerConcern")]
    public string?CustomerConcern { get; set; }
    [JsonPropertyName("solutionProvideId")]
    public string?SolutionProvideId { get; set; }
    [JsonPropertyName("solutionProvide")]
    public string?SolutionProvide { get; set; }
    [JsonPropertyName("paymentTypeId")]
    public string?PaymentTypeId { get; set; }
    [JsonPropertyName("paymentType")]
    public string?PaymentType { get; set; }
    [JsonPropertyName("amount")]
    public decimal?Amount { get; set; }
    [JsonPropertyName("selfDiagnosticStatus")]
    public string?SelfDiagnosticStatus { get; set; }
    [JsonPropertyName("selfDiagnosticReferenceId")]
    public string?SelfDiagnosticReferenceId { get; set; }
    [JsonPropertyName("ticketIssueCreateBy")]
    public string?TicketIssueCreateBy { get; set; }
    [JsonPropertyName("activityType")]
    public string?ActivityType { get; set; }
    [JsonPropertyName("activityName")]
    public string?ActivityName { get; set; }
    [JsonPropertyName("activityId")]
    public  string ActivityId { get; set; }
    [JsonPropertyName("activitySysCode")]
    public string? ActivitySysCode { get; set; }
    [JsonPropertyName("activityCategory")]
    public string? ActivityCategory { get; set; }
    [JsonPropertyName("activityGroup")]
    public string? ActivityGroup { get; set; }
    [JsonPropertyName("activityStatus")]
    public string? ActivityStatus { get; set; }
    [JsonPropertyName("currentTicketIssueStatus")]
    public string? CurrentTicketIssueStatus { get; set; }
    [JsonPropertyName("currentTicketStatus")]
    public string?CurrentTicketStatus { get; set; }
    [JsonPropertyName("contactBookId")]
    public string?ContactBookId { get; set; }
    [JsonPropertyName("activitySource")]
    public string?ActivitySource { get; set; }
}
