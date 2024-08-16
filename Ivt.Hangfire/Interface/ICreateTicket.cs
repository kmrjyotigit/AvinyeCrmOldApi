using Ivt.Hangfire.Models;

namespace Ivt.Hangfire.Interface;

public interface ICreateTicketService
{
    Task<string> PostCreateIvrTicket();
}
