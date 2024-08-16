using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Inventory;
public  class CrmMstBusinessTradeEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; init; }
    [BsonElement("brand_id")] public  string?  BusinessTradeId { get; init; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; init; }
    [BsonElement("brand_code")] public  string?  BusinessTradeCode { get; init; }
    [BsonElement("offlineId")] public  string?  OfflineId { get; init; }
    [BsonElement("brand")] public  string?  BusinessTrade { get; init; }
    [BsonElement("master_brand_id")] public  string?  MasterBusinessTradeId { get; init; }
    [BsonElement("brand_logo")] public  string?  ClosureChances { get; init; }
    // https://ravindradevrani.medium.com/image-upload-crud-operations-in-net-core-apis-7407f111d2f4

}




