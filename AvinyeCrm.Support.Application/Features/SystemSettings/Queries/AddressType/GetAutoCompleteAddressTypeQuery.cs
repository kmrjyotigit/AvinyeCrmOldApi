using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SystemSettings.Queries.AddressType
{
    public class AutoCompleteSystemAddressTypeQuery : IRequest<List<SystemAddressTypeDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteSystemAddressTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,IMemoryCache cache)
            : IRequestHandler<AutoCompleteSystemAddressTypeQuery, List<SystemAddressTypeDto>>
        {
            private readonly IMapper _mapper = mapper;
            private readonly IMemoryCache _cache = cache;
            public async Task<List<SystemAddressTypeDto>> Handle(AutoCompleteSystemAddressTypeQuery request, CancellationToken cancellationToken)
            {

                 var   visitTimeSlotAutoComplete = applicationDbContext.CrmSystemAddressType.AsQueryable().AsNoTracking().Select(x => new SystemAddressTypeDto
                    {
                       AddressType = x.AddressType,
                       AddressTypeId = x.AddressTypeId
                    }).Where(_=>true).ToList();
                    return visitTimeSlotAutoComplete.ToList();
            }
        }
    }
}
