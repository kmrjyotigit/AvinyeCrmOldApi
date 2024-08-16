using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Address.Commands.Create
{
    public class CreateAddressCommand : IRequest<ApiResponse<string>>
    {
        public  string? ReferenceId { get; set; }
        public  string? ReferenceType { get; set; }
        public string? AddressTypeCode { get; set; }
        public string?AddressTypeSystemCode { get; set; }
        public string? AddressType { get; set; }
        public string? Address { get; set; }
        public string? PinCode { get; set; }
        public string? Location { get; set; }
        public string? NearestLandMark { get; set; }
        public string? VisitTimeSlotCode { get; set; }
        public string? VisitTimeSlot { get; set; }
        public string?IsPrimaryAddress { get; set; }
        public string?Latitude { get; set; }
        public string?Longitude { get; set; }
        public int? IsActive { get; set; } = 1;
        public int? IsDeleted { get; set; } = 0;
        public string? CreatedBy { get; set; }
        public string?HolidayName { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.Now;
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public string?SessionId { get; set; }

        public string? AddressId = Guid.NewGuid().ToString();
        internal class CreateAddressCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateAddressCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var addressDetail = mapper.Map<CrmAddressDetailEntity>(request);
                    await applicationDbContext.CrmAddressDetail.InsertOneAsync(session, addressDetail,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (addressDetail.AddressId != null)
                    {
                        return new ApiResponse<string>(addressDetail.AddressId.ToString(),
                            "Record Save successfully");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>("Error", "Error");
                    }
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(ex.Message, "Error");
                }
              
            }
        }
    }
}
