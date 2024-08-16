using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Queries.AutoComplete
{
    public class AutoCompleteKnowledgeBaseCategory : IRequest<List<CrmKnowledgeBaseCategoryAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteKnowledgeBaseCategoryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteKnowledgeBaseCategory, List<CrmKnowledgeBaseCategoryAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmKnowledgeBaseCategoryAutoCompDto>> Handle(AutoCompleteKnowledgeBaseCategory request, CancellationToken cancellationToken)
            {
                var knowledgeBaseCategory = applicationDbContext.CrmMstKnowledgeBaseCategory.AsQueryable().AsNoTracking().Select(x => new { knowledgeBaseCategoryId = x.KnowledgeBaseCategoryId, knowledgeBaseCategory = x.KnowledgeBaseCategory,x.IsDeleted});
                if (request.SearchParam != null)
                {
                    knowledgeBaseCategory = knowledgeBaseCategory.AsQueryable().Where(x => x.knowledgeBaseCategory!.Contains(request.SearchParam,StringComparison.CurrentCultureIgnoreCase)).Take(10);
                }
                var result = knowledgeBaseCategory.AsQueryable().Select(x => new CrmKnowledgeBaseCategoryAutoCompDto
                {
                    KnowledgeBaseCategoryId = x.knowledgeBaseCategoryId,
                    KnowledgeBaseCategory = x.knowledgeBaseCategory
                }).OrderBy(x=>x.KnowledgeBaseCategory);
                return Task.FromResult(result.ToList());

            }
        }
    }
}
