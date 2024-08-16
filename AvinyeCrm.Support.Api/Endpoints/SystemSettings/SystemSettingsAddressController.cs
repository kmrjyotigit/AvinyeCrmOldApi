using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.SystemSettings.Queries.AddressType;
using AvinyeCrm.Support.Application.Features.SystemSettings.Queries.VisitTime;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.SystemSettings
{
    [Produces("application/json")]
    [ApiController]
    public class SystemSettingsAddressController(IMediator mediator) : ControllerBase
    {
        // [HttpPost]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/CreateAddress")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> CreateAddress(CreateAddressCommand createAddressCommand, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(createAddressCommand, cancellation);
        //     return Ok(result);
        // }
        //
        // [HttpGet]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/GetAllAddress")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> GetBudget(ISender sender, [FromQuery] GetAllAddressQuery getAllAddress, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(getAllAddress, cancellation);
        //     return Ok(result);
        // }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetAutoCompleteSystemAddressType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAddressType(ISender sender, [FromQuery] AutoCompleteSystemAddressTypeQuery autoCompleteSystemAddressTypeQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteSystemAddressTypeQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetAutoCompleteSystemVisitTime")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAddressType(ISender sender, [FromQuery] AutoCompleteSystemVisitTimeQuery autoCompleteSystemVisitTimeQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteSystemVisitTimeQuery, cancellation);
            return Ok(result);
        }
    }
}
