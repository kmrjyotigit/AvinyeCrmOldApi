using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Profession;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Master.Profession.Queries.GetAll;

 public class AllProfessionQuery : IRequest<PaginatedList<CrmMstProfessionDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllProfessionQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllProfessionQuery, PaginatedList<CrmMstProfessionDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmMstProfessionDto>> Handle(AllProfessionQuery request, CancellationToken cancellationToken)
            {
                var crmMstProfessions= new List<CrmMstProfessionDto>();
                CrmMstProfessionUtility crmMstProfessionUtility = new CrmMstProfessionUtility();
                if (!cache.TryGetValue("crmMstProfession", out IQueryable<CrmMstProfessionDto>? crmMstProfession))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmMstProfession = applicationDbContext.CrmMstProfession.AsQueryable().Select(x =>
                        new CrmMstProfessionDto
                        {
                            ProfessionId = x.ProfessionId,
                            Profession = x.Profession,
                            MasterProfessionId = x.MasterProfessionId,
                            IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                        }).Where(_ => true);
                    ;
                    _cache.Set("contactBook", crmMstProfession, cacheEntryOption);
                }
                if (crmMstProfession != null)
                    foreach (var professionCollection in crmMstProfession)
                    {
                        CrmMstProfessionDto crmMstProfessionDto = new CrmMstProfessionDto();
                        crmMstProfessionDto.ProfessionId = professionCollection.ProfessionId;
                        crmMstProfessionDto.Profession = professionCollection.Profession;
                        crmMstProfessionDto.MasterProfessionId = professionCollection.MasterProfessionId;
                        crmMstProfessionDto.IsActive = professionCollection.IsActive ;
                        if (!string.IsNullOrEmpty(professionCollection.MasterProfessionId))
                        {
                            crmMstProfessionDto.MasterProfession =
                                crmMstProfessionUtility.GetProfessionName(professionCollection.MasterProfessionId,
                                    applicationDbContext);
                        }
                        else
                        {
                            crmMstProfessionDto.MasterProfession = "Primary";
                        }

                        crmMstProfessions.Add(crmMstProfessionDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmMstProfessions =
                                [
                                    ..crmMstProfessions.AsQueryable().Where(x =>
                                        x.MasterProfession != null && param.matchValue != null && x.Profession != null && (x.Profession.Contains(param.matchValue) ||
                                            x.MasterProfession.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmMstProfessions =
                                [
                                    ..crmMstProfessions.AsQueryable()
                                        .Where(x => param.matchValue != null && x.Profession != null && Regex.IsMatch(x.Profession,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmMstProfessions =
                                [
                                    ..crmMstProfessions.AsQueryable().Where(x =>
                                        x.Profession != null && param.matchValue != null && x.MasterProfession != null &&
                                        x.Profession.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmMstProfessions.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;
            }
        }
    }
