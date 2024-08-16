using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemSettings;

public class CrmSystemCommunicationType
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("communication_type_id")] public  string?  CommunicationTypeId { get; set; }
    [BsonElement("communication_type")] public  string?  CommunicationType { get; set; }
    [BsonElement("communication_type_icon")] public  string?  CommunicationTypeIcon { get; set; }
    [BsonElement("communication_type_sys_code")] public  string?  CommunicationTypeSysCode { get; set; }
}
