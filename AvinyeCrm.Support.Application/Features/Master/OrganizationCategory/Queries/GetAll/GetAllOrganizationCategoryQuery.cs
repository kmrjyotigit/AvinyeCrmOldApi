using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationCategory;
using AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationType;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Queries.GetAll;

 public class AllOrganizationCategoryQuery : IRequest<PaginatedList<CrmMstOrganizationCategoryDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllOrganizationCategoryQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllOrganizationCategoryQuery, PaginatedList<CrmMstOrganizationCategoryDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstOrganizationCategoryDto>> Handle(AllOrganizationCategoryQuery request, CancellationToken cancellationToken)
            {
               
                var crmMstOrganizationCategorys= new List<CrmMstOrganizationCategoryDto>();
                CrmMstOrganizationCategoryUtility crmMstOrganizationCategoryUtility = new CrmMstOrganizationCategoryUtility();
                if (!cache.TryGetValue("CrmMstOrganizationCategory", out IQueryable<CrmMstOrganizationCategoryDto>? crmMstOrganizationCategory))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstOrganizationCategory = applicationDbContext.CrmMstOrganizationCategory.AsQueryable().Select(x =>
                        new CrmMstOrganizationCategoryDto
                        {
                            OrganizationCategoryId = x.OrganizationCategoryId,
                            OrganizationCategory = x.OrganizationCategory,
                            MasterOrganizationCategoryId = x.MasterOrganizationCategoryId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("CrmMstOrganizationType", crmMstOrganizationCategory, cacheEntryOption);
                }
                if (crmMstOrganizationCategory != null)
                    foreach (var organizationCategoryCollection in crmMstOrganizationCategory)
                    {
                        CrmMstOrganizationCategoryDto crmMstOrganizationCategoryDto = new CrmMstOrganizationCategoryDto();
                        crmMstOrganizationCategoryDto.OrganizationCategoryId = organizationCategoryCollection.OrganizationCategoryId;
                        crmMstOrganizationCategoryDto.OrganizationCategory = organizationCategoryCollection.OrganizationCategory;
                        crmMstOrganizationCategoryDto.MasterOrganizationCategoryId = organizationCategoryCollection.MasterOrganizationCategoryId;
                        crmMstOrganizationCategoryDto.IsActive = organizationCategoryCollection.IsActive ;
                        if (!string.IsNullOrEmpty(organizationCategoryCollection.MasterOrganizationCategoryId))
                        {
                            crmMstOrganizationCategoryDto.MasterOrganizationCategory =
                                crmMstOrganizationCategoryUtility.GetOrganizationCategoery(
                                    organizationCategoryCollection.MasterOrganizationCategoryId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstOrganizationCategoryDto.MasterOrganizationCategory = "Primary";
                        }

                        crmMstOrganizationCategorys.Add(crmMstOrganizationCategoryDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstOrganizationCategorys =
                                [
                                    ..crmMstOrganizationCategorys.AsQueryable().Where(x =>
                                        x.MasterOrganizationCategory != null && param.matchValue != null && x.OrganizationCategory != null && (x.OrganizationCategory.Contains(param.matchValue) ||
                                            x.MasterOrganizationCategory.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstOrganizationCategorys =
                                [
                                    ..crmMstOrganizationCategorys.AsQueryable()
                                        .Where(x => param.matchValue != null && x.OrganizationCategory != null && Regex.IsMatch(x.OrganizationCategory,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstOrganizationCategorys =
                                [
                                    ..crmMstOrganizationCategorys.AsQueryable().Where(x =>
                                        x.OrganizationCategory != null && param.matchValue != null && x.MasterOrganizationCategory != null &&
                                        x.OrganizationCategory.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstOrganizationCategorys.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
