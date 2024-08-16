using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.BusinessType;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Queries.GetAll;

 public class AllBusinessTypeQuery : IRequest<PaginatedList<CrmMstBusinessTypeDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllBusinessTypeQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllBusinessTypeQuery, PaginatedList<CrmMstBusinessTypeDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstBusinessTypeDto>> Handle(AllBusinessTypeQuery request, CancellationToken cancellationToken)
            {
                var CrmMstBusinessTypee= new List<CrmMstBusinessTypeDto>();
                CrmMstBusinessTypeUtility crmMstBusinessTypeUtility = new CrmMstBusinessTypeUtility();
                if (!cache.TryGetValue("crmMstBusinessType", out IQueryable<CrmMstBusinessTypeDto>? crmMstBusinessType))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstBusinessType = applicationDbContext.CrmMstBusinessType.AsQueryable().Select(x =>
                        new CrmMstBusinessTypeDto
                        {
                            BusinessTypeId = x.BusinessTypeId,
                            BusinessType = x.BusinessType,
                            MasterBusinessTypeId = x.MasterBusinessTypeId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstBusinessType", crmMstBusinessType, cacheEntryOption);
                }
                if (crmMstBusinessType != null)
                    foreach (var businessTypeCollection in crmMstBusinessType)
                    {
                        CrmMstBusinessTypeDto crmMstBusinessTypeDto = new CrmMstBusinessTypeDto();
                        crmMstBusinessTypeDto.BusinessTypeId = businessTypeCollection.BusinessTypeId;
                        crmMstBusinessTypeDto.BusinessType = businessTypeCollection.BusinessType;
                        crmMstBusinessTypeDto.MasterBusinessTypeId = businessTypeCollection.MasterBusinessTypeId;
                        crmMstBusinessTypeDto.IsActive = businessTypeCollection.IsActive ;
                        if (!string.IsNullOrEmpty(businessTypeCollection.MasterBusinessTypeId))
                        {
                            crmMstBusinessTypeDto.MasterBusinessType =
                                crmMstBusinessTypeUtility.GetBusinessTypeName(
                                    businessTypeCollection.MasterBusinessTypeId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstBusinessTypeDto.MasterBusinessType = "Primary";
                        }

                        CrmMstBusinessTypee.Add(crmMstBusinessTypeDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                CrmMstBusinessTypee =
                                [
                                    ..CrmMstBusinessTypee.AsQueryable().Where(x =>
                                        x.MasterBusinessType != null && param.matchValue != null && x.BusinessType != null && (x.BusinessType.Contains(param.matchValue) ||
                                            x.MasterBusinessType.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                CrmMstBusinessTypee =
                                [
                                    ..CrmMstBusinessTypee.AsQueryable()
                                        .Where(x => param.matchValue != null && x.BusinessType != null && Regex.IsMatch(x.BusinessType,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                CrmMstBusinessTypee =
                                [
                                    ..CrmMstBusinessTypee.AsQueryable().Where(x =>
                                        x.BusinessType != null && param.matchValue != null && x.MasterBusinessType != null &&
                                        x.BusinessType.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await CrmMstBusinessTypee.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
