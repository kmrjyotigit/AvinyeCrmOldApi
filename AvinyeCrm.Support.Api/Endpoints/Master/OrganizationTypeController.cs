using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class OrganizationTypeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllOrganizationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationType(ISender sender, [FromQuery] AllOrganizationTypeQuery getLeadType, CancellationToken cancellation)
        {
            var result = await mediator.Send(getLeadType, cancellation);
            return Ok(result);
        }


        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateOrganizationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrganizationType(CreateOrganizationTypeCommand createOrganizationType, CancellationToken cancellation)
        {
            var result = await mediator.Send(createOrganizationType, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteOrganizationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationTypeAutoComp(ISender sender, [FromQuery] AutoCompleteOrganizationTypeQuery getOrganizationTypeAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getOrganizationTypeAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateOrganizationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateOrganizationType(UpdateOrganizationTypeCommand updateOrganizationType, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateOrganizationType, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteOrganizationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteOrganizationType(DeleteOrganizationTypeCommand deleteOrganizationType, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteOrganizationType, cancellation);
            return Ok(result);
        }

    }
}
