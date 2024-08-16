using AutoMapper;
using AvinyeCrm.Crm.Application.Features.Master.SupportCategory.Commands.Create;
using AvinyeCrm.Crm.Domain.Entites;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Create;

public class CreateSupportGroupCommand :IRequest<ApiResponse<string>>
{
    public string? offlineId { get; set; }
    public required string supportGroup { get; set; }
    public string? masterSupportGroupId { get; set; } = null;
    public string? supportGroupSysCode { get; set; } = null;
    public byte iSActive { get; set; } = 1;
    public byte iSDeleted { get; set; } = 0;
    public string? createdBy { get; set; }
    public DateTime? createdOn { get; set; } = DateTime.Now;
    public string? companyCode { get; set; } = "COM-101";
    public string? locationCode { get; set; }="LOC-101";
    public string? branchCode { get; set; }="BRA-101";
    public string? nodeCode { get; set; }="NOC-101";
    public string? financialYearId { get; set; }="FY-101";
    public string?sessionId { get; set; }
    public int? recordNumber { get; set; }
    public string? supportGroupCode { get; set; }
    public string? supportGroupGlobalId = Guid.NewGuid().ToString();
    internal class CreateSupportGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateSupportGroupCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateSupportGroupCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                    var recordNumbers = applicationDbContext.CrmMstSupportGroup.Find(_ => true)
                        .SortBy(x => x.recordNumber).ToList().Select(x => x.recordNumber)
                        .FirstOrDefault();
                    var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
                    request.recordNumber = recordNumber;
                    request.supportGroupCode = "CRSG-" + Convert.ToInt16(1000 + recordNumber);
                    var supportGroup = mapper.Map<CrmMstSupportGroupEntity>(request);
                    await applicationDbContext.CrmMstSupportGroup.InsertOneAsync(session, supportGroup,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (supportGroup.supportGroupId != null)
                    {
                        return new ApiResponse<string>(supportGroup.supportGroup.ToString(),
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

