


using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;


public  class CrmMstLeadSourceEntity:BaseEntity
{
    
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("lead_source_id")] public  string?  LeadSourceId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("lead_source_code")] public  string?  LeadSourceCode { get; set; }
    [BsonElement("off_line_id")] public  string?  OfflineId { get; set; }
    [BsonElement("lead_source")] public  string?  LeadSource { get; set; }
    [BsonElement("master_lead_source_id")] public  string?  MasterLeadSourceId { get; set; }
    [BsonElement("closure_chances")] public int? ClosureChances { get; set; } = 0;
}


