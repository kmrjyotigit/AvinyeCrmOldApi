using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Queries.GetAll;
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
    public class OrganizationGroupController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllOrganizationGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationGroup(ISender sender, [FromQuery] AllOrganizationGroupQuery allOrganizationGroupQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allOrganizationGroupQuery, cancellation);
            return Ok(result);
        }


        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateOrganizationGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrganizationType(CreateOrganizationGroupCommand createOrganizationGroupCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createOrganizationGroupCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteOrganizationGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationCategoryAutoComp(ISender sender, [FromQuery] AutoCompleteOrganizationGroupQuery autoCompleteOrganizationGroupQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteOrganizationGroupQuery, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateOrganizationGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateOrganizationType(UpdateOrganizationGroupCommand updateOrganizationGroupCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateOrganizationGroupCommand, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteOrganizationGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteOrganizationType(DeleteOrganizationGroupCommand deleteOrganizationGroupCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteOrganizationGroupCommand, cancellation);
            return Ok(result);
        }

    }
}
