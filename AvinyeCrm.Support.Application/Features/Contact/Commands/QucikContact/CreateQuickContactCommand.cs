using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.QucikContact
{
    public class CreateQuickContactCommand : IRequest<ApiResponse<string>>
    {
        public required string  PrimaryMobileNo { get; set; }
        public string? OfflineId { get; set; }
        public string? FirstName { get; set; }
        public string? CountCode { get; set; }
        public string? ContactCode { get; set; }
        public string? TicketId { get; set; }
        public string? EmailId { get; set; }
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public string? CreatedBy { get; set; }
        public  string?  DepartmentId { get; set; }
        public  string?  DesignationId { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.Now;
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public string?SessionId { get; set; }
        public int? RecordNumber { get; set; }
        public readonly string ContactId = Guid.NewGuid().ToString();
        internal class CreateQuickContactCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateQuickContactCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateQuickContactCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var checkContactNoStatus = applicationDbContext.CrmMstContact
                        .AsQueryable().FirstOrDefault(x => x.PrimaryMobileNo == request.PrimaryMobileNo);
                    if (checkContactNoStatus == null)
                    {
                        var recordNumbers = applicationDbContext.CrmMstContact.Find(_ => true)
                            .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber)
                            .FirstOrDefault();
                        var recordNumber = recordNumbers != null ? Convert.ToInt32(recordNumbers) + 1 : 1;
                        request.RecordNumber = recordNumber;
                        request.ContactCode = "CRCM-" + Convert.ToInt32(100000 + recordNumber);
                        var crmMstContact = mapper.Map<CrmMstContactEntity>(request);

                        await applicationDbContext.CrmMstContact.InsertOneAsync(session, crmMstContact,
                            cancellationToken: cancellationToken);
                        // var checkContactStatus = applicationDbContext.CrmMstContactBook
                        //     .FindAsync(x => x.ContactNo == request.contactCode, cancellationToken: cancellationToken).Result.FirstAsync(cancellationToken: cancellationToken);
                        var filterContactBook =
                            Builders<CrmMstContactBookEntity>.Filter.Eq("communication_detail",
                                request.PrimaryMobileNo);
                        var result = applicationDbContext.CrmMstContactBook.Find(filterContactBook).FirstOrDefault();
                        if (result == null)
                        {
                            CrmMstContactBookEntity obgContactBook = new CrmMstContactBookEntity
                            {
                                ContactBookId = Guid.NewGuid()
                                    .ToString(),
                                CommunicationDetail = request.PrimaryMobileNo,
                                ContactPersonId = request.ContactId,
                                ContactPersonName = request.FirstName,
                                CreatedBy = request.CreatedBy,
                                CreatedOn = DateTime.Now,
                                IsActive = 1,
                                CompanyCode = request.CompanyCode,
                                LocationCode = request.LocationCode,
                                BranchCode = request.BranchCode,
                                NodeCode = request.NodeCode,
                                FinancialYearId = request.FinancialYearId,
                                CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
                            };
                            await applicationDbContext.CrmMstContactBook.InsertOneAsync(session, obgContactBook,
                                cancellationToken: cancellationToken);
                        }
                        else
                        {
                            var updateContactBook = Builders<CrmMstContactBookEntity>.Update
                                .Set(x => x.ContactPersonId, request.ContactId)
                                .Set(x => x.ContactPersonName, request.FirstName)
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
                                    x.ContactPersonId, request.ContactId);
                            await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filterTicket,
                                updateTicket,
                                cancellationToken: cancellationToken);
                            var filterActivity = Builders<CrmActivityEntity>.Filter
                                .Eq(x => x.TicketId, request.TicketId);
                            var updateActivity =
                                Builders<CrmActivityEntity>.Update.Set(x =>
                                    x.ContactPersonId, request.ContactId);
                            await applicationDbContext.CrmActivity.UpdateOneAsync(session, filterActivity,
                                updateActivity,
                                cancellationToken: cancellationToken);
                            var filterContactBooks = Builders<CrmMstContactBookEntity>.Filter
                                .Eq(x => x.TicketId, request.TicketId);
                            var updateContactBook =
                                Builders<CrmMstContactBookEntity>.Update.Set(x =>
                                    x.ContactPersonId, request.ContactId);
                            await applicationDbContext.CrmMstContactBook.UpdateOneAsync(session, filterContactBooks,
                                updateContactBook,
                                cancellationToken: cancellationToken);
                        }
                        await session.CommitTransactionAsync(cancellationToken);
                        if (crmMstContact.FirstName != null)
                        {
                            return new ApiResponse<string>(crmMstContact.ContactId?.ToString(),"SAVE",
                                "Record Save successfully","SUCCESS");
                        }
                        else
                        {
                            await session.AbortTransactionAsync(cancellationToken);
                            return new ApiResponse<string>("Error", "Error","Something is wrong","ERROR");
                        }
                    }
                    else
                    {
                        return new ApiResponse<string>(checkContactNoStatus.ContactId?.ToString()!,"CONTACT-FOUND","Duplicate contact","CONTACT-FOUND");
                    }
                }
                catch (Exception ex)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return new ApiResponse<string>("Error", "Error","Please Contact Service Provider","ERROR");
                }
              
            }
        }
    }
}
