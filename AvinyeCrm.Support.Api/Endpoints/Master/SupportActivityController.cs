using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportActivity.Queries.GetAll;
using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Update;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class SupportActivityController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllSupportActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportActivity(ISender sender,[FromQuery]  AllSupportActivityQuery getSupportActivity, CancellationToken cancellation)
        {
            var result = await mediator.Send(getSupportActivity, cancellation);
            return Ok(result);
        }


        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateSupportActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateProfession(CreateSupportActivityCommand createSupportActivity, CancellationToken cancellation)
        {
            var result = await mediator.Send(createSupportActivity, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateSupportActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProfession(UpdateSupportActivityCommand updateSupportActivity, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateSupportActivity, cancellation);
            return Ok(result);
        }
        //
        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteSupportActivity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteProfession(DeleteSupportActivityCommand deleteSupportActivity, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteSupportActivity, cancellation);
            return Ok(result);
        }

    }
}
