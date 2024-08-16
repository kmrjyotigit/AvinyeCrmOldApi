using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.ContactType.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.ContactType.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class ContactTypeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ContactTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllContactType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBusinessTrade(ISender sender,[FromQuery] AllContactTypeQuery getBContactType, CancellationToken cancellation)
        {
            var result = await _mediator.Send(getBContactType, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteContactType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactTypeAutoComp(ISender sender, [FromQuery] AutoCompleteContactTypeQuery getContactTypeAutoComp, CancellationToken cancellation)
        {
            var result = await _mediator.Send(getContactTypeAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateContactType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateContactType(CreateContactTypeCommand createContactType, CancellationToken cancellation)
        {
            var result = await _mediator.Send(createContactType, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateContactType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateContactType(UpdateContactTypeCommand updateContactType, CancellationToken cancellation)
        {
            var result = await _mediator.Send(updateContactType, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteContactType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteLeadSource(DeleteContactTypeCommand deleteContactType, CancellationToken cancellation)
        {
            var result = await _mediator.Send(deleteContactType, cancellation);
            return Ok(result);
        }
    }
}
