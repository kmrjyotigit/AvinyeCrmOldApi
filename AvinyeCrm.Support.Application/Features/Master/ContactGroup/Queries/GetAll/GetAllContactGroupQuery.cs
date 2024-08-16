using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactGroup;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.ContactGroup.Queries.GetAll;

 public class AllContactGroupQuery : IRequest<PaginatedList<CrmMstContactGroupDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllContactGroupQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllContactGroupQuery, PaginatedList<CrmMstContactGroupDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstContactGroupDto>> Handle(AllContactGroupQuery request, CancellationToken cancellationToken)
            {

                 var crmMstContactGroups= new List<CrmMstContactGroupDto>();
                CrmMstContactGroupUtility crmMstContactGroupUtility = new CrmMstContactGroupUtility();
                if (!cache.TryGetValue("crmMstContactGroup", out IQueryable<CrmMstContactGroupDto>? crmMstContactGroup))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstContactGroup = applicationDbContext.CrmMstContactGroup.AsQueryable().Select(x =>
                        new CrmMstContactGroupDto
                        {
                            ContactGroupId = x.ContactGroupId,
                            ContactGroup = x.ContactGroup,
                            MasterContactGroupId = x.MasterContactGroupId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstContactType", crmMstContactGroup, cacheEntryOption);
                }
                if (crmMstContactGroup != null)
                    foreach (var contactGroupCollection in crmMstContactGroup)
                    {
                        CrmMstContactGroupDto crmMstContactGroupDto = new CrmMstContactGroupDto();
                        crmMstContactGroupDto.ContactGroupId = contactGroupCollection.ContactGroupId;
                        crmMstContactGroupDto.ContactGroup = contactGroupCollection.ContactGroup;
                        crmMstContactGroupDto.MasterContactGroupId = contactGroupCollection.MasterContactGroupId;
                        crmMstContactGroupDto.IsActive = contactGroupCollection.IsActive ;
                        if (!string.IsNullOrEmpty(contactGroupCollection.MasterContactGroupId))
                        {
                            crmMstContactGroupDto.MasterContactGroup =
                                crmMstContactGroupUtility.GetContactGroupName(contactGroupCollection.MasterContactGroupId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstContactGroupDto.MasterContactGroup = "Primary";
                        }

                        crmMstContactGroups.Add(crmMstContactGroupDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstContactGroups =
                                [
                                    ..crmMstContactGroups.AsQueryable().Where(x =>
                                        x.MasterContactGroup != null && param.matchValue != null && x.ContactGroup != null && (x.ContactGroup.Contains(param.matchValue) ||
                                            x.MasterContactGroup.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstContactGroups =
                                [
                                    ..crmMstContactGroups.AsQueryable()
                                        .Where(x => param.matchValue != null && x.ContactGroup != null && Regex.IsMatch(x.ContactGroup,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstContactGroups =
                                [
                                    ..crmMstContactGroups.AsQueryable().Where(x =>
                                        x.ContactGroup != null && param.matchValue != null && x.MasterContactGroup != null &&
                                        x.ContactGroup.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstContactGroups.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
