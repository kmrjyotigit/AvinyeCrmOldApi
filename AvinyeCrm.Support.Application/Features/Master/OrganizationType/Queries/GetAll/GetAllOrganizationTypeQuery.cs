using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationType;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationType.Queries.GetAll;

 public class AllOrganizationTypeQuery : IRequest<PaginatedList<CrmMstOrganizationTypeDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllOrganizationTypeQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllOrganizationTypeQuery, PaginatedList<CrmMstOrganizationTypeDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstOrganizationTypeDto>> Handle(AllOrganizationTypeQuery request, CancellationToken cancellationToken)
            {
               
                var crmMstOrganizationTypes= new List<CrmMstOrganizationTypeDto>();
                CrmMstOrganizationTypeUtility crmMstOrganizationTypeUtility = new CrmMstOrganizationTypeUtility();
                if (!cache.TryGetValue("CrmMstOrganizationType", out IQueryable<CrmMstOrganizationTypeDto>? crmMstOrganizationType))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstOrganizationType = applicationDbContext.CrmMstOrganizationType.AsQueryable().Select(x =>
                        new CrmMstOrganizationTypeDto
                        {
                            OrganizationTypeId = x.organizationTypeId,
                            OrganizationType = x.OrganizationType,
                            MasterOrganizationTypeId = x.MasterOrganizationTypeId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("CrmMstOrganizationType", crmMstOrganizationType, cacheEntryOption);
                }
                if (crmMstOrganizationType != null)
                    foreach (var organizationTypeCollection in crmMstOrganizationType)
                    {
                        CrmMstOrganizationTypeDto crmMstOrganizationTypeDto = new CrmMstOrganizationTypeDto();
                        crmMstOrganizationTypeDto.OrganizationTypeId = organizationTypeCollection.OrganizationTypeId;
                        crmMstOrganizationTypeDto.OrganizationType = organizationTypeCollection.OrganizationType;
                        crmMstOrganizationTypeDto.MasterOrganizationTypeId = organizationTypeCollection.MasterOrganizationTypeId;
                        crmMstOrganizationTypeDto.IsActive = organizationTypeCollection.IsActive ;
                        if (!string.IsNullOrEmpty(organizationTypeCollection.MasterOrganizationTypeId))
                        {
                            crmMstOrganizationTypeDto.MasterOrganizationType =
                                crmMstOrganizationTypeUtility.GetOrganizationTypeName(
                                    organizationTypeCollection.MasterOrganizationTypeId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstOrganizationTypeDto.MasterOrganizationType = "Primary";
                        }

                        crmMstOrganizationTypes.Add(crmMstOrganizationTypeDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstOrganizationTypes =
                                [
                                    ..crmMstOrganizationTypes.AsQueryable().Where(x =>
                                        x.MasterOrganizationType != null && param.matchValue != null && x.OrganizationType != null && (x.OrganizationType.Contains(param.matchValue) ||
                                            x.MasterOrganizationType.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstOrganizationTypes =
                                [
                                    ..crmMstOrganizationTypes.AsQueryable()
                                        .Where(x => param.matchValue != null && x.OrganizationType != null && Regex.IsMatch(x.OrganizationType,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstOrganizationTypes =
                                [
                                    ..crmMstOrganizationTypes.AsQueryable().Where(x =>
                                        x.OrganizationType != null && param.matchValue != null && x.MasterOrganizationType != null &&
                                        x.OrganizationType.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstOrganizationTypes.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
