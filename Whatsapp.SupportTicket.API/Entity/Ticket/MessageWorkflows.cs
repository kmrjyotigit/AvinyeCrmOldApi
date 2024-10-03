using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Whatsapp.SupportTicket.API.Entity.Ticket;

public class MessageWorkflowsEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string Action { get; set; }
    public List<string> Keywords { get; set; }
    public bool IsEnabled { get; set; }
}
