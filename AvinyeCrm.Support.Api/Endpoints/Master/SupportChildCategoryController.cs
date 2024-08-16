using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Delete;
using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Update;
using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Master
{
    [Produces("application/json")]
    [ApiController]
    public class SupportChildCategoryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllSupportChildCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupportChildCategory(ISender sender,[FromQuery]  AllSupportChildCategoryQuery getAllSupportChildCategoryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllSupportChildCategoryQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteSupportChildCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteSupportChildCategory(ISender sender, [FromQuery] AutoCompleteSupportChildCategoryQuery getAutoCompleteSupportChildCategoryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAutoCompleteSupportChildCategoryQuery, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateSupportChildCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateSupportChildCategory(CreateSupportChildCategoryCommand createSupportChildCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createSupportChildCategoryCommand, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateSupportChildCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSupportChildCategory(UpdateSupportChildCategoryCommand updateSupportChildCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateSupportChildCategoryCommand, cancellation);
            return Ok(result);
        }
        //
        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteSupportChildCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteSupportChildCategory(DeleteSupportChildCategoryCommand deleteSupportChildCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteSupportChildCategoryCommand, cancellation);
            return Ok(result);
        }

    }
}
