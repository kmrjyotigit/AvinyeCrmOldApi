namespace Ivt.Hangfire.Models;

public class CreateTicketTicketRequest
{
    public List<TicketRecQuestMobileNo> ticketRecQuestMobileNo = new List<TicketRecQuestMobileNo>();
}

public class TicketRecQuestMobileNo
{
    public required string MobileNo { get; set; }
}
