using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationCategory;
using AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationGroup;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Queries.GetAll;

 public class AllOrganizationGroupQuery : IRequest<PaginatedList<CrmMstOrganizationGroupDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllOrganizationCategoryQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllOrganizationGroupQuery, PaginatedList<CrmMstOrganizationGroupDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstOrganizationGroupDto>> Handle(AllOrganizationGroupQuery request, CancellationToken cancellationToken)
            {
               
                var crmMstOrganizationGroups= new List<CrmMstOrganizationGroupDto>();
                CrmMstOrganizationGroupUtility crmMstOrganizationGroupUtility = new CrmMstOrganizationGroupUtility();
                if (!cache.TryGetValue("CrmMstOrganizationGroup", out IQueryable<CrmMstOrganizationGroupDto>? crmMstOrganizationGroup))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstOrganizationGroup = applicationDbContext.CrmMstOrganizationGroup.AsQueryable().Select(x =>
                        new CrmMstOrganizationGroupDto
                        {
                            OrganizationGroupId = x.OrganizationGroupId,
                            OrganizationGroup = x.OrganizationGroup,
                            MasterOrganizationGroupId = x.MasterOrganizationGroupId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("CrmMstOrganizationGroup", crmMstOrganizationGroup, cacheEntryOption);
                }
                if (crmMstOrganizationGroup != null)
                    foreach (var organizationGroupCollection in crmMstOrganizationGroup)
                    {
                        CrmMstOrganizationGroupDto crmMstOrganizationGroupDto = new CrmMstOrganizationGroupDto();
                        crmMstOrganizationGroupDto.OrganizationGroupId = organizationGroupCollection.OrganizationGroupId;
                        crmMstOrganizationGroupDto.OrganizationGroup = organizationGroupCollection.OrganizationGroup;
                        crmMstOrganizationGroupDto.MasterOrganizationGroupId = organizationGroupCollection.MasterOrganizationGroupId;
                        crmMstOrganizationGroupDto.IsActive = organizationGroupCollection.IsActive ;
                        if (!string.IsNullOrEmpty(organizationGroupCollection.MasterOrganizationGroupId))
                        {
                            crmMstOrganizationGroupDto.MasterOrganizationGroup =
                                crmMstOrganizationGroupUtility.GetOrganizationGroup(
                                    organizationGroupCollection.MasterOrganizationGroupId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstOrganizationGroupDto.MasterOrganizationGroup = "Primary";
                        }

                        crmMstOrganizationGroups.Add(crmMstOrganizationGroupDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstOrganizationGroups =
                                [
                                    ..crmMstOrganizationGroups.AsQueryable().Where(x =>
                                        x.MasterOrganizationGroup != null && param.matchValue != null && x.OrganizationGroup != null && (x.OrganizationGroup.Contains(param.matchValue) ||
                                            x.MasterOrganizationGroup.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstOrganizationGroups =
                                [
                                    ..crmMstOrganizationGroups.AsQueryable()
                                        .Where(x => param.matchValue != null && x.OrganizationGroup != null && Regex.IsMatch(x.OrganizationGroup,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstOrganizationGroups =
                                [
                                    ..crmMstOrganizationGroups.AsQueryable().Where(x =>
                                        x.OrganizationGroup != null && param.matchValue != null && x.MasterOrganizationGroup != null &&
                                        x.OrganizationGroup.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstOrganizationGroups.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
