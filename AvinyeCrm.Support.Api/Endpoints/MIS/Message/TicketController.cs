using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Message.WhatsApp;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Message.WhatsAppLog;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.MIS.Message
{
    [Produces("application/json")]
    [ApiController]
    public class MessageController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetWhatsAppMessageLog")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWhatsAppMessage(ISender sender, [FromQuery] GetWhatsAppMessageLogQuery getWhatsAppMessageQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getWhatsAppMessageQuery, cancellation);
            return Ok(result);
        }
        
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetWhatsAppMessageLogDetail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWhatsAppMessage(ISender sender, [FromQuery] GetWhatsLogAppMessageQuery getWhatsLogAppMessageQueryHandler, CancellationToken cancellation)
        {
            var result = await mediator.Send(getWhatsLogAppMessageQueryHandler, cancellation);
            return Ok(result);
        }
        
        
       




    }
}
