



using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public  class CrmMstOrganizationTypeEntity : BaseEntity
{
    public string organizationTypeId;
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("organization_type_id")] public  string?  OrganizationTypeId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("organization_type_code")] public  string?  OrganizationTypeCode { get; set; }
    [BsonElement("off_line_id")] public  string?  OfflineId { get; set; }
    [BsonElement("organization_type")] public  string?  OrganizationType { get; set; }
    [BsonElement("master_organization_type_id")] public  string?  MasterOrganizationTypeId { get; set; }
    [BsonElement("closure_chances")] public int? ClosureChances { get; set; } = 0;
    
    

}


