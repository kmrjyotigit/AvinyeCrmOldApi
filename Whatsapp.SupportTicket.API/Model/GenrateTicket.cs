namespace Whatsapp.SupportTicket.API.Model;

public class GenerateTicket
{
    public string MobileNo { get; set; }
    public string Message { get; set; }
    public string PhoneNoId { get; set; }
  
}

public class CallPickRequest
{
    public string MobileNo { get; set; }
    public string TicketNo { get; set; }
    public int UserId { get; set; }
    
}
