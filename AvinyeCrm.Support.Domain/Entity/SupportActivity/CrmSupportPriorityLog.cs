

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity;

public class CrmSupportPriorityLogEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("priorityLogId")] public required string  PriorityLogId { get; set; }
    [BsonElement("UserId")] public required string? UserId { get; set; }
    [BsonElement("activityTypeId")] public required string?  ActivityTypeId { get; set; }
    [BsonElement("shuffleIndex")] public required int ?ShuffleIndex { get; set; } = 0;
    [BsonElement("currentCount")] public required int? CurrentCount { get; set; } = 0;
    [BsonElement("count")] public required int ?Count { get; set; } = 0;

}

