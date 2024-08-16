using AutoMapper;
using AvinyeCrm.Crm.Domain.Entites;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Commands.Create;

public class CreateSupportTypeCommand :IRequest<ApiResponse<string>>
{
    public string? offlineId { get; set; }
    public required string supportType { get; set; }
    public string? masterSupportTypeId { get; set; } = null;
    public string? supportTypeSysCode { get; set; } = null;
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
    public string? supportTypeCode { get; set; }
    public string? supportTypeGlobalId = Guid.NewGuid().ToString();
    internal class CreateSupportGroupCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateSupportTypeCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateSupportTypeCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                    var recordNumbers = applicationDbContext.CrmMstSupportType.Find(_ => true)
                        .SortBy(x => x.recordNumber).ToList().Select(x => x.recordNumber)
                        .FirstOrDefault();
                    var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
                    request.recordNumber = recordNumber;
                    request.supportTypeCode = "CRST-" + Convert.ToInt16(1000 + recordNumber);
                    var supportType = mapper.Map<CrmMstSupportTypeEntity>(request);
                    await applicationDbContext.CrmMstSupportType.InsertOneAsync(session, supportType,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (supportType.supportTypeId != null)
                    {
                        return new ApiResponse<string>(supportType.supportTypeId.ToString(),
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

