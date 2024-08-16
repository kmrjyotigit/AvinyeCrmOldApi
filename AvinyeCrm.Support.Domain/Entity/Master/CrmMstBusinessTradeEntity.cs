using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace AvinyeCrm.Support.Domain.Entity.Master;
public  class CrmMstBusinessTradeEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; init; }
    [BsonElement("business_trade_id")] public  string?  BusinessTradeId { get; init; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; init; }
    [BsonElement("business_trade_code")] public  string?  BusinessTradeCode { get; init; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; init; }
    [BsonElement("business_trade")] public  string?  BusinessTrade { get; init; }
    [BsonElement("master_business_trade_id")] public  string?  MasterBusinessTradeId { get; init; }
    [BsonElement("closure_chances")] public  string?  ClosureChances { get; init; }
   

}




