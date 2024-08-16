using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public  class CrmMstContactTypeEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_type_id")] public  string?  ContactTypeId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("contact_type_code")] public  string?  ContactTypeCode { get; set; }
    [BsonElement("offline_id")] public  string?  OfflineId { get; set; }
    [BsonElement("contact_type")] public  string?  ContactType { get; set; }
    [BsonElement("master_contact_type_id")] public  string?  MasterContactTypeId { get; set; }
    

}


