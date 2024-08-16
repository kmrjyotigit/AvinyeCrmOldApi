
using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public  class CrmMstBusinessTypeEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("business_type_id")] public  string?  BusinessTypeId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("business_type_code")] public  string?  BusinessTypeCode { get; set; }
    [BsonElement("offline_id")] public  string?  OfflineId { get; set; }
    [BsonElement("business_type")] public  string?  BusinessType { get; set; }
    [BsonElement("master_business_type_id")] public  string?  MasterBusinessTypeId { get; set; }
    [BsonElement("closure_chances")] public  string?  ClosureChances { get; set; }
}
