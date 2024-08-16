using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.MessageRequest.Commands
{
    public  class CreateSystemUserCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? RoleCode { get; set; }
        public string? LoginId { get; set; }
        public string? LoginPassword { get; set; }
        public string? EmailId { get; set; }
        public string? MobileNo { get; set; }
        public string? PassCode { get; set; }
        public byte? IsActive { get; set; } = 1;
        public byte? IsDeleted { get; set; } = 0;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.Now;
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public string?SessionId { get; set; }
        private string? UserId = Guid.NewGuid().ToString();
        internal class CreateSystemUserCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateSystemUserCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateSystemUserCommand request,
                CancellationToken cancellationToken)
            {
                

                
            }
        }
    }
}
