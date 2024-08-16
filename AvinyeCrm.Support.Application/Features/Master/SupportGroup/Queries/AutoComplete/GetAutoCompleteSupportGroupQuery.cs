using AutoMapper;
using AvinyeCrm.Crm.Domain.Dto;
using AvinyeCrm.Support.Application.Shared.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Queries.AutoComplete
{
    public class GetAutoCompleteSupportGroupQuery : IRequest<List<CrmMstSupportGroupAutoCompDto>>
    {
        public string? searchParam { get; init; } = "";
        internal class GetAutoCompleteSupportGroupQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<GetAutoCompleteSupportGroupQuery, List<CrmMstSupportGroupAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstSupportGroupAutoCompDto>> Handle(GetAutoCompleteSupportGroupQuery request, CancellationToken cancellationToken)
            {
                var profession = applicationDbContext.CrmMstSupportGroup.AsQueryable().AsNoTracking().Select(x => new { x.supportGroupId,x.supportGroup,x.iSDeleted}).Where(x => x.iSDeleted == 0);

                
                if (request.searchParam != null)
                {
                    profession = profession.AsQueryable().Where(x => x.supportGroup!.Contains(request.searchParam)).Take(10);
                }
                var result = profession.AsQueryable().Select(x => new CrmMstSupportGroupAutoCompDto
                {
                    supportGroupId = x.supportGroupId,
                    supportGroup = x.supportGroup
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
