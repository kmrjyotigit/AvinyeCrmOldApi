using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.Department.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.Department.Queries.GetAll;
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
    public class DepartmentController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDepartment(ISender sender,[FromQuery]  AllDepartmentQuery getAllDepartmentQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllDepartmentQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteDepartment(ISender sender, [FromQuery] AutoCompleteDepartmentQuery getAutoCompleteDepartmentQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAutoCompleteDepartmentQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateProfession(CreateDepartmentCommand createDepartment, CancellationToken cancellation)
        {
            var result = await mediator.Send(createDepartment, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateDepartment(UpdateDepartmentCommand updateDepartment, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateDepartment, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteDepartment(DeleteDepartmentCommand deleteDepartment, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteDepartment, cancellation);
            return Ok(result);
        }

    }
}
