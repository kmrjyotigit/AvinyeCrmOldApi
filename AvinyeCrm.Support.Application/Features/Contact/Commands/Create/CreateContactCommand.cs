using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.Create
{
    public class CreateContactCommand : IRequest<ApiResponse<string>>
    {
        public required string  PrimaryMobileNo { get; set; }
        public string? OfflineId { get; set; }
        public string? FirstName { get; set; }
        public  string?  DepartmentId { get; set; }
        public  string?  DesignationId { get; set; }
        public  string?  TicketId { get; set; }
        public string? CountCode { get; set; }
        public string? EmailId { get; set; }
        public int? IsActive { get; set; } = 1;
        public int? IsDeleted { get; set; } = 0;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; } = System.DateTime.Now;
        public string? CompanyCode { get; set; } = "COM-101";
        public string? LocationCode { get; set; }="LOC-101";
        public string? BranchCode { get; set; }="BRA-101";
        public string? NodeCode { get; set; }="NOC-101";
        public string? FinancialYearId { get; set; }="FY-101";
        public string?SessionId { get; set; }
        public string ContactId = Guid.NewGuid().ToString();
        internal class CreateContactCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateContactCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateContactCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var contactCollection = applicationDbContext.CrmMstContact.AsQueryable().FirstOrDefault(x => x.PrimaryMobileNo==request.PrimaryMobileNo);
                    var contact = mapper.Map<CrmMstContactEntity>(request);
                        if (contactCollection == null)
                        {
                            await applicationDbContext.CrmMstContact.InsertOneAsync(session, contact,
                                cancellationToken: cancellationToken);
                            if (contact.ContactId != null)
                            {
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

                                    var filterContactBook = Builders<CrmMstContactBookEntity>.Filter
                                        .Eq(x => x.TicketId, request.TicketId);
                                    var updateContactBook =
                                        Builders<CrmMstContactBookEntity>.Update.Set(x =>
                                            x.ContactPersonId, request.ContactId);
                                    await applicationDbContext.CrmMstContactBook.UpdateOneAsync(session, filterContactBook,
                                        updateContactBook,
                                        cancellationToken: cancellationToken);
                                }
                                await session.CommitTransactionAsync(cancellationToken);
                                return new ApiResponse<string>(contact.ContactId.ToString(),"SAVE",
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
                            return new ApiResponse<string>(contact.ContactId?.ToString()!,"CONTACT-FOUND","Duplicate contact","CONTACT-FOUND");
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
