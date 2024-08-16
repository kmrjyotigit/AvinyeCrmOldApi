



using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public  class CrmMstOrganizationCategoryEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("organization_category_id")] public  string?  OrganizationCategoryId { get; set; }
    [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
    [BsonElement("organization_category_code")] public  string?  OrganizationCategoryCode { get; set; }
    [BsonElement("off_line_id")] public  string?  OfflineId { get; set; }
    [BsonElement("organization_category")] public  string?  OrganizationCategory { get; set; }
    [BsonElement("master_organization_category_id")] public  string?  MasterOrganizationCategoryId { get; set; }
    [BsonElement("closure_chances")] public int? ClosureChances { get; set; } = 0;
    
    

}


