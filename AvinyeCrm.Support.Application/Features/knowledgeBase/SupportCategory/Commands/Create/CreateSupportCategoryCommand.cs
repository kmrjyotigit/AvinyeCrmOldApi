using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Commands.SupportCategory;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Create;

public class CreateSupportCategoryCommand :IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
    public required string SupportCategory { get; set; }
    public string? MasterSupportCategoryId { get; set; } = null;
    public string? SupportCategorySysCode { get; set; } = null;
    public int? PriorityIndex { get; set; } = null;
    public string? SupportTat { get; set; } = null;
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
    public string? SupportCategoryCode { get; set; }
    public string? SupportCategoryId = Guid.NewGuid().ToString();
    internal class CreateSupportCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateSupportCategoryCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateSupportCategoryCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                CrmMstSupportCategoryUtilityCommand crmMstSupportCategoryUtilityCommand =
                    new CrmMstSupportCategoryUtilityCommand();
                List<string?> professionPrefixCode = crmMstSupportCategoryUtilityCommand.GetSupportCategoryCode(applicationDbContext);
                request.RecordNumber =Convert.ToInt32(professionPrefixCode[0]);
                request.SupportCategoryCode = professionPrefixCode[1]?.ToString();
                    var supportType = mapper.Map<CrmMstSupportCategoryEntity>(request);
                    await applicationDbContext.CrmMstSupportCategory.InsertOneAsync(session, supportType,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (supportType.SupportCategory != null)
                    {
                        return new ApiResponse<string>(supportType.SupportCategory.ToString(),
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

