
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

    public class CrmMstLeadTypeEntity : BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("lead_type_id")] public  string?  LeadTypeId { get; set; }
        [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
        [BsonElement("lead_type_code")] public  string?  LeadTypeCode { get; set; }
        [BsonElement("off_line_id")] public  string?  OfflineId { get; set; }
        [BsonElement("lead_type")] public  string?  LeadType { get; set; }
        [BsonElement("master_lead_type_id")] public  string?  MasterLeadTypeId { get; set; }
        [BsonElement("closure_chances")] public int? ClosureChances { get; set; } = 0;
        

    }



