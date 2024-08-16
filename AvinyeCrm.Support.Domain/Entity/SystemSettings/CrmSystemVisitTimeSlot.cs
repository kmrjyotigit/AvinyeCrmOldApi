using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SystemSettings;

public class CrmSystemVisitTimeSlot:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("visit_time_slot_id")] public  string?  VisitTimeSlotId { get; set; }
    [BsonElement("visit_time_slot")] public  string?  VisitTimeSlot { get; set; }
}
