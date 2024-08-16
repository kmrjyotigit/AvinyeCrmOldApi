using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.Create
{
    public class CreateOrganizationCommand : IRequest<ApiResponse<string>>
    {
        public string? OrganizationName { get; set; }
        public string? OfflineId { get; set; }
        public string? CountCode { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? TicketId { get; set; }
        public string?OrganizationLicenceNo { get; set; }
        public string?OrganizationBranchCode { get; set; }
        public string? Location { get; set; }
        public string? PinCode { get; set; }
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
        public string OrganizationId = Guid.NewGuid().ToString();
        internal class CreateOrganizationCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateOrganizationCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var organizationCollection = await applicationDbContext.CrmMstOrganization.AsQueryable().Where(x => request.PrimaryMobileNo != null && x.PrimaryMobileNo != null && x.PrimaryMobileNo.ToLower() == request.PrimaryMobileNo.ToLower()).FirstOrDefaultAsync(cancellationToken: cancellationToken);
                    if (organizationCollection == null)
                    {
                        var organization = mapper.Map<CrmMstOrganizationEntity>(request);
                        await applicationDbContext.CrmMstOrganization.InsertOneAsync(session, organization,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        if (organization.OrganizationId != null)
                        {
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
                                  var filterContactBook = Builders<CrmMstContactBookEntity>.Filter
                                      .Eq(x => x.TicketId, request.TicketId);
                                  var updateContactBook =
                                      Builders<CrmMstContactBookEntity>.Update.Set(x =>
                                          x.OrganizationId, request.OrganizationId);
                                  await applicationDbContext.CrmMstContactBook.UpdateOneAsync(session, filterContactBook,
                                      updateContactBook,
                                      cancellationToken: cancellationToken);
                              }
                              return new ApiResponse<string>(request.OrganizationId,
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
                        return new ApiResponse<string>(request.OrganizationId, "CONTACT-FOUND");
                    }
                    return null;
                }
                catch (Exception ex)
                {
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
