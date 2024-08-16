using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessTrade;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.communication.Commands.Create;

public class CreateCommunicationCommand :IRequest<ApiResponse<string>>
{

    public required string CommunicationType { get; set; }
    public string? CommunicationDetail { get; set; }
    public string? ContactPersonId { get; set; }
    public string? OrganizationId { get; set; }
    public string? LedgerId { get; set; }
    public string?ContactBookId { get; set; }
    public bool? IsCallAllow { get; set; }
    public bool? IsMessageAllow { get; set; }
    public bool? IsWhatsappAllow { get; set; }
    public string? TimeSlot { get; set; }
    public string?ContactPriorityStatus { get; set; }
    public int? IsActive { get; set; } = 1;
    public int? IsDeleted { get; set; } = 0;
    public string? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; } = DateTime.Now;
    public string? CompanyCode { get; set; } = "COM-101";
    public string? LocationCode { get; set; }="LOC-101";
    public string? BranchCode { get; set; }="BRA-101";
    public string? NodeCode { get; set; }="NOC-101";
    public string? FinancialYearId { get; set; }="FY-101";
    public string?SessionId { get; set; }
    public string? ContactBookDetailId = Guid.NewGuid().ToString();


    internal class CreateCommunicationCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
        : IRequestHandler<CreateCommunicationCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateCommunicationCommand request, CancellationToken cancellationToken)
        {
            var client = new MongoClient(applicationDbContext.ConnectionStrings);
            var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            try
            {
                var communicationCheck = applicationDbContext.CrmMstContactBookDetail
                    .AsQueryable().FirstOrDefault(x => x.CommunicationDetail == request.CommunicationDetail);
                if (communicationCheck == null)
                {
                    var contactBookData = applicationDbContext.CrmMstContactBook.AsQueryable()
                        .FirstOrDefault(x => x.ContactPersonId == request.ContactPersonId || x.OrganizationId==request.OrganizationId || x.ContactBookId==request.ContactBookId);
                    var communicationRrq = mapper.Map<CrmMstContactBookDetailEntity>(request);
                    CrmMstContactBookDetailEntity crmMstContactBookDetailEntity = new CrmMstContactBookDetailEntity
                    {
                        ContactBookId=contactBookData?.ContactBookId,
                        CommunicationType=request.CommunicationType,
                        CommunicationDetail=request.CommunicationDetail,
                        ContactPersonId=contactBookData?.ContactPersonId,
                        OrganizationId=contactBookData?.OrganizationId,
                        LedgerId=contactBookData?.LedgerId,
                        ContactRowId=contactBookData?.ContactRowId,
                        CompanyRowId=contactBookData?.CompanyRowId,
                        IsCallAllow=request.IsCallAllow,
                        IsMessageAllow = request.IsMessageAllow,
                        IsWhatsappAllow=request.IsWhatsappAllow,
                        TimeSlot = request.TimeSlot,
                        ContactPriorityStatus = request.ContactPriorityStatus
                    };
                    await applicationDbContext.CrmMstContactBookDetail.InsertOneAsync(session, crmMstContactBookDetailEntity,
                        cancellationToken: cancellationToken);
                    await session.CommitTransactionAsync(cancellationToken);
                    if (communicationRrq.CommunicationDetail != null)
                    {
                        return new ApiResponse<string>(communicationRrq.CommunicationDetail.ToString(),
                            "Record Save successfully");
                    }
                    else
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>("Error", "Error");
                    }
                }
                else
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>("", "Error");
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

