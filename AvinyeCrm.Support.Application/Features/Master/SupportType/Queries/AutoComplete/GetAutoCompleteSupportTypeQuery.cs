using AutoMapper;
using AvinyeCrm.Crm.Domain.Dto;
using AvinyeCrm.Support.Application.Shared.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Queries.AutoComplete
{
    public class GetAutoCompleteSupportTypeQuery : IRequest<List<CrmMstSupportTypeDto>>
    {
        public string? searchParam { get; init; } = "";
        internal class GetAutoCompleteSupportTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<GetAutoCompleteSupportTypeQuery, List<CrmMstSupportTypeDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstSupportTypeDto>> Handle(GetAutoCompleteSupportTypeQuery request, CancellationToken cancellationToken)
            {
                var profession = applicationDbContext.CrmMstSupportType.AsQueryable().AsNoTracking().Select(x => new { x.supportTypeId,x.supportType,x.iSDeleted}).Where(x => x.iSDeleted == 0);

                
                if (request.searchParam != null)
                {
                    profession = profession.AsQueryable().Where(x => x.supportType!.Contains(request.searchParam)).Take(10);
                }
                var result = profession.AsQueryable().Select(x => new CrmMstSupportTypeDto
                {
                    supportTypeId = x.supportTypeId,
                    supportType = x.supportType
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
