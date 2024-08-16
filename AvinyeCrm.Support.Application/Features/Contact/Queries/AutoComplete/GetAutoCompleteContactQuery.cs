using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.AutoComplete
{
    public class AutoCompleteContactQuery : IRequest<List<CrmMstContactAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteOrganizationQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteContactQuery, List<CrmMstContactAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstContactAutoCompDto>> Handle(AutoCompleteContactQuery request, CancellationToken cancellationToken)
            {
                var organization = applicationDbContext.CrmMstContact.AsQueryable().AsNoTracking().Select(x => new { x.ContactId,x.FirstName,x.PrimaryMobileNo,x.IsDeleted}).Where(x => x.IsDeleted == 0);
                if (request.SearchParam != null)
                {
                    organization = organization.AsQueryable().Where(x => x.FirstName!.Contains(request.SearchParam) || x.PrimaryMobileNo!.Contains(request.SearchParam)).Take(10);
                }
                var result = organization.AsQueryable().Select(x => new CrmMstContactAutoCompDto()
                {
                    ContactId = x.ContactId,
                    FirstName = x.FirstName
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
