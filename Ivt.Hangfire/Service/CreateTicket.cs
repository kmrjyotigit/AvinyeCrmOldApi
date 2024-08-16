using Ivt.Hangfire.Features;
using Ivt.Hangfire.Interface;
using Ivt.Hangfire.Models;


namespace Ivt.Hangfire.Service;

public class CreateTicketService(ICrMDbContext applicationDbContext) : ICreateTicketService
{
    public Task<string> PostCreateIvrTicket()
    {

        CreateSupportTicket obgCreateTicket = new CreateSupportTicket();
         _ = obgCreateTicket.CreateIvrTicket(applicationDbContext);
         return Task.FromResult("");
    }


}
