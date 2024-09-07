using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class SupportTicketAddActivityCommand
    {
        public async Task<string> CreateActivity(
            ICrMDbContext applicationDbContext,
            string contactBookReferenceId,
            string contactBookReferenceType,
            string ticketId,
            string lastActivityStatusId,
            string lastActivityTypeId,
            string activitySourceId,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetails,
            string lastActivityReason="",
            string activityRemarks="",
            string activityId="")
        {
            if (string.IsNullOrEmpty(activityId))
            {
                activityId = Guid.NewGuid().ToString();
            }


            var contactStatusQuery = applicationDbContext.CrmMstContactBook.AsQueryable();

            var contactStatus = string.Equals(contactBookReferenceType, "MOBILE_NO", StringComparison.CurrentCultureIgnoreCase)
                ? contactStatusQuery.Where(x => x.CommunicationDetail == contactBookReferenceId)
                                    .Select(x => new { x.OrganizationId, x.ContactPersonId, x.OrganizationName, x.ContactPersonName })
                                    .FirstOrDefault()
                : contactStatusQuery.Where(x => x.ContactBookId == contactBookReferenceId)
                                    .Select(x => new { x.OrganizationId, x.ContactPersonId, x.OrganizationName, x.ContactPersonName })
                                    .FirstOrDefault();

            var activity = new CrmActivityEntity
            {
                ActivityId = activityId,
                TicketId = ticketId,
                LastActivityStatusId = lastActivityStatusId,
                LastActivityTypeId = lastActivityTypeId,
                ContactBookId = contactBookReferenceId,
                OrganizationId = contactStatus?.OrganizationId,
                ContactPersonId = contactStatus?.ContactPersonId,
                OrganizationName = contactStatus?.OrganizationName,
                ContactPersonName = contactStatus?.ContactPersonName,
                ActivitySourceId = activitySourceId,
                LastActivityDateTime = DateTime.Now,
                CreatedBy = systemSessionDetails.UserId,
                CreatedOn = DateTime.Now,
                ContactNo = null,
                ChildOrganizationId = null,
                CompanyCode = systemSessionDetails.CompanyCode,
                LocationCode = systemSessionDetails.LocationCode,
                BranchCode = systemSessionDetails.BranchCode,
                NodeCode = systemSessionDetails.NodeCode,
                SessionId = systemSessionDetails.SessionId,
                ActivityRemarks = activityRemarks,
                LastActivityReason = lastActivityReason

            };

            await applicationDbContext.CrmActivity.InsertOneAsync(session, activity, cancellationToken: cancellationToken);

            return activityId;
        }
    }
}
