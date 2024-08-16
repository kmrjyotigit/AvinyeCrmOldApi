using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Entity.Schedule;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace AvinyeCrm.Support.Application.Features.Utility.MessageSettings.MessageRequest
{
    public class MessageRequestCommand
    {
        public void CreateMessageRequest(ICrMDbContext applicationDbContext,string contactBookId,string ticketId,string activityTypeId,string activityStatusId,string communicationDetail,string communicationType,string scheduleCreateBy,IClientSessionHandle session,CancellationToken cancellationToken)
        {
            var contactBookDetail = applicationDbContext.CrmMstContactBook
                .AsQueryable().FirstOrDefault(x => x.ContactBookId == contactBookId);
            if (contactBookDetail != null)
            {
                CrmCommunicationScheduleEntity crmCommunicationScheduleEntity = new CrmCommunicationScheduleEntity
                {
                    ContactBookId = contactBookDetail.ContactBookId ?? string.Empty,
                    ContactId = contactBookDetail.ContactPersonId ?? string.Empty,
                    LedgerId = contactBookDetail.LedgerId ?? string.Empty,
                    OrganizationId = contactBookDetail.OrganizationId ?? string.Empty,
                    TicketId = ticketId ?? string.Empty,
                    ActivityTypeId = activityTypeId,
                    ActivityStatusId = activityStatusId,
                    CommunicationDetail = communicationDetail,
                    CommunicationType = communicationType,
                    ScheduleCreateBy = scheduleCreateBy,
                    ScheduleCreateDate = DateTime.Now,
                    ScheduleStatus = "Pending",
                    ScheduleCompletedDate = null
                };
                applicationDbContext.CrmCommunicationSchedule.InsertOne(session,crmCommunicationScheduleEntity, cancellationToken: cancellationToken);
            }
        }


    }
}
