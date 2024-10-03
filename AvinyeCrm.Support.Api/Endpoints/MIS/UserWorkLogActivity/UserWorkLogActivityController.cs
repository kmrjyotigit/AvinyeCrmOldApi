using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.MisSuportWorkLog;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLog;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.UserWorkLogActivity;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.MIS.UserWorkLogActivity
{
    [Produces("application/json")]
    [ApiController]
    public class UserWorkLogActivityController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UserWorkLog")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportWorkLogQuery(ISender sender, [FromQuery] UserWorkLogActivityQuery userWorkLogActivityQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(userWorkLogActivityQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UserWorkLogQuery")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportUserWorkLogQuery(ISender sender, [FromQuery] GetSupportUserWorkLogQuery getSupportUserWorkLogQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportUserWorkLogQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/MisUserWorkLogQuery")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> MisSupportUserWorkLogQuery(ISender sender, [FromQuery] MisSupportWorkLogQueryMultiParam misSupportWorkLogQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(misSupportWorkLogQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/Mis/WorkLogReportMultiParam")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> WorkLogReportMultiParam(ISender sender, [FromQuery] MisSupportWorkLogQueryMultiParam misSupportWorkLogQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(misSupportWorkLogQuery, cancellation);
            return Ok(result);
        }


    }
}
