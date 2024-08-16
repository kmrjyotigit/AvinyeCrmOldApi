using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.communication.Queries.AutoComplete
{
    public class AutoCompleteCommunicationQuery : IRequest<List<CrmMstCommunicationAutoCompleteDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCommunicationQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteCommunicationQuery, List<CrmMstCommunicationAutoCompleteDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<CrmMstCommunicationAutoCompleteDto>> Handle(AutoCompleteCommunicationQuery request, CancellationToken cancellationToken)
            {
                var businessTrade = applicationDbContext.CrmMstContactBookDetail.AsQueryable().AsNoTracking().Select(x => new { x.ContactBookDetailId,x.CommunicationDetail,x.IsDeleted}).Where(x => x.IsDeleted == 0);
                if (request.SearchParam != null)
                {
                    businessTrade = businessTrade.AsQueryable().Where(x => x.CommunicationDetail!.Contains(request.SearchParam)).Take(10);
                }
                var result = businessTrade.AsQueryable().Select(x => new CrmMstCommunicationAutoCompleteDto
                {
                    ContactBookDetailId = x.ContactBookDetailId,
                    CommunicationDetail= x.CommunicationDetail
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
