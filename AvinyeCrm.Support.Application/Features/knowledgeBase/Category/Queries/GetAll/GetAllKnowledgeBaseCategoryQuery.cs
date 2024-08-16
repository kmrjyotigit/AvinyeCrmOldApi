using System.Text.RegularExpressions;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Queries.GetAll;

 public class AllKnowledgeBaseCategoryQuery : IRequest<PaginatedList<CrmKnowledgeBaseCategoryDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllKnowledgeBaseCategoryQueryHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<AllKnowledgeBaseCategoryQuery, PaginatedList<CrmKnowledgeBaseCategoryDto>>
        {
            public async Task<PaginatedList<CrmKnowledgeBaseCategoryDto>> Handle(AllKnowledgeBaseCategoryQuery request, CancellationToken cancellationToken)
            {
               
                var crmKnowledgeBaseCategory= new List<CrmKnowledgeBaseCategoryDto>();
                var knowledgeBaseCollections =  applicationDbContext.CrmMstKnowledgeBaseCategory.AsQueryable().Select(x=> new { knowledgeBaseCategoryId = x.KnowledgeBaseCategoryId,
                    knowledgeBaseCategory = x.KnowledgeBaseCategory, supportCategory = x.SupportCategory, supportTypeId = x.SupportTypeId,
                    supportGroupId = x.SupportGroupId,
                    priorityIndex = x.PriorityIndex,
                    supportTat = x.SupportTat,x.IsActive,x.IsDeleted}).Where(_=>true);

                foreach (var knowledgeBaseCollection in knowledgeBaseCollections)
                {
                    CrmKnowledgeBaseCategoryDto obgCrmMst= new CrmKnowledgeBaseCategoryDto();
                    obgCrmMst.KnowledgeBaseCategoryId = knowledgeBaseCollection.knowledgeBaseCategoryId;
                    obgCrmMst.KnowledgeBaseCategory = knowledgeBaseCollection.knowledgeBaseCategory;
                    obgCrmMst.SupportCategory = knowledgeBaseCollection.supportCategory;
                    obgCrmMst.SupportType = knowledgeBaseCollection.supportTypeId;
                    obgCrmMst.SupportGroup = knowledgeBaseCollection.supportGroupId;
                    obgCrmMst.IsActive = knowledgeBaseCollection.IsActive == 1 ? "Active" : "Deactive";
                    crmKnowledgeBaseCategory.Add(obgCrmMst);
                }
                if (request.SearchColoum != null)
                {
                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            //string regexPattern = "^J.*";
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmKnowledgeBaseCategory =
                                [
                                    ..crmKnowledgeBaseCategory.AsQueryable()
                                            .Where(x => param.matchValue != null && param.matchValue != null && x.SupportType != null && param.matchValue != null && param.matchValue != null && param.matchValue != null && x.KnowledgeBaseCategory != null && (param.matchValue != null && x.SupportCategory != null && Regex.IsMatch(x.KnowledgeBaseCategory,param.matchValue,RegexOptions.IgnoreCase) ||
                                                Regex.IsMatch(x.SupportType,param.matchValue,RegexOptions.IgnoreCase)))

                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "knowledgeBaseCategory".ToLower())
                            {
                                crmKnowledgeBaseCategory =
                                [
                                    ..crmKnowledgeBaseCategory.AsQueryable()
                                        .Where(x => param.matchValue != null && x.KnowledgeBaseCategory != null && Regex.IsMatch(x.KnowledgeBaseCategory,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "supportCategory".ToLower())
                            {
                                crmKnowledgeBaseCategory =
                                [
                                    ..crmKnowledgeBaseCategory.AsQueryable().Where(x =>
                                        param.matchValue != null && x.SupportCategory != null && Regex.IsMatch(x.SupportCategory,param.matchValue,RegexOptions.IgnoreCase))

                                ];
                            }
                        }
                }
                var result =await crmKnowledgeBaseCategory.AsQueryable().Select(x => new CrmKnowledgeBaseCategoryDto
                {
                    KnowledgeBaseCategoryId = x.KnowledgeBaseCategoryId,
                   KnowledgeBaseCategory = x.KnowledgeBaseCategory,
                    SupportCategory = x.SupportCategory,
                    SupportType = x.SupportType,
                    SupportGroup = x.SupportGroup,
                    SupportTat = x.SupportTat,
                    PriorityIndex = x.PriorityIndex,
                    IsActive = x.IsActive,


                }).PaginatedListAsync(request.PageNumber, request.PageSize,crmKnowledgeBaseCategory.Count, cancellationToken);
                return  result;
            }
        }
    }
