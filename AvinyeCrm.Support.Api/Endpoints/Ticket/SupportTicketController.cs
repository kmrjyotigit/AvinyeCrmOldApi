using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.MyDailyWorkLog;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Activity;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.New;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.ShortActivity;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.SkipTicket;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TakeBreak;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.TicketTransfer;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Workend;
using AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Working.Solution;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.AutoTicketAllotment;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.DashboardHeader;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetActivityDetail;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAllActivity;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetAllShortActivity;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetSupportSolutionDetail;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyDashboard;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.MyTicket;
using AvinyeCrm.Support.Application.Features.SupportTicket.Queries.ProfileBind;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Ticket
{
    [Produces("application/json")]
    [ApiController]
    public class SupportTicketController(IMediator mediator) : ControllerBase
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
        [Route("api/v{version:apiVersion}/GetMySupportTicket")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTicket(ISender sender, [FromQuery] AllMyTicketQuery getAllMyTicketQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllMyTicketQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllSupportTicket")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        // [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> GetAllTicket(ISender sender, [FromQuery] AllSupportTicketQuery getAllSupportTicketQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllSupportTicketQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetSupportHeader")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportTicketHeaderInfo(ISender sender, [FromQuery] SupportTicketDashboardHeaderQuery getContactBasicInfo, CancellationToken cancellation)
        {
            var result = await mediator.Send(getContactBasicInfo, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateShortTicketActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBudget(CreateTicketShortActivityCommand createShortTicketActivity, CancellationToken cancellation)
        {
            var result = await mediator.Send(createShortTicketActivity, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetAllShortSupportActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportTicketHeaderInfo(ISender sender, [FromQuery] AllShortActivityDetailQuery getAllShortActivityDetailQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllShortActivityDetailQuery, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateTicketActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBudget(CreateTicketActivityCommand createTicketActivityCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createTicketActivityCommand, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetAllSupportActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllSupportActivity(ISender sender, [FromQuery] AllSupportActivityDetailQuery getAllSupportActivityDetailQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllSupportActivityDetailQuery, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetSupportTicketActivityDetail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportTicketActivityDetail(ISender sender, [FromQuery] SupportTicketActivityDetailQuery getSupportTicketActivityDetailQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportTicketActivityDetailQuery, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateTicketSolutionActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBudget(CreateTicketSolutionActivityCommand createTicketSolutionActivityCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createTicketSolutionActivityCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetSupportTicketSolutionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportTicketActivitySolutionDetail(ISender sender, [FromQuery] SupportTicketSolutionDetailQuery getSupportTicketSolutionDetailQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportTicketSolutionDetailQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetSupportTicketProfileDetail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportTicketProfileDetail(ISender sender, [FromQuery] SupportTicketProfileDetailQuery getSupportTicketProfileDetailQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportTicketProfileDetailQuery, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetSupportAutoTicketAllotment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
       // [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> GetSupportAutoTicketAllotment(ISender sender, [FromQuery] AutoTicketAllotmentQuery autoTicketAllotmentQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(autoTicketAllotmentQuery, cancellation);
            return Ok(result);
        }


        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/WorkEndSupportTicket")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> WorkEndSupport(CreateWorkEndActivityCommand createWorkEndActivityCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createWorkEndActivityCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/TicketTransfer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> TicketTransfer(CreateTicketTransferCommand createTicketTransferCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createTicketTransferCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateTicket")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> TicketTransfer(CreateNewTicketCommand createNewTicketCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createNewTicketCommand, cancellation);
            return Ok(result);
        }
        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/SkipTicket")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> TicketTransfer(CreateSkipTicketCommand createSkipTicketCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createSkipTicketCommand, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/MyTicketStatusWiseCounter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> TicketTransfer(ISender sender, [FromQuery] MyDashboardStatusWiseTicketCounterQuery myDashboardStatusWiseTicketCounterQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(myDashboardStatusWiseTicketCounterQuery, cancellation);
            return Ok(result);
        }
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/MyDailyWorkLogCommand")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> TicketTransfer(ISender sender, [FromQuery] MyDailyWorkLogCommand myDailyWorkLogCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(myDailyWorkLogCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/TakeBreak")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> TakeBreak(CreateTakeBreakCommand createTakeBreakCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createTakeBreakCommand, cancellation);
            return Ok(result);
        }


    }
}
