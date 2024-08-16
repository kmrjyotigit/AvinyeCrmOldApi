using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Commands.knowledgeBase;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Create;

public class CreateknowledgeBaseCategoryCommand :IRequest<ApiResponse<string>>
{
    public string? OfflineId { get; set; }
    public required string KnowledgeBaseCategory { get; set; }
    public string? KnowledgeBaseCategoryShortDetail { get; set; } = null;
    public string? SupportChildCategoryId { get; set; } = null;
    public string? SupportTypeId { get; set; } = null;
    public string? SupportGroupId { get; set; } = null;
    public int? PriorityIndex { get; set; } = null;
    public string? SupportTat { get; set; } = null;
    public byte IsActive { get; set; } = 1;
    public string? CreatedBy { get; set; }
    public string? CompanyCode { get; set; } = "COM-101";
    public string? LocationCode { get; set; }="LOC-101";
    public string? BranchCode { get; set; }="BRA-101";
    public string? NodeCode { get; set; }="NOC-101";
    public string? FinancialYearId { get; set; }="FY-101";
    public string?SessionId { get; set; }
    public int? RecordNumber { get; set; }
    public string? KnowledgeBaseCategoryCode { get; set; }
    public readonly string? KnowledgeBaseCategoryId = Guid.NewGuid().ToString();
    internal class CreateknowledgeBaseCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateknowledgeBaseCategoryCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateknowledgeBaseCategoryCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {

                    string? supportCategoryId = applicationDbContext.CrmMstSupportChildCategory.AsQueryable()
                    .Where(x => x.SupportChildCategoryId == request.SupportChildCategoryId)
                    .Select(x => x.SupportCategoryId).First();
                    CrmMstKnowledgeBaseUtilityCommand crmMstKnowledgeBaseUtilityCommand =
                        new CrmMstKnowledgeBaseUtilityCommand();

                    List<string?> knowledgeBasePrefixCode = crmMstKnowledgeBaseUtilityCommand.KnowledgeBaseCode(applicationDbContext);
                    request.RecordNumber =Convert.ToInt32(knowledgeBasePrefixCode[0]);
                    request.KnowledgeBaseCategoryCode = knowledgeBasePrefixCode[1]?.ToString();

                    CrmMstKnowledgeBaseCategoryEntity crmKnowledgeBaseCategory = new CrmMstKnowledgeBaseCategoryEntity();
                    crmKnowledgeBaseCategory.KnowledgeBaseCategoryId = request.KnowledgeBaseCategoryId;
                    crmKnowledgeBaseCategory.OfflineId = request.OfflineId;
                    crmKnowledgeBaseCategory.KnowledgeBaseCategory = request.KnowledgeBaseCategory;
                    crmKnowledgeBaseCategory.KnowledgeBaseCategoryShortDetail = request.KnowledgeBaseCategoryShortDetail;
                    crmKnowledgeBaseCategory.SupportCategoryId = supportCategoryId;
                    crmKnowledgeBaseCategory.SupportChildCategoryId = request.SupportChildCategoryId;
                    crmKnowledgeBaseCategory.SupportGroupId = request.SupportGroupId;
                    crmKnowledgeBaseCategory.SupportTypeId = request.SupportTypeId;
                    crmKnowledgeBaseCategory.PriorityIndex = request.PriorityIndex;
                    crmKnowledgeBaseCategory.SupportTat = request.SupportTat;
                    crmKnowledgeBaseCategory.IsActive = request.IsActive;
                    crmKnowledgeBaseCategory.CreatedBy = request.CreatedBy;
                    crmKnowledgeBaseCategory.CreatedOn=DateTime.Now;
                    crmKnowledgeBaseCategory.CompanyCode = request.CompanyCode;
                    crmKnowledgeBaseCategory.LocationCode = request.LocationCode;
                    crmKnowledgeBaseCategory.BranchCode = request.BranchCode;
                    crmKnowledgeBaseCategory.NodeCode = request.NodeCode;
                    crmKnowledgeBaseCategory.FinancialYearId = request.FinancialYearId;
                    crmKnowledgeBaseCategory.SessionId = request.SessionId;
                    crmKnowledgeBaseCategory.CreatedOn = DateTime.Now;
                    await applicationDbContext.CrmMstKnowledgeBaseCategory.InsertOneAsync(session, crmKnowledgeBaseCategory,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (crmKnowledgeBaseCategory.KnowledgeBaseCategoryId != null)
                    {
                        return new ApiResponse<string>(crmKnowledgeBaseCategory.KnowledgeBaseCategoryId.ToString(),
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

