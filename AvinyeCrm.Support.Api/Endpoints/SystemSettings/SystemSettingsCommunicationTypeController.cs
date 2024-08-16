using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.SystemSettings.Queries.CommunicationType;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.SystemSettings
{
    [Produces("application/json")]
    [ApiController]
    public class SystemSettingsCommunicationTypeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompCommunicationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllSystemUser(ISender sender,[FromQuery]  AutoCompleteSystemCommunicationTypeQuery autoCompleteSystemCommunicationTypeQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteSystemCommunicationTypeQuery, cancellation);
            return Ok(result);
        }
        
        // [HttpPost]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/CreateSystemUser")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> PostCreateSystemUser(CreateSystemUserCommand createSystemUserCommand, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(createSystemUserCommand, cancellation);
        //     return Ok(result);
        // }
        //
        // [HttpPost]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/UserLogin")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> PostUserLogin(UserLoginQuery userLoginQuery, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(userLoginQuery, cancellation);
        //     return Ok(result);
        // }
        //

        //
        // [HttpPatch]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/UpdateBusinessTrade")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> UpdateBusinessTrade(UpdateBusinessTradeCommand updateBusinessTrade, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(updateBusinessTrade, cancellation);
        //     return Ok(result);
        // }
        //
        // [HttpDelete]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/DeleteBusinessTrade")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> DeleteBusinessTrade(DeleteBusinessTradeCommand deleteBusinessTrade, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(deleteBusinessTrade, cancellation);
        //     return Ok(result);
        // }
    }
}
