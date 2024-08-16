using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Organization.Commands.Address.Create;
using AvinyeCrm.Support.Application.Features.Organization.Commands.CreateCommunicationInfo;
using AvinyeCrm.Support.Application.Features.Organization.Commands.InlineUpdate;
using AvinyeCrm.Support.Application.Features.Organization.Commands.PrimaryInfo;
using AvinyeCrm.Support.Application.Features.Organization.Commands.QucikOrganization;
using AvinyeCrm.Support.Application.Features.Organization.Queries.Address;
using AvinyeCrm.Support.Application.Features.Organization.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Organization.Queries.AutoCompleteChildOrganization;
using AvinyeCrm.Support.Application.Features.Organization.Queries.CommunicationInfo;
using AvinyeCrm.Support.Application.Features.Organization.Queries.Dashboard;
using AvinyeCrm.Support.Application.Features.Organization.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.Organization.Queries.PrimaryInfo;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Organization
{
    [Produces("application/json")]
    [ApiController]
    public class OrganizationController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateOrganization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrganization(CreateQuickOrganizationCommand createQuickOrganization, CancellationToken cancellation)
        {
            var result = await mediator.Send(createQuickOrganization, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllOrganization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganization(ISender sender, [FromQuery] AllOrganizationQuery getOrganization, CancellationToken cancellation)
        {
            var result = await mediator.Send(getOrganization, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteChildOrganization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AutoCompleteChildOrganization(ISender sender, [FromQuery] AutoCompleteChildOrganizationQuery autoCompleteChildOrganizationQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteChildOrganizationQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetOrganizationBasicInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationBasicInfo(ISender sender, [FromQuery] OrganizationBasicInfoQuery getOrganizationBasicInfo, CancellationToken cancellation)
        {
            var result = await mediator.Send(getOrganizationBasicInfo, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/InlineUpdateOrganization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> InlineUpdateOrganization(InlineUpdateOrganizationCommand inilineUpdateOrganization, CancellationToken cancellation)
        {
            var result = await mediator.Send(inilineUpdateOrganization, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteOrganization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteOrganization(ISender sender, [FromQuery] AutoCompleteOrganizationQuery getOrganizationAutoComp, CancellationToken cancellation)
        {
            var result = await mediator.Send(getOrganizationAutoComp, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetOrganizationCommunicationAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactPrimaryInfoAccordingContactId(ISender sender, [FromQuery] AllOrganizationCommunicationQuery allOrganizationCommunicationQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allOrganizationCommunicationQuery, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateOrganizationCommunicationInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateContactCommunicationInfo(CreateOrganizationCommunicationInfoCommand createOrganizationCommunicationInfoCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createOrganizationCommunicationInfoCommand, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/PostCreateOrganizationAddress")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostCreateContactAddress(CreateOrganizationAddressCommand createOrganizationAddressCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createOrganizationAddressCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetOrganizationAddressAccordingContactId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationAddressAccordingOrganizationId(ISender sender, [FromQuery] AllOrganizationAddressQuery allOrganizationAddressQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allOrganizationAddressQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdatePrimaryInfoOrganization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostUpdatePrimaryInfoOrganization(UpdateOrganizationPrimaryInfoCommand updateOrganizationPrimaryInfoCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateOrganizationPrimaryInfoCommand, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetOrganizationPrimaryInfoAccordingOrganizationId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrganizationPrimaryInfoAccordingOrganizationId(ISender sender, [FromQuery] GetOrganizationPrimaryInfoQuery getOrganizationPrimaryInfoQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getOrganizationPrimaryInfoQuery, cancellation);
            return Ok(result);
        }

        // [HttpPost]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/addAddress")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> AddAddress(InlineUpdateOrganizationCommand inilineUpdateOrganization, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(inilineUpdateOrganization, cancellation);
        //     return Ok(result);
        // }
    }
}
