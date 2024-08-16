

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

  
    public class CrmMstDesignationEntity : BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("designation_id")] public  string?  DesignationId { get; set; }
        [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
        [BsonElement("designation_code")] public  string?  DesignationCode { get; set; }
        [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
        [BsonElement("designation")] public  string?  Designation { get; set; }
        [BsonElement("master_designation_id")] public  string?  MasterDesignationId { get; set; }

    }



