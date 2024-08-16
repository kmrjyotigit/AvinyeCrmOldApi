using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.BusinessType.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.BusinessType.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class BusinessTypeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllBusinessType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBusinessType(ISender sender,[FromQuery]  AllBusinessTypeQuery getBudget, CancellationToken cancellation)
        {
            var result = await mediator.Send(getBudget, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteBusinessType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteBusinessType(ISender sender, [FromQuery] AutoCompleteBusinessTypeQuery getBusinessTypeAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getBusinessTypeAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateBusinessType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBusinessType(CreateBusinessTypeCommand createBudget, CancellationToken cancellation)
        {
            var result = await mediator.Send(createBudget, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateBusinessType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateBusinessType(UpdateBusinessTypeCommand updateBusinessType, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateBusinessType, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteBusinessType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteBusinessType(DeleteBusinessTypeCommand deleteBusinessType, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteBusinessType, cancellation);
            return Ok(result);
        }
    }
}
