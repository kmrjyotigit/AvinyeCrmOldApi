using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.BusinessTrade;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Queries.GetAll;

 public class AllBusinessTradeQuery : IRequest<PaginatedList<CrmMstBusinessTradeDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        internal class AllBusinessTradeQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllBusinessTradeQuery, PaginatedList<CrmMstBusinessTradeDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstBusinessTradeDto>> Handle(AllBusinessTradeQuery request, CancellationToken cancellationToken)
            {
                var crmMstBusinessTrades= new List<CrmMstBusinessTradeDto>();
                CrmMstBusinessTradeUtility crmMstBusinessTradeUtility = new CrmMstBusinessTradeUtility();
                if (!cache.TryGetValue("crmMstBusinessTrade", out IQueryable<CrmMstBusinessTradeDto>? crmMstBusinessTrade))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstBusinessTrade = applicationDbContext.CrmMstBusinessTrade.AsQueryable().Select(x =>
                        new CrmMstBusinessTradeDto
                        {
                            BusinessTradeId = x.BusinessTradeId,
                            BusinessTrade = x.BusinessTrade,
                            MasterBusinessTradeId = x.MasterBusinessTradeId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstBusinessType", crmMstBusinessTrade, cacheEntryOption);
                }
                if (crmMstBusinessTrade != null)
                    foreach (var businessTradeCollection in crmMstBusinessTrade)
                    {
                        CrmMstBusinessTradeDto crmMstBusinessTradeDto = new CrmMstBusinessTradeDto
                            {
                                BusinessTradeId = businessTradeCollection.BusinessTradeId,
                                BusinessTrade = businessTradeCollection.BusinessTrade,
                                MasterBusinessTrade = businessTradeCollection.MasterBusinessTradeId,
                                IsActive = businessTradeCollection.IsActive
                            };
                        if (!string.IsNullOrEmpty(businessTradeCollection.MasterBusinessTradeId))
                        {
                            crmMstBusinessTradeDto.MasterBusinessTrade =
                                crmMstBusinessTradeUtility.GetBusinessTradeName(
                                    businessTradeCollection.MasterBusinessTradeId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstBusinessTradeDto.MasterBusinessTrade = "Primary";
                        }

                        crmMstBusinessTrades.Add(crmMstBusinessTradeDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstBusinessTrades =
                                [
                                    ..crmMstBusinessTrades.AsQueryable().Where(x =>
                                        x.MasterBusinessTrade != null && param.matchValue != null && x.BusinessTrade != null && (x.BusinessTrade.Contains(param.matchValue) ||
                                            x.MasterBusinessTrade.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstBusinessTrades =
                                [
                                    ..crmMstBusinessTrades.AsQueryable()
                                        .Where(x => param.matchValue != null && x.BusinessTrade != null && Regex.IsMatch(x.BusinessTrade,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstBusinessTrades =
                                [
                                    ..crmMstBusinessTrades.AsQueryable().Where(x =>
                                        x.BusinessTrade != null && param.matchValue != null && x.MasterBusinessTrade != null &&
                                        x.BusinessTrade.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstBusinessTrades.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
