using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.SupportCategory;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Queries.GetAll;

 public class AllSupportChildCategoryQuery : IRequest<PaginatedList<CrmMstSupportChildCategoryDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllSupportChildCategoryQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllSupportChildCategoryQuery, PaginatedList<CrmMstSupportChildCategoryDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstSupportChildCategoryDto>> Handle(AllSupportChildCategoryQuery request, CancellationToken cancellationToken)
            {
                var crmMstSupportChildCategorys= new List<CrmMstSupportChildCategoryDto>();
                CrmMstSupportCategoryUtility crmMstSupportCategoryUtility = new CrmMstSupportCategoryUtility();
                if (!cache.TryGetValue("crmMstSupportChildCategory", out IQueryable<CrmMstSupportChildCategoryDto>? crmMstSupportChildCategory))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstSupportChildCategory = applicationDbContext.CrmMstSupportChildCategory.AsQueryable().Select(x =>
                        new CrmMstSupportChildCategoryDto
                        {
                            SupportChildCategoryId = x.SupportChildCategoryId,
                            SupportChildCategory = x.SupportChildCategory,
                            SupportCategoryId  = x.SupportCategoryId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstSupportChildCategory", crmMstSupportChildCategory, cacheEntryOption);
                }
                if (crmMstSupportChildCategory != null)
                    foreach (var supportChildCollection in crmMstSupportChildCategory)
                    {
                        CrmMstSupportChildCategoryDto crmMstSupportChildCategoryDto = new CrmMstSupportChildCategoryDto();
                        crmMstSupportChildCategoryDto.SupportChildCategoryId = supportChildCollection.SupportChildCategoryId;
                        crmMstSupportChildCategoryDto.SupportChildCategory = supportChildCollection.SupportChildCategory;
                        crmMstSupportChildCategoryDto.SupportCategoryId = supportChildCollection.SupportCategoryId;
                        crmMstSupportChildCategoryDto.IsActive = supportChildCollection.IsActive ;
                        if (!string.IsNullOrEmpty(supportChildCollection.SupportCategoryId))
                        {
                            crmMstSupportChildCategoryDto.SupportCategory =
                                crmMstSupportCategoryUtility.GetSupportCategoryNameAcordingCategryId(
                                    supportChildCollection.SupportCategoryId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstSupportChildCategoryDto.SupportCategory = "Primary";
                        }

                        crmMstSupportChildCategorys.Add(crmMstSupportChildCategoryDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstSupportChildCategorys =
                                [
                                    ..crmMstSupportChildCategorys.AsQueryable().Where(x =>
                                        x.SupportCategory != null && param.matchValue != null && x.SupportChildCategory != null && (x.SupportChildCategory.Contains(param.matchValue) ||
                                            x.SupportCategory.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstSupportChildCategorys =
                                [
                                    ..crmMstSupportChildCategorys.AsQueryable()
                                        .Where(x => param.matchValue != null && x.SupportCategory != null && Regex.IsMatch(x.SupportCategory,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstSupportChildCategorys =
                                [
                                    ..crmMstSupportChildCategorys.AsQueryable().Where(x =>
                                        x.SupportChildCategory != null && param.matchValue != null && x.SupportChildCategory != null &&
                                        x.SupportChildCategory.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstSupportChildCategorys.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, crmMstSupportChildCategorys.Count, cancellationToken);
                 return  result;

            }
        }
    }
