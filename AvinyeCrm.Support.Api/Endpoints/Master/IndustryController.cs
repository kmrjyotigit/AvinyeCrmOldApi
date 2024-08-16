using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.Industry.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.Industry.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class IndustryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllIndustry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetIndustry(ISender sender,[FromQuery]  AllIndustryQuery allIndustryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allIndustryQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteIndustry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteIndustry(ISender sender, [FromQuery] AutoCompleteIndustryTradeQuery autoCompleteIndustryTradeQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteIndustryTradeQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateIndustry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateIndustry(CreateIndustryCommand createIndustryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createIndustryCommand, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateIndustry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateIndustry(UpdateIndustryCommand updateIndustryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateIndustryCommand, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteIndustry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteIndustry(DeleteIndustryCommand deleteIndustryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteIndustryCommand, cancellation);
            return Ok(result);
        }
    }
}
