using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Update;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class SupportCategoryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllSupportCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportCategory(ISender sender,[FromQuery]  AllSupportCategoryQuery getAllSupportCategoryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllSupportCategoryQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteSupportCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteSupportCategory(ISender sender, [FromQuery] AutoCompleteSupportCategoryQuery getAutoCompleteSupportCategory, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAutoCompleteSupportCategory, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateSupportCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateSupportCategory(CreateSupportCategoryCommand createSupportCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createSupportCategoryCommand, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateSupportCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProfession(UpdateSupportCategoryCommand updateSupportCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateSupportCategoryCommand, cancellation);
            return Ok(result);
        }
        //
        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteSupportCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteProfession(DeleteSupportCategoryCommand deleteSupportCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteSupportCategoryCommand, cancellation);
            return Ok(result);
        }

    }
}
