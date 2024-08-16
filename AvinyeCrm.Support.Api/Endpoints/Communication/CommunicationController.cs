using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Address.Commands.Create;
using AvinyeCrm.Support.Application.Features.Address.Commands.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.communication.Commands.Create;
using AvinyeCrm.Support.Application.Features.communication.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Communication
{
    [Produces("application/json")]
    [ApiController]
    public class CommunicationController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateCommunication")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateCommunication(CreateCommunicationCommand createCommunicationCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createCommunicationCommand, cancellation);
            return Ok(result);
        }

        // [HttpGet]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/GetAllCommunication")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> GetCommunication(ISender sender, [FromQuery] AllCommunicationQuery getAllCommunication, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(getAllCommunication, cancellation);
        //     return Ok(result);
        // }
    }
}
