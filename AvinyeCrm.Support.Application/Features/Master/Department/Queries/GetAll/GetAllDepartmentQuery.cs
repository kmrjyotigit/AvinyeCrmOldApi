using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Department;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.Department.Queries.GetAll;

 public class AllDepartmentQuery : IRequest<PaginatedList<CrmMstDepartmentDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllDepartmentQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllDepartmentQuery, PaginatedList<CrmMstDepartmentDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstDepartmentDto>> Handle(AllDepartmentQuery request, CancellationToken cancellationToken)
            {
                var crmMstDepartments= new List<CrmMstDepartmentDto>();
                CrmMstDepartmentUtility crmMstDepartmentUtility = new CrmMstDepartmentUtility();
                if (!cache.TryGetValue("crmMstDepartment", out IQueryable<CrmMstDepartmentDto>? crmMstDepartment))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstDepartment = applicationDbContext.CrmMstDepartment.AsQueryable().Select(x =>
                        new CrmMstDepartmentDto
                        {
                            DepartmentId = x.DepartmentId,
                            Department = x.Department,
                            MasterDepartmentId = x.MasterDepartmentId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("crmMstDepartment", crmMstDepartment, cacheEntryOption);
                }
                if (crmMstDepartment != null)
                    foreach (var departmentCollection in crmMstDepartment)
                    {
                        CrmMstDepartmentDto crmMstDepartmentDto = new CrmMstDepartmentDto();
                        crmMstDepartmentDto.DepartmentId = departmentCollection.DepartmentId;
                        crmMstDepartmentDto.Department = departmentCollection.Department;
                        crmMstDepartmentDto.MasterDepartmentId = departmentCollection.MasterDepartmentId;
                        crmMstDepartmentDto.IsActive = departmentCollection.IsActive ;
                        if (!string.IsNullOrEmpty(departmentCollection.MasterDepartmentId))
                        {
                            crmMstDepartmentDto.MasterDepartment =
                                crmMstDepartmentUtility.GetDepartmentName(departmentCollection.MasterDepartmentId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstDepartmentDto.MasterDepartment = "Primary";
                        }

                        crmMstDepartments.Add(crmMstDepartmentDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstDepartments =
                                [
                                    ..crmMstDepartments.AsQueryable().Where(x =>
                                        x.MasterDepartment != null && param.matchValue != null && x.Department != null && (x.Department.Contains(param.matchValue) ||
                                            x.MasterDepartment.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstDepartments =
                                [
                                    ..crmMstDepartments.AsQueryable()
                                        .Where(x => param.matchValue != null && x.Department != null && Regex.IsMatch(x.Department,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstDepartments =
                                [
                                    ..crmMstDepartments.AsQueryable().Where(x =>
                                        x.Department != null && param.matchValue != null && x.MasterDepartment != null &&
                                        x.Department.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstDepartments.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
