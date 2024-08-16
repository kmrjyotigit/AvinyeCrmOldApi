using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LeadType;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.LeadType.Queries.GetAll;

 public class AllLeadTypeQuery : IRequest<PaginatedList<CrmMstLeadTypeDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllLeadTypeQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllLeadTypeQuery, PaginatedList<CrmMstLeadTypeDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstLeadTypeDto>> Handle(AllLeadTypeQuery request, CancellationToken cancellationToken)
            {
                var crmMstLeadTypes= new List<CrmMstLeadTypeDto>();
                CrmMstLeadTypeUtility crmMstLeadTypeUtility = new CrmMstLeadTypeUtility();
                if (!cache.TryGetValue("crmMstLeadType", out IQueryable<CrmMstLeadTypeDto>? crmMstLeadType))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstLeadType = applicationDbContext.CrmMstLeadType.AsQueryable().Select(x =>
                        new CrmMstLeadTypeDto
                        {
                            LeadTypeId = x.LeadTypeId,
                            LeadType = x.LeadType,
                            MasterLeadTypeId = x.MasterLeadTypeId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstLeadType", crmMstLeadType, cacheEntryOption);
                }
                if (crmMstLeadType != null)
                    foreach (var leadTypeCollection in crmMstLeadType)
                    {
                        CrmMstLeadTypeDto crmMstLeadTypeDto = new CrmMstLeadTypeDto();
                        crmMstLeadTypeDto.LeadTypeId = leadTypeCollection.LeadTypeId;
                        crmMstLeadTypeDto.LeadType = leadTypeCollection.LeadType;
                        crmMstLeadTypeDto.MasterLeadTypeId = leadTypeCollection.MasterLeadTypeId;
                        crmMstLeadTypeDto.IsActive = leadTypeCollection.IsActive ;
                        if (!string.IsNullOrEmpty(leadTypeCollection.MasterLeadTypeId))
                        {
                            crmMstLeadTypeDto.MasterLeadType =
                                crmMstLeadTypeUtility.GetLeadTypeName(leadTypeCollection.MasterLeadTypeId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstLeadTypeDto.MasterLeadType = "Primary";
                        }

                        crmMstLeadTypes.Add(crmMstLeadTypeDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstLeadTypes =
                                [
                                    ..crmMstLeadTypes.AsQueryable().Where(x =>
                                        x.MasterLeadType != null && param.matchValue != null && x.LeadType != null && (x.LeadType.Contains(param.matchValue) ||
                                            x.MasterLeadType.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstLeadTypes =
                                [
                                    ..crmMstLeadTypes.AsQueryable()
                                        .Where(x => param.matchValue != null && x.LeadType != null && Regex.IsMatch(x.LeadType,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstLeadTypes =
                                [
                                    ..crmMstLeadTypes.AsQueryable().Where(x =>
                                        x.LeadType != null && param.matchValue != null && x.MasterLeadType != null &&
                                        x.LeadType.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstLeadTypes.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
