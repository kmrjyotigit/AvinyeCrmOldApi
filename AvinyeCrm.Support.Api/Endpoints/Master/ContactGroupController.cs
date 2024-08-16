using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class ContactGroupController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ContactGroupController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllContactGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllContactGroup(ISender sender,[FromQuery] AllContactGroupQuery getBContactGroup, CancellationToken cancellation)
        {
            var result = await _mediator.Send(getBContactGroup, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteContactGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteContactGroup(ISender sender, [FromQuery] AutoCompleteContactGroupQuery getContactGroupAutoComp, CancellationToken cancellation)
        {
            var result = await _mediator.Send(getContactGroupAutoComp, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateContactGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateContactGroup(CreateContactGroupCommand createContactGroup, CancellationToken cancellation)
        {
            var result = await _mediator.Send(createContactGroup, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateContactGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateContactGroup(UpdateContactGroupCommand updateContactGroup, CancellationToken cancellation)
        {
            var result = await _mediator.Send(updateContactGroup, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteContactGroup")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteContactGroup(DeleteContactGroupCommand deleteContactGroup, CancellationToken cancellation)
        {
            var result = await _mediator.Send(deleteContactGroup, cancellation);
            return Ok(result);
        }
    }
}
