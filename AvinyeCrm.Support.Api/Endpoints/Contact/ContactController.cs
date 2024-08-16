using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Contact.Commands.Address.Create;
using AvinyeCrm.Support.Application.Features.Contact.Commands.CreateCommunicationInfo;
using AvinyeCrm.Support.Application.Features.Contact.Commands.InlineUpdate;
using AvinyeCrm.Support.Application.Features.Contact.Commands.JobExperience.Create;
using AvinyeCrm.Support.Application.Features.Contact.Commands.PrimaryInfo;
using AvinyeCrm.Support.Application.Features.Contact.Commands.QucikContact;
using AvinyeCrm.Support.Application.Features.Contact.Queries.Address;
using AvinyeCrm.Support.Application.Features.Contact.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Contact.Queries.CommunicationInfo;
using AvinyeCrm.Support.Application.Features.Contact.Queries.Dashboard;
using AvinyeCrm.Support.Application.Features.Contact.Queries.DashboardHeader;
using AvinyeCrm.Support.Application.Features.Contact.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.Contact.Queries.JobExperience;
using AvinyeCrm.Support.Application.Features.Contact.Queries.PrimaryInfo;
using AvinyeCrm.Support.Application.Features.Organization.Queries.PrimaryInfo;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Contact
{
    [Produces("application/json")]
    [ApiController]
    public class ContactController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateContact")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBudget(CreateQuickContactCommand createQuickContact, CancellationToken cancellation)
        {
            var result = await mediator.Send(createQuickContact, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/InlineUpdateContact")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> InlineUpdateContact(InlineUpdateContactCommand inlineUpdateContact, CancellationToken cancellation)
        {
            var result = await mediator.Send(inlineUpdateContact, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllContact")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBudget(ISender sender, [FromQuery] AllContactQuery getBudget, CancellationToken cancellation)
        {
            var result = await mediator.Send(getBudget, cancellation);
            return Ok(result);
        }

        // [HttpGet]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/GetContactBasicInfo")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> GetContactBasicInfo(ISender sender, [FromQuery] ContactBasicInfoQuery getContactBasicInfo, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(getContactBasicInfo, cancellation);
        //     return Ok(result);
        // }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteContact")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteOrganization(ISender sender, [FromQuery] AutoCompleteContactQuery getContactAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getContactAutoComp, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetContactDashboardHeader")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactDashboardHeader(ISender sender, [FromQuery] DashboardHeaderQuery dashboardHeaderQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(dashboardHeaderQuery, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdatePrimaryInfoContact")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostUpdateContactPrimaryInfoCommand(UpdateContactPrimaryInfoCommand updateContactPrimaryInfoCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateContactPrimaryInfoCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetContactPrimaryInfoAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactPrimaryInfoAccordingContactId(ISender sender, [FromQuery] ContactPrimaryInfoQuery contactPrimaryInfoQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(contactPrimaryInfoQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateContactCommunicationInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateContactCommunicationInfo(CreateContactCommunicationInfoCommand createContactCommunicationInfoCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createContactCommunicationInfoCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetContactCommunicationAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactPrimaryInfoAccordingContactId(ISender sender, [FromQuery] AllContactCommunicationQuery allContactCommunicationQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allContactCommunicationQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateContactJobExperience")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateContactJobExperience(CreateContactJobExperienceCommand createContactJobExperienceCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createContactJobExperienceCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetContactJobExperienceAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactJobExperienceAccordingContactId(ISender sender, [FromQuery] AllContactJobExperienceQuery allContactJobExperienceQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allContactJobExperienceQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/PostCreateContactAddress")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostCreateContactAddress(CreateContactAddressCommand createContactAddressCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createContactAddressCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetContactAddressAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactAddressAccordingContactId(ISender sender, [FromQuery] AllContactAddressQuery allContactAddressQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allContactAddressQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetBasicDashboardAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBasicDashboardAccordingContactId(ISender sender, [FromQuery] ContactDashboardBasicQuery contactDashboardBasicQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(contactDashboardBasicQuery, cancellation);
            return Ok(result);
        }

    }
}
