using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Queries.GetAll;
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
    public class OrganizationCategoryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllOrganizationCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationCategory(ISender sender, [FromQuery] AllOrganizationCategoryQuery allOrganizationCategoryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allOrganizationCategoryQuery, cancellation);
            return Ok(result);
        }


        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateOrganizationCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrganizationType(CreateOrganizationCategoryCommand createOrganizationCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createOrganizationCategoryCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteOrganizationCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationCategoryAutoComp(ISender sender, [FromQuery] AutoCompleteOrganizationCategoryQuery autoCompleteOrganizationCategoryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteOrganizationCategoryQuery, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateOrganizationCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateOrganizationType(UpdateOrganizationCategoryCommand updateOrganizationCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateOrganizationCategoryCommand, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteOrganizationCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteOrganizationType(DeleteOrganizationCategoryCommand deleteOrganizationCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteOrganizationCategoryCommand, cancellation);
            return Ok(result);
        }

    }
}
