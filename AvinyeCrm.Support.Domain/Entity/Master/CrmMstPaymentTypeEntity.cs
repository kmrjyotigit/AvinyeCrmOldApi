
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmMstPaymentTypeEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("payment_type_id")] public  string?  PaymentTypeId { get; set; }
    [BsonElement("payment_type")] public  string?  PaymentType { get; set; }
    [BsonElement("payment_type_code")] public  string?  PaymentTypeCode { get; set; }
    [BsonElement("payment_type_sys_code")] public  string?  PaymentTypeSysCode { get; set; }
}
