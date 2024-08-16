using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Support.ServiceAndSale.Software.SupportActivity.Commands
{
    public class SupportActivityCommand
    {
        public async Task<string> CreateSupportActivity(ICrMDbContext applicationDbContext,string ticketId,string contactRefId,string contactRefType,IClientSessionHandle session,CancellationToken cancellationToken,string sessionId,string lastActivityStatusId,string lastActivityTypeId,SystemSessionDetail systemSessionDetail,string ticketTransferSystemCode,string lastActivitySessionId, string ticketTransferReason="")
        {
            try
            {
                switch (contactRefType)
                {
                    case "CONTACT_NO":
                    {
                        var contactStatus = await applicationDbContext.CrmMstContactBook
                            .Find(x => x.CommunicationDetail == contactRefId)
                            .FirstOrDefaultAsync(cancellationToken);
                        break;
                    }
                    case "CONTACT_ID":
                    {
                        var contactStatus = await applicationDbContext.CrmMstContactBook
                            .Find(x => x.ContactPersonId == contactRefId)
                            .FirstOrDefaultAsync(cancellationToken);
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public SupportActivity(string ticketId,string lastActivityStatusId,string lastActivityTypeId,string contactBookId)
        {
            var activityId = Guid.NewGuid().ToString();
            var activity = new CrmActivityEntity
            {
                ActivityId = activityId,
                TicketId = ticketId,
                LastActivityStatusId = "WORK_PENDING",
                LastActivityTypeId = "NOT_ASSIGN",
                ContactBookId = contactBookId,
                OrganizationId = contactStatus?.OrganizationId,
                ContactPersonId = contactStatus?.ContactPersonId,
                OrganizationName = contactStatus?.OrganizationName,
                ContactPersonName = contactStatus?.ContactPersonName,
                ContactNo = mobileNo,
                ActivitySourceId = "7ae26c34-5768-4dd5-79a3-725ea0281abc",
                LastActivityDateTime = DateTime.Now,
                CreatedBy = createdBy,
                CreatedOn = DateTime.Now,
                ChildOrganizationId = null,
            };
            await applicationDbContext.CrmActivity.InsertOneAsync(session, activity, cancellationToken: cancellationToken);
            return activityId;
        }
    }
}


