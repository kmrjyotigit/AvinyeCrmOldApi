using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Queries.AllSystemUser;

 public class AllSystemUserQuery : IRequest<PaginatedList<MstSystemUserDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllSystemUserQueryHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<AllSystemUserQuery, PaginatedList<MstSystemUserDto>>
        {
            public async Task<PaginatedList<MstSystemUserDto>> Handle(AllSystemUserQuery request, CancellationToken cancellationToken)
            {

                var systemUserCollections =  applicationDbContext.MstSystemUser.AsQueryable().Select(x=> new {x.FirstName,x.MiddleName, x.LastName,x.RoleCode,x.LoginId,x.MobileNo,x.EmailId,x.LoginPassword,x.PassCode,x.IsActive,x.UserId}).Where(_=>true);
                var result =await systemUserCollections.AsQueryable().Select(x => new MstSystemUserDto
                {
                    Name = x.FirstName+""+x.LastName,
                    MobileNo = x.MobileNo,
                    EmailId = x.EmailId,
                    RoleCode = "User",
                    IsActive = x.IsActive == 1 ? "Active" : "Deactive",
                    UserId = x.UserId,

                }).PaginatedListAsync(request.PageNumber, 100, 0, cancellationToken);
                return  result;
            }
        }
    }
