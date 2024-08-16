using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Whatsapp.SupportTicket.API.Interface;
using Whatsapp.SupportTicket.API.Model;

namespace Whatsapp.SupportTicket.API.Endpoints.CreateTicket
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreateTicketController(ICreateTicketService accountConfig, ILogger<CreateTicketController> logger)
        : ControllerBase
    {
        private ILogger<CreateTicketController> _logger = logger;

        [HttpPost]
        [EnableCors("AllowOrigin")]
        [Route("CreateWhatsAppTicket")]
        public async Task<IActionResult> CreateWhatsAppTicket([FromBody] GenerateTicket obj)
        {
                    var Response = await accountConfig.GenerateTicket(obj);
                    return Ok(Response);
        }




    }
}
