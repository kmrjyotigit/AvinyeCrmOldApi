using Asp.Versioning;
using AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Create;
using AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Delete;
using AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Update;
using AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Queries.AutoComplete;
using AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AvinyeCrm.Support.Api.Endpoints.knowledgeBase;

    // GET
    [Produces("application/json")]
    [ApiController]
    public class KnowledgeBaseCategoryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AllKnowledgeBaseCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBusinessType(ISender sender,[FromQuery]  AllKnowledgeBaseCategoryQuery getAllKnowledgeBaseCategoryQuery, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAllKnowledgeBaseCategoryQuery, cancellation);
            return Ok(result);
        }

        [HttpGet]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/AutoCompleteKnowledgeBaseCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAutoCompleteBusinessType(ISender sender, [FromQuery] AutoCompleteKnowledgeBaseCategory getAutoCompleteKnowledgeBaseCategory, CancellationToken cancellation)
        {
            var result = await mediator.Send(getAutoCompleteKnowledgeBaseCategory, cancellation);
            return Ok(result);
        }

        [HttpPost]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/CreateKnowledgeBaseCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateBusinessType(CreateknowledgeBaseCategoryCommand createknowledgeBaseCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(createknowledgeBaseCategoryCommand, cancellation);
            return Ok(result);
        }

        [HttpPatch]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/UpdateKnowledgeBaseCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateBusinessType(UpdateKnowledgeBaseCategoryCommand updateKnowledgeBaseCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(updateKnowledgeBaseCategoryCommand, cancellation);
            return Ok(result);
        }

        [HttpDelete]
        [EnableCors("CorsPolicyAny")]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/DeleteKnowledgeBaseCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteBusinessType(DeleteKnowledgeBaseCategoryCommand deleteKnowledgeBaseCategoryCommand, CancellationToken cancellation)
        {
            var result = await mediator.Send(deleteKnowledgeBaseCategoryCommand, cancellation);
            return Ok(result);
        }
    }
