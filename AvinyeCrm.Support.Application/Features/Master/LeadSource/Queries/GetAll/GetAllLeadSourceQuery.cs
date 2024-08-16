using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LeadSource;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.LeadSource.Queries.GetAll;

 public class AllLeadSourceQuery : IRequest<PaginatedList<CrmMstLeadSourceDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllLeadSourceQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllLeadSourceQuery, PaginatedList<CrmMstLeadSourceDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstLeadSourceDto>> Handle(AllLeadSourceQuery request, CancellationToken cancellationToken)
            {
                 var crmMstLeadSources= new List<CrmMstLeadSourceDto>();
                CrmMstLeadSourceUtility crmMstLeadSourceUtility = new CrmMstLeadSourceUtility();
                if (!cache.TryGetValue("crmMstLeadSource", out IQueryable<CrmMstLeadSourceDto>? crmMstLeadSource))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstLeadSource = applicationDbContext.CrmMstLeadSource.AsQueryable().Select(x =>
                        new CrmMstLeadSourceDto
                        {
                            LeadSourceId = x.LeadSourceId,
                            LeadSource = x.LeadSource,
                            MasterLeadSourceId = x.MasterLeadSourceId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstLeadSource", crmMstLeadSource, cacheEntryOption);
                }
                if (crmMstLeadSource != null)
                    foreach (var leadSourceCollection in crmMstLeadSource)
                    {
                        CrmMstLeadSourceDto crmMstLeadSourceDto = new CrmMstLeadSourceDto();
                        crmMstLeadSourceDto.LeadSourceId = leadSourceCollection.LeadSourceId;
                        crmMstLeadSourceDto.LeadSource = leadSourceCollection.LeadSource;
                        crmMstLeadSourceDto.MasterLeadSourceId = leadSourceCollection.MasterLeadSourceId;
                        crmMstLeadSourceDto.IsActive = leadSourceCollection.IsActive ;
                        if (!string.IsNullOrEmpty(leadSourceCollection.MasterLeadSourceId))
                        {
                            crmMstLeadSourceDto.MasterLeadSource =
                                crmMstLeadSourceUtility.GetLeadSourceName(leadSourceCollection.MasterLeadSourceId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstLeadSourceDto.MasterLeadSource = "Primary";
                        }

                        crmMstLeadSources.Add(crmMstLeadSourceDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstLeadSources =
                                [
                                    ..crmMstLeadSources.AsQueryable().Where(x =>
                                        x.MasterLeadSource != null && param.matchValue != null && x.LeadSource != null && (x.LeadSource.Contains(param.matchValue) ||
                                            x.MasterLeadSource.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstLeadSources =
                                [
                                    ..crmMstLeadSources.AsQueryable()
                                        .Where(x => param.matchValue != null && x.LeadSource != null && Regex.IsMatch(x.LeadSource,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstLeadSources =
                                [
                                    ..crmMstLeadSources.AsQueryable().Where(x =>
                                        x.LeadSource != null && param.matchValue != null && x.MasterLeadSource != null &&
                                        x.LeadSource.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstLeadSources.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
