using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.LeadType.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.LeadType.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class LeadTypeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllLeadType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLeadType(ISender sender, [FromQuery] AllLeadTypeQuery getLeadType, CancellationToken cancellation)
        {
            var result = await mediator.Send(getLeadType, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateLeadType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateLeadType(CreateLeadTypeCommand createLeadType, CancellationToken cancellation)
        {
            var result = await mediator.Send(createLeadType, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteLeadType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLeadTypeAutoComp(ISender sender, [FromQuery] AutoCompleteLeadTypeQuery getLeadTypeAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getLeadTypeAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateLeadType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateLeadType(UpdateLeadTypeCommand updateLeadType, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateLeadType, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteLeadType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteLeadType(DeleteLedTypeCommand deleteLeadType, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteLeadType, cancellation);
            return Ok(result);
        }
    }
}
