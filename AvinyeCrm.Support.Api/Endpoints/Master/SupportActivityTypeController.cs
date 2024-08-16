using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Update;
using AvinyeCrm.Support.Application.Features.SupportActivityType.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class SupportActivityTypeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllSupportActivityType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportActivityType(ISender sender,[FromQuery]  AllSupportActivityTypeQuery allSupportActivityTypeQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allSupportActivityTypeQuery, cancellation);
            return Ok(result);
        }
    }
}
