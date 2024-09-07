using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.LiveTicket;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.TicketByActivityType;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
using AvinyeCrm.Support.Application.Features.Organization.Commands.QucikOrganization;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.MIS.Support
{
    [Produces("application/json")]
    [ApiController]
    public class TicketController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetSupportLiveTicket")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrganization(ISender sender, [FromQuery] GetSupportLiveTicketQuery getSupportLiveTicketQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportLiveTicketQuery, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/TicketAccordingActivityType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrganization(ISender sender, [FromQuery] TicketByActivityTypeQuery ticketByActivityTypeQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(ticketByActivityTypeQuery, cancellation);
            return Ok(result);
        }




    }
}
