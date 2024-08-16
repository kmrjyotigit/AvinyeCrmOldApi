

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

  
    public class CrmMstProfessionEntity : BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("profession_id")] public  string?  ProfessionId { get; set; }
        [BsonElement("record_number")] public  int?  RecordNumber { get; set; }
        [BsonElement("profession_code")] public  string?  ProfessionCode { get; set; }
        [BsonElement("offlineId")] public  string?  OfflineId { get; set; }
        [BsonElement("profession")] public  string?  Profession { get; set; }
        [BsonElement("master_profession_id")] public  string?  MasterProfessionId { get; set; }
        [BsonElement("closure_chances")] public  string?  ClosureChances { get; set; }
    }



