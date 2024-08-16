

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto;

public class CrmKnowledgeBaseCategoryDto
{
    [JsonPropertyName("knowledgeBaseCategoryId")]
    public string? KnowledgeBaseCategoryId { get; set; }
    [JsonPropertyName("knowledgeBaseCategoryCode")]
    public string? KnowledgeBaseCategoryCode { get; set; }
    [JsonPropertyName("knowledgeBaseCategory")]
    public string? KnowledgeBaseCategory { get; set; }
    [JsonPropertyName("supportCategory")]
    public string? SupportCategory { get; set; }
    [JsonPropertyName("supportType")]
    public string? SupportType { get; set; }
    [JsonPropertyName("supportGroup")]
    public string? SupportGroup { get; set; }
    [JsonPropertyName("priorityIndex")]
    public int? PriorityIndex { get; set; } = 0;
    [JsonPropertyName("supportTat")]
    public string? SupportTat { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class CrmKnowledgeBaseCategoryAutoCompDto
{
    [JsonPropertyName("knowledgeBaseCategoryId")]
    public string? KnowledgeBaseCategoryId { get; set; }
    [JsonPropertyName("knowledgeBaseCategory")]
    public string? KnowledgeBaseCategory { get; set; }

}
