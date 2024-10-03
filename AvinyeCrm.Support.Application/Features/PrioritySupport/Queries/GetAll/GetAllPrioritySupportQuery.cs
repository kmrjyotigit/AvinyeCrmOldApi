using System.Text.RegularExpressions;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.BusinessTrade;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Queries.GetAll;

 public class AllPrioritySupportQuery : IRequest<PaginatedList<CrmSupportPriorityDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        internal class AllPrioritySupportQueryHandler(ICrMDbContext applicationDbContext,IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllPrioritySupportQuery, PaginatedList<CrmSupportPriorityDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<PaginatedList<CrmSupportPriorityDto>> Handle(AllPrioritySupportQuery request, CancellationToken cancellationToken)
            {
                // var query = applicationDbContext.CrmSupportPriorityEntity.AsQueryable().Where(x=>x.SupportStatus != "DELETED")
                //     .Select(c => new CrmSupportPriorityDto
                //     {
                //         priorityLogId = c.Id,
                //         ContactPersonId = c.ContactPersonId,
                //         OrganizationId = c.OrganizationId,
                //         MobileNo = c.MobileNo,
                //         PrioritySupportStartDatetime = c.PrioritySupportStartDateTime,
                //         PrioritySupportEndDatetime = c.PrioritySupportEndDateTime
                //     });
             

                var currentDate = DateTime.Now;

// Assuming `userRequest` is a string that can be "Active", "Deactive", or "All"
                string userRequest = "Active"; // Example value, adjust based on your input
                string Status = ""; // Example value, adjust based on your input
                var query = applicationDbContext.CrmSupportPriorityEntity.AsQueryable();

// Add conditional filtering based on `userRequest`
                if (request.SearchValue == "Active")
                {
                    query = query.Where(x => x.SupportStatus != "DELETED" && 
                                             (x.PrioritySupportEndDateTime == null || x.PrioritySupportEndDateTime >= currentDate));
                    Status="- Active";
                }
                else if (request.SearchValue == "Deactivate")
                {
                    query = query.Where(x => x.SupportStatus != "DELETED" && 
                                             x.PrioritySupportEndDateTime < currentDate);
                    Status="- Deactive";
                }
                else if (request.SearchValue == "DELETED")
                {
                    query = query.Where(x => x.SupportStatus == "DELETED");
                    Status="- DELETED";
                }
                else if (request.SearchValue == "All")
                {
                    query = query.Where(x => x.SupportStatus != "DELETED");
                }
                query = query.OrderBy(x => x.PrioritySupportEndDateTime);

// Project the results to the DTO
                var results = query.Select(c => new CrmSupportPriorityDto
                {
                    priorityLogId = c.Id,
                    ContactPersonId = c.ContactPersonId,
                    OrganizationId = c.OrganizationId+Status,
                    MobileNo = c.MobileNo,
                    PrioritySupportStartDatetime = c.PrioritySupportStartDateTime,
                    PrioritySupportEndDatetime = c.PrioritySupportEndDateTime
                });
                // var query = applicationDbContext.CrmSupportPriorityEntity
                //     .AsQueryable()
                //     .Where(x => x.SupportStatus != "DELETED" && 
                //                 (x.PrioritySupportEndDateTime == null || x.PrioritySupportEndDateTime >= currentDate))
                //     .Select(c => new CrmSupportPriorityDto
                //     {
                //         priorityLogId = c.Id,
                //         ContactPersonId = c.ContactPersonId,
                //         OrganizationId = c.OrganizationId,
                //         MobileNo = c.MobileNo,
                //         PrioritySupportStartDatetime = c.PrioritySupportStartDateTime,
                //         PrioritySupportEndDatetime = c.PrioritySupportEndDateTime
                //     });
                
                
                var crmMstBusinessTrades = results.AsQueryable();
                int _Count=crmMstBusinessTrades.Count();
                var contactBooks = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();
                
                var result =await results.PaginatedListAsync(request.PageNumber, request.PageSize, _Count, cancellationToken);
                return result;

            }
        }
    }

public class CrmSupportPriorityDto
{
    public string? priorityLogId { get; set; }
    public string? ContactPersonId { get; set; }
    public string? OrganizationId { get; set; }
    public string? MobileNo { get; set; }
    public DateTime? PrioritySupportStartDatetime { get; set; }
    public DateTime? PrioritySupportEndDatetime { get; set; }


}
