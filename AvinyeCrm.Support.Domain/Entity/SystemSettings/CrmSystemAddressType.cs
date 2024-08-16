using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemSettings;

public class CrmSystemAddressType:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("address_type_id")] public  string?  AddressTypeId { get; set; }
    [BsonElement("address_type")] public  string?  AddressType { get; set; }
}
