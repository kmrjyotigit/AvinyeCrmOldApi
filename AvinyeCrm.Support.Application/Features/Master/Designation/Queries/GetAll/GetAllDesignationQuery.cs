using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Queries.GetAll;

 public class AllDesignationQuery : IRequest<PaginatedList<CrmMstDesignationDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllDesignationQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllDesignationQuery, PaginatedList<CrmMstDesignationDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstDesignationDto>> Handle(AllDesignationQuery request, CancellationToken cancellationToken)
            {
                var crmMstDesignations= new List<CrmMstDesignationDto>();
                CrmMstDesignationUtility crmMstDesignationUtility = new CrmMstDesignationUtility();
                if (!cache.TryGetValue("crmMstDesignation", out IMongoQueryable<CrmMstDesignationDto>? crmMstDesignation))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstDesignation = applicationDbContext.CrmMstDesignation.AsQueryable().Select(x =>
                        new CrmMstDesignationDto()
                        {
                            DesignationId = x.DesignationId,
                            Designation = x.Designation,
                            MasterDesignationId = x.MasterDesignationId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstDesignation", crmMstDesignation, cacheEntryOption);
                }
                if (crmMstDesignation != null)
                    foreach (var designationCollection in crmMstDesignation)
                    {
                        CrmMstDesignationDto crmMstDesignationDto = new CrmMstDesignationDto();
                        crmMstDesignationDto.DesignationId = designationCollection.DesignationId;
                        crmMstDesignationDto.Designation = designationCollection.Designation;
                        crmMstDesignationDto.MasterDesignationId = designationCollection.MasterDesignationId;
                        crmMstDesignationDto.IsActive = designationCollection.IsActive ;
                        if (!string.IsNullOrEmpty(designationCollection.MasterDesignationId))
                        {
                            crmMstDesignationDto.MasterDesignation =
                                crmMstDesignationUtility.GetDesignationName(designationCollection.MasterDesignationId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstDesignationDto.MasterDesignation = "Primary";
                        }

                        crmMstDesignations.Add(crmMstDesignationDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstDesignations =
                                [
                                    ..crmMstDesignations.AsQueryable().Where(x =>
                                        x.MasterDesignation != null && param.matchValue != null && x.Designation != null && (x.Designation.Contains(param.matchValue) ||
                                            x.MasterDesignation.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstDesignations =
                                [
                                    ..crmMstDesignations.AsQueryable()
                                        .Where(x => param.matchValue != null && x.Designation != null && Regex.IsMatch(x.Designation,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstDesignations =
                                [
                                    ..crmMstDesignations.AsQueryable().Where(x =>
                                        x.Designation != null && param.matchValue != null && x.MasterDesignation != null &&
                                        x.Designation.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstDesignations.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
