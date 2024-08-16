using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SystemSettings.Queries.VisitTime
{
    public class AutoCompleteSystemVisitTimeQuery : IRequest<List<SystemVisitTimeSlotAutoCompleteDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteSystemVisitTimeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,IMemoryCache cache)
            : IRequestHandler<AutoCompleteSystemVisitTimeQuery, List<SystemVisitTimeSlotAutoCompleteDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<List<SystemVisitTimeSlotAutoCompleteDto>> Handle(AutoCompleteSystemVisitTimeQuery request, CancellationToken cancellationToken)
            {

                 var   visitTimeSlotAutoComplete = applicationDbContext.CrmSystemVisitTimeSlot.AsQueryable().AsNoTracking().Select(x => new SystemVisitTimeSlotAutoCompleteDto
                    {
                        VisitTimeSlotId = x.VisitTimeSlotId,
                        VisitTimeSlot = x.VisitTimeSlot
                    }).Where(_=>true).ToList();
                    return visitTimeSlotAutoComplete.ToList();
            }
        }
    }
}
