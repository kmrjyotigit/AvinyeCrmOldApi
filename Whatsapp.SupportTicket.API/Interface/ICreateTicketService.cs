
using Whatsapp.SupportTicket.API.Model;

namespace Whatsapp.SupportTicket.API.Interface;

public interface ICreateTicketService
{
    Task<string> GenerateTicket(GenerateTicket item);
}
