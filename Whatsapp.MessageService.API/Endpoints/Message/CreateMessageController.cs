using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Whatsapp.MessageService.API.Interface;
using Whatsapp.MessageService.API.Model;

namespace Whatsapp.MessageService.API.Endpoints.Message
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreateMessageController(ICreateMessageService messageConfig, ILogger<CreateMessageController> logger)
        : ControllerBase
    {
        private ILogger<CreateMessageController> _logger = logger;

        [HttpPost]
        [EnableCors("AllowOrigin")]
        [Route("AutoWhatsAppMessaging")]
        public async Task<IActionResult> AutoMessaging([FromBody] MessageRequest obj)
        {
            var jsonString = System.Text.Json.JsonSerializer.Serialize(obj);
            string id = Guid.NewGuid().ToString();
            System.IO.File.WriteAllText("E:\\WhatsAppLog\\" + id.ToString() + ".json", jsonString);
            Console.WriteLine("█ WebHook with Post executed. ");
            var Response = await messageConfig.MessageRequest(obj);
            return Ok();
                   
                    // return Ok(Response);
        }




    }
}
