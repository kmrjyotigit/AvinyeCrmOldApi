using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportActivity;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Create;

public class CreateSupportActivityCommand :IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
    public required string SupportActivity { get; set; }
    public string? MasterSupportActivityId { get; set; } = null;
    public string? SupportType { get; set; } = null;
    public string? SupportPriority { get; set; } = null;
    public byte IsActive { get; set; } = 1;
    public byte IsDeleted { get; set; } = 0;
    public string? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; } = DateTime.Now;
    public string? CompanyCode { get; set; } = "COM-101";
    public string? LocationCode { get; set; }="LOC-101";
    public string? BranchCode { get; set; }="BRA-101";
    public string? NodeCode { get; set; }="NOC-101";
    public string? FinancialYearId { get; set; }="FY-101";
    public string?SessionId { get; set; }
    public int? RecordNumber { get; set; }
    public string? SupportActivityCode { get; set; }
    public string? SupportActivityId = Guid.NewGuid().ToString();
    internal class CreateSupportActivityCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateSupportActivityCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateSupportActivityCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                CrmMstSupportActivityUtilityCommand crmMstSupportActivityUtilityCommand =
                    new CrmMstSupportActivityUtilityCommand();
                List<string?> professionPrefixCode = crmMstSupportActivityUtilityCommand.GetSupportActivityCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(professionPrefixCode[0]);
                request.SupportActivityCode = professionPrefixCode[1]?.ToString();
                    var supportType = mapper.Map<CrmMstSupportActivityEntity>(request);
                    await applicationDbContext.CrmMstSupportActivity.InsertOneAsync(session, supportType,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (supportType.SupportActivity != null)
                    {
                        return new ApiResponse<string>(supportType.SupportActivity.ToString(),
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

