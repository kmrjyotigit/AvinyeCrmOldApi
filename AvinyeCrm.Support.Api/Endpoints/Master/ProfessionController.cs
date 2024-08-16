using Asp.Versioning;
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
    public class ProfessionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProfessionController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllProfession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProfession(ISender sender,[FromQuery]  AllProfessionQuery getProfession, CancellationToken cancellation)
        {
            var result = await _mediator.Send(getProfession, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteProfession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteProfession(ISender sender, [FromQuery] AutoCompleteProfessionQuery getProfession, CancellationToken cancellation)
        {
            var result = await _mediator.Send(getProfession, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateProfession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateProfession(CreateProfessionCommand createProfession, CancellationToken cancellation)
        {
            var result = await _mediator.Send(createProfession, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateProfession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProfession(UpdateProfessionCommand updateProfession, CancellationToken cancellation)
        {
            var result = await _mediator.Send(updateProfession, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteProfession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteProfession(DeleteProfessionCommand deleteProfession, CancellationToken cancellation)
        {
            var result = await _mediator.Send(deleteProfession, cancellation);
            return Ok(result);
        }

    }
}
