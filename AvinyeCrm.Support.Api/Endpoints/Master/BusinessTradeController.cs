using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class BusinessTradeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllBusinessTrade")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBusinessTrade(ISender sender,[FromQuery]  AllBusinessTradeQuery getBudget, CancellationToken cancellation)
        {
            var result = await mediator.Send(getBudget, cancellation);
            return Ok(result);
        }
        
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteBusinessTrade")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteBusinessTrade(ISender sender, [FromQuery] AutoCompleteBusinessTradeQuery getBusinessTypeAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getBusinessTypeAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateBusinessTrade")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBusinessTrade(CreateBusinessTradeCommand createBudget, CancellationToken cancellation)
        {
            var result = await mediator.Send(createBudget, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateBusinessTrade")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateBusinessTrade(UpdateBusinessTradeCommand updateBusinessTrade, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateBusinessTrade, cancellation);
            return Ok(result);
        }
        
        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteBusinessTrade")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteBusinessTrade(DeleteBusinessTradeCommand deleteBusinessTrade, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteBusinessTrade, cancellation);
            return Ok(result);
        }
    }
}
