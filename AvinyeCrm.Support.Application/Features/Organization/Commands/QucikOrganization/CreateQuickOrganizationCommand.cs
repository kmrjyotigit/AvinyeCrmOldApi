using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.QucikOrganization
{
    public class CreateQuickOrganizationCommand : IRequest<ApiResponse<string>>
    {
        public required string OrganizationName { get; set; }
        public string? OfflineId { get; set; }
        public required string? CountCode { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public  string? OrganizationCode { get; set; }
        public string? Location { get; set; }
        public string? MasterOrganizationId { get; set; }
        public string?TicketId { get; set; }
        public required string? PinCode { get; set; }
        public string?OrganizationTypeGlobalId { get; set; }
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
        public int RecordNumber { get; set; }
        public string OrganizationId = Guid.NewGuid().ToString();
        internal class CreateQuickOrganizationCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateQuickOrganizationCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateQuickOrganizationCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var recordNumbers = applicationDbContext.CrmMstOrganization.Find(_ => true)
                        .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber)
                        .FirstOrDefault();
                    var recordNumber = recordNumbers != null ? Convert.ToInt32(recordNumbers) + 1 : 1;
                    request.RecordNumber = recordNumber;
                    request.OrganizationCode= "CROM-" + Convert.ToInt32(100000 + recordNumber);
                    var organization = mapper.Map<CrmMstOrganizationEntity>(request);
                    await applicationDbContext.CrmMstOrganization.InsertOneAsync(session, organization,
                        cancellationToken: cancellationToken);
                    var filterContactBook = Builders<CrmMstContactBookEntity>.Filter.Eq("communication_detail",request.PrimaryMobileNo);
                    var result = applicationDbContext.CrmMstContactBook.Find(filterContactBook).FirstOrDefault();
                    if (result==null)
                    {
                        CrmMstContactBookEntity crmMstContactBookEntity = new CrmMstContactBookEntity
                        {
                            ContactBookId=Guid.NewGuid().ToString(),
                            CommunicationDetail = request.PrimaryMobileNo,
                            OrganizationId= request.OrganizationId,
                            OrganizationName= request.OrganizationName,
                            CreatedBy=request.CreatedBy,
                            CreatedOn = DateTime.Now,
                            IsActive= 1,
                            CompanyCode=request.CompanyCode,
                            LocationCode = request.LocationCode,
                            BranchCode = request.BranchCode,
                            NodeCode = request.NodeCode,
                            FinancialYearId = request.FinancialYearId,
                            CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
                        };
                       await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,crmMstContactBookEntity, cancellationToken: cancellationToken);
                    }
                    else
                    {
                        var updateContactBook = Builders<CrmMstContactBookEntity>.Update
                            .Set(x => x.OrganizationId, request.OrganizationId)
                            .Set(x => x.OrganizationName, request.OrganizationName)
                            .Set(x => x.IsActive, request.IsActive)
                            .Set(x => x.IsDeleted, request.IsDeleted)
                            .Set(x => x.LastModifiedBy, request.CreatedBy)
                            .Set(x => x.LastModifiedOn, DateTime.Now)
                            .Set(x => x.CompanyCode, request.CompanyCode)
                            .Set(x => x.LocationCode, request.LocationCode)
                            .Set(x => x.BranchCode, request.BranchCode)
                            .Set(x => x.NodeCode, request.NodeCode)
                            .Set(x => x.FinancialYearId, request.FinancialYearId);
                        await applicationDbContext.CrmMstContactBook.UpdateOneAsync(session, filterContactBook,
                            updateContactBook,
                            cancellationToken: cancellationToken);

                    }
                    if (request.TicketId != null)
                    {
                        // var contactBook=applicationDbContext.CrmMstContactBookDetail.
                        var filterTicket = Builders<CrmSupportTicketEntity>.Filter
                            .Eq(x => x.TicketId, request.TicketId);
                        var updateTicket =
                            Builders<CrmSupportTicketEntity>.Update.Set(x =>
                                x.OrganizationId, request.OrganizationId);
                        await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
                            updateTicket,
                            cancellationToken: cancellationToken);


                        var filterActivity = Builders<CrmActivityEntity>.Filter
                            .Eq(x => x.TicketId, request.TicketId);
                        var updateActivity =
                            Builders<CrmActivityEntity>.Update.Set(x =>
                                x.OrganizationId, request.OrganizationId);
                        await applicationDbContext.CrmActivity.UpdateOneAsync(session, filterActivity,
                            updateActivity,
                            cancellationToken: cancellationToken);

                        var filterContactBooks = Builders<CrmMstContactBookEntity>.Filter
                            .Eq(x => x.TicketId, request.TicketId);
                        var updateContactBook =
                            Builders<CrmMstContactBookEntity>.Update.Set(x =>
                                x.OrganizationId, request.OrganizationId);
                        await applicationDbContext.CrmMstContactBook.UpdateOneAsync(session, filterContactBooks,
                            updateContactBook,
                            cancellationToken: cancellationToken);
                    }
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(organization.OrganizationId?.ToString(),"SAVE"
                        ,"Record Save successfully","SUCCESS");

                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(ex.Message, "Error",ex.Message,"ERROR");
                }
              
            }
        }
    }
}
