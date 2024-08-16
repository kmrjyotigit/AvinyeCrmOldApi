using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Crm.Application.Shared.Models;
using AvinyeCrm.Support.Application.Features.Utility.Queries.CommunicationType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Dto.Contact;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.communication.Queries.GetAll;

 public class AllContactCommunicationQuery : IRequest<PaginatedList<CrmContactCommunicationInfoDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        internal class AllContactCommunicationQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllContactCommunicationQuery, PaginatedList<CrmContactCommunicationInfoDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmContactCommunicationInfoDto>> Handle(AllContactCommunicationQuery request, CancellationToken cancellationToken)
            {
                 var crmContactCommunicationInfoDetail= new List<CrmContactCommunicationInfoDto>();
                CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                CrmCommunicationTypeUtility crmCommunicationTypeUtility = new CrmCommunicationTypeUtility();
                if (!cache.TryGetValue("crmContactCommunicationInfo", out IQueryable<CrmContactCommunicationInfoDto>? crmContactCommunicationInfo))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    crmContactCommunicationInfo = applicationDbContext.CrmMstContactBook.AsQueryable().Select(x =>
                        new CrmContactCommunicationInfoDto
                        {
                            ContactBookId = x.ContactBookId,
                            CommunicationDetail = x.CommunicationDetail,
                            CommunicationType = x.CommunicationType,
                            IsCallAllow = x.IsCallAllow,
                            IsMessageAllow = x.IsMessageAllow,
                            IsWhatsappAllow = x.IsWhatsappAllow,
                            TimeSlot = x.TimeSlot,
                            OrganizationName = x.OrganizationId,

                        }).Where(_ => true);
                    ;
                    _cache.Set("crmContactCommunicationInfo", crmContactCommunicationInfo, cacheEntryOption);
                }
                if (crmContactCommunicationInfo != null)
                    foreach (var communicationCollection in crmContactCommunicationInfo)
                    {
                        CrmContactCommunicationInfoDto crmContactCommunicationInfoDto = new CrmContactCommunicationInfoDto
                            {
                                ContactBookId = communicationCollection.ContactBookId,
                                CommunicationDetail = communicationCollection.CommunicationDetail,
                                CommunicationType =crmCommunicationTypeUtility.CommunicationType(communicationCollection.CommunicationType,applicationDbContext),
                                IsCallAllow = communicationCollection.IsCallAllow,
                                IsMessageAllow = communicationCollection.IsMessageAllow,
                                IsWhatsappAllow = communicationCollection.IsWhatsappAllow,
                                TimeSlot = communicationCollection.TimeSlot,
                                OrganizationName = crmMstOrganizationUtility.GetOrganizationName(communicationCollection.OrganizationName,applicationDbContext)
                            };


                        crmContactCommunicationInfoDetail.Add(crmContactCommunicationInfoDto);
                    }

                if (request.SearchColoum != null)
                {

                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    if (searchParam != null)
                        foreach (var param in searchParam)
                        {
                            if (param.matchColoum?.ToLower() == "Global".ToLower())
                            {
                                crmContactCommunicationInfoDetail =
                                [
                                    ..crmContactCommunicationInfoDetail.AsQueryable().Where(x =>
                                        x.CommunicationType != null && param.matchValue != null && x.CommunicationDetail != null && (x.CommunicationDetail.Contains(param.matchValue) ||
                                            x.CommunicationType.Contains(param.matchValue)))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "profession".ToLower())
                            {
                                crmContactCommunicationInfoDetail =
                                [
                                    ..crmContactCommunicationInfoDetail.AsQueryable()
                                        .Where(x => param.matchValue != null && x.CommunicationType != null && Regex.IsMatch(x.CommunicationType,param.matchValue,RegexOptions.IgnoreCase))
                                ];
                            }
                            else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                            {
                                crmContactCommunicationInfoDetail =
                                [
                                    ..crmContactCommunicationInfoDetail.AsQueryable().Where(x =>
                                        x.CommunicationDetail != null && param.matchValue != null && x.CommunicationDetail != null &&
                                        x.CommunicationDetail.Contains(param.matchValue))
                                ];
                            }
                        }
                }
                var result =await crmContactCommunicationInfoDetail.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
