using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.WhatsAppMessage.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.WhatsAppMessage.Queries.GetAllRecord;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.WhatsAppMessage
{
    [Produces("application/json")]
    [ApiController]
    public class WhatsAppMessageController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetWhatsAppMessage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTicket(ISender sender, [FromQuery] AllWhatsAppMessageQuery allWhatsAppMessageQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allWhatsAppMessageQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetAllWhatsAppMessage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTicket(ISender sender, [FromQuery] MessageDetailQuery messageDetailQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(messageDetailQuery, cancellation);
            return Ok(result);
        }
    }
}
