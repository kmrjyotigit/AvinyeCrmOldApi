using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Mis.Queries.Support.WorkLog;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.MIS.WorkLog
{
    [Produces("application/json")]
    [ApiController]
    public class WorkLogController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/WorkLog")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportWorkLogQuery(ISender sender, [FromQuery] GetSupportWorkLogQuery getSupportWorkLogQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportWorkLogQuery, cancellation);
            return Ok(result);
        }




    }
}
