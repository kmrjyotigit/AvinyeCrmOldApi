using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.ContactGroup.Queries.AutoComplete
{
    public class AutoCompleteContactGroupQuery : IRequest<List<CrmMstContactGroupAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteContactGroupQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteContactGroupQuery, List<CrmMstContactGroupAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstContactGroupAutoCompDto>> Handle(AutoCompleteContactGroupQuery request, CancellationToken cancellationToken)
            {
                var contactGroup = applicationDbContext.CrmMstContactGroup.AsQueryable().AsNoTracking().Select(x => new { x.ContactGroupId,x.ContactGroup,x.IsDeleted}).Where(x => x.IsDeleted == 0);
                if (request.SearchParam != null)
                {
                    contactGroup = contactGroup.AsQueryable().Where(x => x.ContactGroup!.Contains(request.SearchParam)).Take(10);
                }
                var result = contactGroup.AsQueryable().Select(x => new CrmMstContactGroupAutoCompDto
                {
                    ContactGroupId = x.ContactGroupId,
                    ContactGroup = x.ContactGroup
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
