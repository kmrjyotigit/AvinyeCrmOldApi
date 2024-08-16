using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.BusinessTrade;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Industry;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Queries.GetAll;

 public class AllIndustryQuery : IRequest<PaginatedList<CrmMstIndustryDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        internal class AllIndustryQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllIndustryQuery, PaginatedList<CrmMstIndustryDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstIndustryDto>> Handle(AllIndustryQuery request, CancellationToken cancellationToken)
            {
                var crmMstIndustrys= new List<CrmMstIndustryDto>();
                CrmMstIndustryUtility crmMstIndustryUtility = new CrmMstIndustryUtility();
                if (!cache.TryGetValue("crmMstIndustry", out IQueryable<CrmMstIndustryDto>? crmMstIndustry))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstIndustry = applicationDbContext.CrmMstIndustry.AsQueryable().Select(x =>
                        new CrmMstIndustryDto()
                        {
                            IndustryId = x.IndustryId,
                            Industry = x.Industry,
                            MasterIndustryId = x.MasterIndustryId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstIndustry", crmMstIndustry, cacheEntryOption);
                }
                if (crmMstIndustry != null)
                    foreach (var industryCollection in crmMstIndustry)
                    {
                        CrmMstIndustryDto crmMstIndustryDto = new CrmMstIndustryDto
                            {
                                IndustryId = industryCollection.IndustryId,
                                Industry = industryCollection.Industry,
                                MasterIndustryId = industryCollection.MasterIndustryId,
                                IsActive = industryCollection.IsActive
                            };
                        if (!string.IsNullOrEmpty(industryCollection.MasterIndustryId))
                        {
                            crmMstIndustryDto.MasterIndustry =
                                crmMstIndustryUtility.GetIndustry(
                                    industryCollection.MasterIndustryId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstIndustryDto.MasterIndustry = "Primary";
                        }

                        crmMstIndustrys.Add(crmMstIndustryDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstIndustrys =
                                [
                                    ..crmMstIndustrys.AsQueryable().Where(x =>
                                        x.MasterIndustry != null && param.matchValue != null && x.Industry != null && (x.Industry.Contains(param.matchValue) ||
                                            x.MasterIndustry.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstIndustrys =
                                [
                                    ..crmMstIndustrys.AsQueryable()
                                        .Where(x => param.matchValue != null && x.Industry != null && Regex.IsMatch(x.Industry,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstIndustrys =
                                [
                                    ..crmMstIndustrys.AsQueryable().Where(x =>
                                        x.Industry != null && param.matchValue != null && x.MasterIndustry != null &&
                                        x.Industry.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstIndustrys.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
