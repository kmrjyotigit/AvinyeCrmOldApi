
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity;

public class CrmSupportTicketSolutionEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("ticket_solution_id")] public required string  TicketSolutionId { get; set; }
    [BsonElement("ticket_issue_id")] public required string  TicketIssueId { get; set; }
    [BsonElement("ticket_id")] public required string TicketId { get; set; }
    [BsonElement("activity_id")] public required string  ActivityId { get; set; }
    [BsonElement("contact_id")] public required string ContactId { get; set; }
    [BsonElement("contact_person_other")] public  string? ContactPersonOther { get; set; }
    [BsonElement("knowledge_baseCategory_id")] public required string? KnowledgeBaseCategoryId { get; set; }
    [BsonElement("knowledge_baseCategory")] public required string? KnowledgeBaseCategory { get; set; }
    [BsonElement("knowledge_base_id")] public required string? KnowledgeBaseId { get; set; }
    [BsonElement("knowledge_base")] public string? KnowledgeBase { get; set; } = null;
    [BsonElement("solution_provide_id")] public string? SolutionProvideId { get; set; } = null;
    [BsonElement("solution_provide")] public string? SolutionProvide { get; set; } = null;
    [BsonElement("is_chargeable")] public string? IsChargeable { get; set; } = null;
    [BsonElement("amount")] public decimal? Amount { get; set; } = null;
    [BsonElement("self_diagnostic_status")] public string? SelfDiagnosticStatus { get; set; } = null;
    [BsonElement("self_diagnostic_reference_id")] public string? SelfDiagnosticReferenceId { get; set; } = null;
    [BsonElement("solution_create_date"),BsonRepresentation(BsonType.DateTime)] public DateTime? TicketSolutionCreateDate { get; set; } = null;
    [BsonElement("solution_create_by")] public string? TicketSolutionCreateBy { get; set; } = null;
    [BsonElement("last_activity_reference_type_id")] public  string? LastActivityReferenceTypeId { get; set; }
    [BsonElement("last_activity_reference_id")] public  string? LastActivityReferenceId { get; set; }
    [BsonElement("last_activity_status_id")] public string? LastActivityStatusId { get; set; }
    [BsonElement("last_activity_type_id")] public string? LastActivityTypeId { get; set; }
    [BsonElement("last_activity_datetime")] public  DateTime? LastActivityDateTime { get; set; }
    [BsonElement("last_activity_by_id")] public string? LastActivityById { get; set; }
    [BsonElement("ticket_create_source")] public required string TicketCreateSource { get; set; }
}

