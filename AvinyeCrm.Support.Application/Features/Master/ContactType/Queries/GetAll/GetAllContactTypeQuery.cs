using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactType;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.ContactType.Queries.GetAll;

 public class AllContactTypeQuery : IRequest<PaginatedList<CrmMstContactTypeDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllContactTypeQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllContactTypeQuery, PaginatedList<CrmMstContactTypeDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstContactTypeDto>> Handle(AllContactTypeQuery request, CancellationToken cancellationToken)
            {
                var crmMstContactTypes= new List<CrmMstContactTypeDto>();
                CrmMstContactTypeUtility crmMstContactTypeUtility = new CrmMstContactTypeUtility();
                if (!cache.TryGetValue("crmMstContactType", out IQueryable<CrmMstContactTypeDto>? crmMstContactType))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstContactType = applicationDbContext.CrmMstContactType.AsQueryable().Select(x =>
                        new CrmMstContactTypeDto
                        {
                            ContactTypeId = x.ContactTypeId,
                            ContactType = x.ContactType,
                            MasterContactTypeId = x.MasterContactTypeId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstContactType", crmMstContactType, cacheEntryOption);
                }
                if (crmMstContactType != null)
                    foreach (var contactTypeCollection in crmMstContactType)
                    {
                        CrmMstContactTypeDto crmMstContactTypeDto = new CrmMstContactTypeDto();
                        crmMstContactTypeDto.ContactTypeId = contactTypeCollection.ContactTypeId;
                        crmMstContactTypeDto.ContactType = contactTypeCollection.ContactType;
                        crmMstContactTypeDto.MasterContactTypeId = contactTypeCollection.MasterContactTypeId;
                        crmMstContactTypeDto.IsActive = contactTypeCollection.IsActive ;
                        if (!string.IsNullOrEmpty(contactTypeCollection.MasterContactTypeId))
                        {
                            crmMstContactTypeDto.MasterContactType =
                                crmMstContactTypeUtility.GetContactTypeName(contactTypeCollection.MasterContactTypeId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstContactTypeDto.MasterContactType = "Primary";
                        }

                        crmMstContactTypes.Add(crmMstContactTypeDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstContactTypes =
                                [
                                    ..crmMstContactTypes.AsQueryable().Where(x =>
                                        x.MasterContactType != null && param.matchValue != null && x.ContactType != null && (x.ContactType.Contains(param.matchValue) ||
                                            x.MasterContactType.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstContactTypes =
                                [
                                    ..crmMstContactTypes.AsQueryable()
                                        .Where(x => param.matchValue != null && x.ContactType != null && Regex.IsMatch(x.ContactType,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstContactTypes =
                                [
                                    ..crmMstContactTypes.AsQueryable().Where(x =>
                                        x.ContactType != null && param.matchValue != null && x.MasterContactType != null &&
                                        x.ContactType.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstContactTypes.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
