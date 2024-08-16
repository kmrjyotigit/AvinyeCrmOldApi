



using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public  class CrmMstOrganizationGroupEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("organization_group_id")] public  string?  OrganizationGroupId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("organization_group_code")] public  string?  OrganizationGroupCode { get; set; }
    [BsonElement("off_line_id")] public  string?  OfflineId { get; set; }
    [BsonElement("organization_group")] public  string?  OrganizationGroup { get; set; }
    [BsonElement("master_organization_group_id")] public  string?  MasterOrganizationGroupId { get; set; }
    [BsonElement("closure_chances")] public int? ClosureChances { get; set; } = 0;
    
    

}


