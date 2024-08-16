using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportCategory.Queries.AutoComplete
{
    public class AutoCompleteSupportCategoryQuery : IRequest<List<CrmMstSupportCategoryAutoCompDto>>
    {
        public string? searchParam { get; init; } = "";
        internal class AutoCompleteSupportCategoryQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteSupportCategoryQuery, List<CrmMstSupportCategoryAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstSupportCategoryAutoCompDto>> Handle(AutoCompleteSupportCategoryQuery request, CancellationToken cancellationToken)
            {
                var profession = applicationDbContext.CrmMstSupportCategory.AsQueryable().AsNoTracking().Select(x => new { x.SupportCategoryId,x.SupportCategory,x.IsDeleted}).Where(x => x.IsDeleted == 0);

                
                if (request.searchParam != null)
                {
                    profession = profession.AsQueryable().Where(x => x.SupportCategory!.Contains(request.searchParam)).Take(10);
                }
                var result = profession.AsQueryable().Select(x => new CrmMstSupportCategoryAutoCompDto
                {
                    SupportCategoryId = x.SupportCategoryId,
                    SupportCategory = x.SupportCategory
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
