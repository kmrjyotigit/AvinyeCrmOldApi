using ThirdParty.Json.LitJson;

namespace Whatsapp.MessageService.API.Model;

public class MessageRequest
{
    public required string TicketId { get; set; }
    public required string CommunicationDetail { get; set; }
}
