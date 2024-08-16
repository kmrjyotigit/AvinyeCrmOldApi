

using Whatsapp.MessageService.API.Model;

namespace Whatsapp.MessageService.API.Interface;

public interface ICreateMessageService
{
    Task<string> MessageRequest(MessageRequest item);
}
