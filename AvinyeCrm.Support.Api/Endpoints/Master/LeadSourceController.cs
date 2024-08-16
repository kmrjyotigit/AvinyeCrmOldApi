using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.LeadSource.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.LeadSource.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class LeadSourceController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllLeadSource")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLeadSource(ISender sender,[FromQuery]  AllLeadSourceQuery getLeadSource, CancellationToken cancellation)
        {
            var result = await mediator.Send(getLeadSource, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteLeadSource")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLeadSourceAutoComp(ISender sender, [FromQuery] AutoCompleteLeadSourceQuery getLeadSourceAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getLeadSourceAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateLeadSource")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateLeadSource(CreateLeadSourceCommand createLeadSource, CancellationToken cancellation)
        {
            var result = await mediator.Send(createLeadSource, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateLeadSource")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateLeadSource(UpdateLeadSourceCommand updateLeadSource, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateLeadSource, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteLeadSource")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteLeadSource(DeleteLeadSourceCommand deleteLeadSource, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteLeadSource, cancellation);
            return Ok(result);
        }
    }
}
