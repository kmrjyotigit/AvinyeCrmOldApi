using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.ContactBook.Queries.AutoComplete
{
    public class AutoCompleteContactBookQuery : IRequest<List<CrmMstContactBookAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteContactBookQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,IMemoryCache cache)
            : IRequestHandler<AutoCompleteContactBookQuery, List<CrmMstContactBookAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public Task<List<CrmMstContactBookAutoCompDto>> Handle(AutoCompleteContactBookQuery request, CancellationToken cancellationToken)
            {
                if (!cache.TryGetValue("contactBookAutoComp", out List<CrmMstContactBookAutoCompDto>? contactBooksAutoComp))
                {
                    var cacheEntryOption = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTime.Now.AddSeconds(30),
                        SlidingExpiration = TimeSpan.FromSeconds(30),
                        Size = 1024
                    };
                    contactBooksAutoComp = applicationDbContext.CrmMstContactBook.AsQueryable().AsNoTracking().Select(x => new CrmMstContactBookAutoCompDto
                    {
                        ContactBookId = x.ContactBookId,
                        ContactNo = x.CommunicationDetail,
                        ContactPersonName = x.ContactPersonName,
                        ContactPersonId = x.ContactPersonId,
                        OrganizationId = x.OrganizationId,
                        OrganizationName = x.OrganizationName
                    }).Where(_=>true).ToList();
                }
                if (request.SearchParam != null)
                {
                    if (contactBooksAutoComp != null)
                        contactBooksAutoComp = contactBooksAutoComp.AsQueryable()
                            .Where(x => x.ContactNo != null && x.ContactNo.Contains(request.SearchParam)).Take(10).ToList();
                }
                // var result = contactGroup.AsQueryable().Select(x => new CrmMstContactBookAutoCompDto
                // {
                //     contactBookId = x.contactBookId,
                //     contactNo = x.contactNo,
                //     contactPersonName = x.contactPersonName,
                //     contactPersonGlobalId = x.contactPersonGlobalId,
                //     organizationGlobalId = x.organizationGlobalId,
                //     organizationName = x.organizationName
                // });
                return Task.FromResult(contactBooksAutoComp);

            }
        }
    }
}
