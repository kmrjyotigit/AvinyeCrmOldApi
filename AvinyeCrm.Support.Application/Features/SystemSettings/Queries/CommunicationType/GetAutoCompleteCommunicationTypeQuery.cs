using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SystemSettings.Queries.CommunicationType
{
    public class AutoCompleteSystemCommunicationTypeQuery : IRequest<List<SystemCommunicationTypeDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteSystemCommunicationTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteSystemCommunicationTypeQuery, List<SystemCommunicationTypeDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<SystemCommunicationTypeDto>> Handle(AutoCompleteSystemCommunicationTypeQuery request, CancellationToken cancellationToken)
            {
                var businessType = applicationDbContext.CrmSystemCommunicationType.AsQueryable().AsNoTracking().Select(x => new { x.CommunicationType,x.CommunicationTypeIcon,x.CommunicationTypeId});
                if (request.SearchParam != null)
                {
                    businessType = businessType.AsQueryable().Where(x => x.CommunicationType!.Contains(request.SearchParam)).Take(10);
                }
                var result = businessType.AsQueryable().Select(x => new SystemCommunicationTypeDto
                {
                    CommunicationType = x.CommunicationType,
                    CommunicationTypeId = x.CommunicationTypeId,
                    CommunicationTypeIcon = x.CommunicationTypeIcon
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
