using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace AvinyeCrm.Support.Domain.Entity.Master;
public  class CrmMstIndustryEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; init; }
    [BsonElement("industry_id")] public  string?  IndustryId { get; init; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; init; }
    [BsonElement("industry_code")] public  string?  IndustryCode { get; init; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; init; }
    [BsonElement("Industry")] public  string?  Industry { get; init; }
    [BsonElement("master_industry_id")] public  string?  MasterIndustryId { get; init; }
}




