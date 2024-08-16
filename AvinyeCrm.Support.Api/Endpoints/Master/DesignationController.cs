using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.Department.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.Department.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.Designation.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.Designation.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.Profession.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.Profession.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class DesignationController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllDesignation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDesignation(ISender sender,[FromQuery]  AllDesignationQuery getAllDesignationQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllDesignationQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteDesignation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteDesignation(ISender sender, [FromQuery] AutoCompleteDesignationQuery getAutoCompleteDesignationQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAutoCompleteDesignationQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateDesignation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateProfession(CreateDesignationCommand createDesignation, CancellationToken cancellation)
        {
            var result = await mediator.Send(createDesignation, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateDesignation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateDepartment(UpdateDesignationCommand updateDesignation, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateDesignation, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteDesignation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteDepartment(DeleteDesignationCommand deleteDesignation, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteDesignation, cancellation);
            return Ok(result);
        }

    }
}
