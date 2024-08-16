



using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;


public  class CrmMstContactGroupEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("contact_group_id")] public  string?  ContactGroupId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("contact_group_code")] public  string?  ContactGroupCode { get; set; }
    [BsonElement("offline_id")] public  string?  OfflineId { get; set; }
    [BsonElement("contact_group")] public  string?  ContactGroup { get; set; }
    [BsonElement("master_contact_group_id")] public  string?  MasterContactGroupId { get; set; }
    
}


