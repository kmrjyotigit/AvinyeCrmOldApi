

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

  
    public class CrmMstDepartmentEntity : BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("department_id")] public  string?  DepartmentId { get; set; }
        [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
        [BsonElement("department_code")] public  string?  DepartmentCode { get; set; }
        [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
        [BsonElement("department")] public  string?  Department { get; set; }
        [BsonElement("master_department_id")] public  string?  MasterDepartmentId { get; set; }

    }



