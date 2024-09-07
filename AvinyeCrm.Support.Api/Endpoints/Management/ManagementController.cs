using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add;
using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Queries;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.Management;

    // GET
    [Produces("application/json")]
    [ApiController]
    public class ManagementController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllServiceStopQuery")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServiceStopQuery(ISender sender,[FromQuery]  AllServiceStopQuery allServiceStopQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allServiceStopQuery, cancellation);
            return Ok(result);
        }
        //
        // [HttpGet]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/AutoCompleteKnowledgeBaseCategory")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> GetAutoCompleteBusinessType(ISender sender, [FromQuery] AutoCompleteKnowledgeBaseCategory getAutoCompleteKnowledgeBaseCategory, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(getAutoCompleteKnowledgeBaseCategory, cancellation);
        //     return Ok(result);
        // }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/StopService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateStopService(CreateServiceStopCommand createServiceStopCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createServiceStopCommand, cancellation);
            return Ok(result);
        }

        // [HttpPatch]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/UpdateKnowledgeBaseCategory")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> UpdateBusinessType(UpdateKnowledgeBaseCategoryCommand updateKnowledgeBaseCategoryCommand, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(updateKnowledgeBaseCategoryCommand, cancellation);
        //     return Ok(result);
        // }
        //
        // [HttpDelete]
        // [EnableCors("CorsPolicyAny")]
        // [ApiVersion("1.0")]
        // [Route("api/v{version:apiVersion}/DeleteKnowledgeBaseCategory")]
        // [ProducesResponseType(StatusCodes.Status200OK)]
        // public async Task<IActionResult> DeleteBusinessType(DeleteKnowledgeBaseCategoryCommand deleteKnowledgeBaseCategoryCommand, CancellationToken cancellation)
        // {
        //     var result = await mediator.Send(deleteKnowledgeBaseCategoryCommand, cancellation);
        //     return Ok(result);
        // }
    }
