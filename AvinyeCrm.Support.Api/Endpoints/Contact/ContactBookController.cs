using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.ContactBook.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.ContactBook.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Contact
{
    [Produces("application/json")]
    [ApiController]
    public class ContactBookController(IMediator mediator) : ControllerBase
    {
        // [HttpPost]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/CreateContact")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> CreateBudget(CreateQuickContactCommand createQuickContact, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(createQuickContact, cancellation);
        //     return Ok(result);
        // }

        // [HttpPost]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/InlineUpdateContact")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> InlineUpdateContact(InlineUpdateContactCommand InlineUpdateContact, CancellationToken cancellation)
        // {
        //     var result = await _mediator.Send(InlineUpdateContact, cancellation);
        //     return Ok(result);
        // }
        //
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllContactBook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBudget(ISender sender, [FromQuery] AllContactBookQuery getBudget, CancellationToken cancellation)
        {
            var result = await mediator.Send(getBudget, cancellation);
            return Ok(result);
        }
        //
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteContactBook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteContactBook(ISender sender, [FromQuery] AutoCompleteContactBookQuery getAutoCompleteContactBookQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAutoCompleteContactBookQuery, cancellation);
            return Ok(result);
        }


    }
}
