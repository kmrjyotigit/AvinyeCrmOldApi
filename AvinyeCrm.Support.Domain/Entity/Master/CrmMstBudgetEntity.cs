
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson.Serialization.Attributes;
namespace AvinyeCrm.Support.Domain.Entity.Master;

public  class CrmMstBudgetEntity :BaseEntity
{
    [BsonElement("budget_id")] public  string?  BudgetId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("budget_code")] public  string?  BudgetCode { get; set; }
    [BsonElement("offline_id")] public  string?  OfflineId { get; set; }
    [BsonElement("budget_minimum")] public  string?  BudgetMinimum { get; set; }
    [BsonElement("budget_maximum")] public  string?  BudgetMaximum { get; set; }
    [BsonElement("closure_chances")] public  string?  ClosureChances { get; set; }
}



