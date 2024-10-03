using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.Management.ServiceSpam.Commands.Add;
using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add;
using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Queries;
using AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Create;
using AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Delete;
using AvinyeCrm.Support.Application.Features.PrioritySupport.Queries.GetAll;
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

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/SpamService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateSpamService(CreateServiceSpamCommand createServiceSpamCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createServiceSpamCommand, cancellation);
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
        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeletePriorityService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteBusinessType(DeletePrioritySupportCommand deletePrioritySupportCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deletePrioritySupportCommand, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreatePriorityService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateStopService(CreatePrioritySupportCommand createPrioritySupportCommand, CancellationToken cancellation)
        {
            try
            {
                var result = await mediator.Send(createPrioritySupportCommand, cancellation);
                return Ok(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/GetPriorityService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPriorityServiceStopQuery(ISender sender,[FromQuery]  AllPrioritySupportQuery allPrioritySupportQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(allPrioritySupportQuery, cancellation);
            return Ok(result);
        }
    }
