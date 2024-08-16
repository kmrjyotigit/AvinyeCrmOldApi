using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.Create;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.CreateNewTicketConfig;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.LogOut;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.StatusWiseTicketTransfer;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.TicketOperationMode;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Queries.AllSystemUser;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Queries.login;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.SystemSettings
{
    [Produces("application/json")]
    [ApiController]
    public class SystemUserController(IMediator mediator) : ControllerBase
    {
        // [HttpGet]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/AllSystemUser")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> GetAllSystemUser(ISender sender,[FromQuery]  GetAllSystemUserQuery getBudget, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(getBudget, cancellation);
        //     return Ok(result);
        // }
        
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateSystemUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostCreateSystemUser(CreateSystemUserCommand createSystemUserCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createSystemUserCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UserLogin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostUserLogin(UserLoginQuery userLoginQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(userLoginQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllSystemUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetContactTypeAutoComp(ISender sender, [FromQuery] AllSystemUserQuery allSystemUserQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allSystemUserQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetAutoCompleteUserMaster")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteUserMaster(ISender sender, [FromQuery] AutoCompleteUserMasterQuery autoCompleteUserMasterQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoCompleteUserMasterQuery, cancellation);
            return Ok(result);
        }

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

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateTicketAllotmentMode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTicketOperationMode(TicketOperationModeCommand ticketOperationModeCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(ticketOperationModeCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateNewTicketConfiguration")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTicketOperationMode(CreateNewTicketConfigCommand createNewTicketConfigCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createNewTicketConfigCommand, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/StatusWiseTicketTransfer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTicketOperationMode(CreatStatusWiseTicketTransferCommand creatStatusWiseTicketTransferCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(creatStatusWiseTicketTransferCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/LogOutCommand")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PostUserLogout(CreatLogOutCommand creatLogOutCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(creatLogOutCommand, cancellation);
            return Ok(result);
        }
    }
}
