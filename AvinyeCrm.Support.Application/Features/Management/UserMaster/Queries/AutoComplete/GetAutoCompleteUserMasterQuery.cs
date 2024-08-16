using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Dto.SystemManagement;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Queries.AutoComplete
{
    public class AutoCompleteUserMasterQuery : IRequest<List<MstSystemUserAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";
        internal class AutoCompleteContactTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteUserMasterQuery, List<MstSystemUserAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public Task<List<MstSystemUserAutoCompDto>> Handle(AutoCompleteUserMasterQuery request, CancellationToken cancellationToken)
            {
                var contactType = applicationDbContext.MstSystemUser.AsQueryable().AsNoTracking().Select(x => new { x.UserId,x.FirstName,x.IsDeleted}).Where(x => x.IsDeleted == 0);
                if (request.SearchParam != null)
                {
                    contactType = contactType.AsQueryable().Where(x => x.FirstName!.Contains(request.SearchParam)).Take(10);
                }
                var result = contactType.AsQueryable().Select(x => new MstSystemUserAutoCompDto
                {
                    UserId = x.UserId,
                    Name = x.FirstName
                });
                return Task.FromResult(result.ToList());

            }
        }
    }
}
