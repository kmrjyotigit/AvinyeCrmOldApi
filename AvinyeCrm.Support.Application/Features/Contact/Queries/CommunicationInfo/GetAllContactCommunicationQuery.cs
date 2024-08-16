using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.CommunicationType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.CommunicationInfo;

 public class AllContactCommunicationQuery : IRequest<PaginatedList<CrmContactCommunicationDto>>
    {
        public string?FilterReference { get; set; }
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        internal class AllContactCommunicationQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllContactCommunicationQuery, PaginatedList<CrmContactCommunicationDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmContactCommunicationDto>> Handle(AllContactCommunicationQuery request, CancellationToken cancellationToken)
            {
                 var crmMstCommunications= new List<CrmContactCommunicationDto>();
                CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                CrmCommunicationTypeUtility crmCommunicationTypeUtility = new CrmCommunicationTypeUtility();
                if (!cache.TryGetValue("crmContactCommunication", out IQueryable<CrmContactCommunicationDto>? crmContactCommunication))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };

                    crmContactCommunication = applicationDbContext.CrmMstContactBook.AsQueryable().Where(x=>x.ContactPersonId==request.FilterReference).Select(x =>
                        new CrmContactCommunicationDto
                        {
                            ContactBookId = x.ContactBookId,
                            CommunicationDetail = x.CommunicationDetail,
                            CommunicationType = x.CommunicationType,
                            IsCallAllow = x.IsCallAllow,
                            IsMessageAllow = x.IsMessageAllow,
                            IsWhatsappAllow = x.IsWhatsappAllow,
                            TimeSlot = x.TimeSlot,
                            OrganizationName = x.OrganizationId,
                        });
                        // }).Where(x=>x.ContactPersonId==request.FilterReference);
                    ;
                    _cache.Set("crmContactCommunication", crmContactCommunication, cacheEntryOption);
                }
                if (crmContactCommunication != null)
                    foreach (var communicationCollection in crmContactCommunication)
                    {
                        CrmContactCommunicationDto crmMstCommunicationDto = new CrmContactCommunicationDto
                            {
                                ContactBookId = communicationCollection.ContactBookId,
                                CommunicationDetail = communicationCollection.CommunicationDetail,
                                // CommunicationType =crmCommunicationTypeUtility.CommunicationType(communicationCollection.CommunicationType,applicationDbContext),
                                IsCallAllow = communicationCollection.IsCallAllow,
                                IsMessageAllow = communicationCollection.IsMessageAllow,
                                IsWhatsappAllow = communicationCollection.IsWhatsappAllow,
                                TimeSlot = communicationCollection.TimeSlot,
                                // OrganizationName = crmMstOrganizationUtility.GetOrganizationName(communicationCollection.OrganizationName,applicationDbContext)
                            };
                        crmMstCommunications.Add(crmMstCommunicationDto);
                    }

                // if (request.SearchColoum != null)
                // {
                //     var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                //     if (searchParam != null)
                //         foreach (var param in searchParam)
                //         {
                //             if (param.matchColoum?.ToLower() == "Global".ToLower())
                //             {
                //                 crmMstCommunications =
                //                 [
                //                     ..crmMstCommunications.AsQueryable().Where(x =>
                //                         x.CommunicationType != null && param.matchValue != null && x.CommunicationDetail != null && (x.CommunicationDetail.Contains(param.matchValue) ||
                //                             x.CommunicationType.Contains(param.matchValue)))
                //                 ];
                //             }
                //             else if (param.matchColoum?.ToLower() == "profession".ToLower())
                //             {
                //                 crmMstCommunications =
                //                 [
                //                     ..crmMstCommunications.AsQueryable()
                //                         .Where(x => param.matchValue != null && x.CommunicationType != null && Regex.IsMatch(x.CommunicationType,param.matchValue,RegexOptions.IgnoreCase))
                //                 ];
                //             }
                //             else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                //             {
                //                 crmMstCommunications =
                //                 [
                //                     ..crmMstCommunications.AsQueryable().Where(x =>
                //                         x.CommunicationDetail != null && param.matchValue != null && x.CommunicationDetail != null &&
                //                         x.CommunicationDetail.Contains(param.matchValue))
                //                 ];
                //             }
                //         }
                // }
                var result =await crmMstCommunications.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                 return  result;

            }
        }
    }
