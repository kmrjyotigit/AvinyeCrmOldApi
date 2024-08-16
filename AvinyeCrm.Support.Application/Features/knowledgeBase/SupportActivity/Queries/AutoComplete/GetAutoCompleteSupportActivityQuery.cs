using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportActivity.Queries.AutoComplete
{
    public class AutoCompleteSupportActivityQuery : IRequest<List<CrmMstSupportActivityAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        public string? SupportActivityType { get; init; } = "";
        internal class AutoCompleteOrganizationTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteSupportActivityQuery, List<CrmMstSupportActivityAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstSupportActivityAutoCompDto>> Handle(AutoCompleteSupportActivityQuery request, CancellationToken cancellationToken)
            {
                var profession = applicationDbContext.CrmMstSupportActivity.AsQueryable().AsNoTracking().Select(x => new { x.SupportActivityId,x.SupportActivity,x.IsDeleted,x.SupportActivityType}).Where(x => x.IsDeleted == 0);
                if (request.SupportActivityType != null)
                {
                    profession = profession.AsQueryable().Where(x => request.SearchParam != null && x.SupportActivityType!.Contains(request.SearchParam));
                }

                if (request.SearchParam != null)
                {
                    profession = profession.AsQueryable().Where(x => x.SupportActivity!.Contains(request.SearchParam)).Take(10);
                }
                var result = profession.AsQueryable().Select(x => new CrmMstSupportActivityAutoCompDto
                {
                    SupportActivityId = x.SupportActivityId,
                    SupportActivity = x.SupportActivity
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
