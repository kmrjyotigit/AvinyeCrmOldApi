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

namespace AvinyeCrm.Support.Application.Features.Master.SupportCategory.Queries.GetAll;

 public class AllSupportCategoryQuery : IRequest<PaginatedList<CrmMstSupportCategoryDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllSupportActivityQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllSupportCategoryQuery, PaginatedList<CrmMstSupportCategoryDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstSupportCategoryDto>> Handle(AllSupportCategoryQuery request, CancellationToken cancellationToken)
            {
               var crmMstSupportCategorys= new List<CrmMstSupportCategoryDto>();
                CrmMstSupportCategoryUtility crmMstSupportCategoryUtility = new CrmMstSupportCategoryUtility();
                if (!cache.TryGetValue("crmMstSupportCategory", out IQueryable<CrmMstSupportCategoryDto>? crmMstSupportCategory))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstSupportCategory = applicationDbContext.CrmMstSupportCategory.AsQueryable().Select(x =>
                        new CrmMstSupportCategoryDto
                        {
                            SupportCategoryId = x.SupportCategoryId,
                            SupportCategory = x.SupportCategory,
                            MasterSupportCategoryId = x.MasterSupportCategoryId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("contactBook", crmMstSupportCategory, cacheEntryOption);
                }
                if (crmMstSupportCategory != null)
                    foreach (var supportCategoryCollection in crmMstSupportCategory)
                    {
                        CrmMstSupportCategoryDto crmMstSupportCategoryDto = new CrmMstSupportCategoryDto();
                        crmMstSupportCategoryDto.SupportCategoryId = supportCategoryCollection.SupportCategoryId;
                        crmMstSupportCategoryDto.SupportCategory = supportCategoryCollection.SupportCategory;
                        crmMstSupportCategoryDto.MasterSupportCategoryId = supportCategoryCollection.MasterSupportCategoryId;
                        crmMstSupportCategoryDto.IsActive = supportCategoryCollection.IsActive ;
                        if (!string.IsNullOrEmpty(supportCategoryCollection.MasterSupportCategoryId))
                        {
                            crmMstSupportCategoryDto.MasterSupportCategory =
                                crmMstSupportCategoryUtility.GetSupportCategoryName(
                                    supportCategoryCollection.MasterSupportCategoryId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstSupportCategoryDto.MasterSupportCategory = "Primary";
                        }

                        crmMstSupportCategorys.Add(crmMstSupportCategoryDto);
                    }

                if (request.SearchColoum != null)
                {
                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstSupportCategorys =
                                [
                                    ..crmMstSupportCategorys.AsQueryable().Where(x =>
                                        x.MasterSupportCategory != null && param.matchValue != null && x.SupportCategory != null && (x.SupportCategory.Contains(param.matchValue) ||
                                            x.MasterSupportCategory.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstSupportCategorys =
                                [
                                    ..crmMstSupportCategorys.AsQueryable()
                                        .Where(x => param.matchValue != null && x.SupportCategory != null && Regex.IsMatch(x.SupportCategory,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstSupportCategorys =
                                [
                                    ..crmMstSupportCategorys.AsQueryable().Where(x =>
                                        x.SupportCategory != null && param.matchValue != null && x.MasterSupportCategory != null &&
                                        x.SupportCategory.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstSupportCategorys.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, crmMstSupportCategorys.Count, cancellationToken);
                 return  result;

            }
        }
    }
