using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;
using ZstdSharp.Unsafe;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class TakeBreakActivityCommand
    {
        public async Task<string> TicketWorkLog(
            ICrMDbContext applicationDbContext,
            IClientSessionHandle session,
            CancellationToken cancellationToken,
            SystemSessionDetail systemSessionDetails,
            string userId,
            string activityType
           )
        {
            try
            {
                var activitySessionId = applicationDbContext.UserWorkLog
                    .AsQueryable()
                    .Where(x => x.ActivityType == activityType && x.ActivityEndTme == null)
                    .Select(x => x.ActivitySessionId)
                    .FirstOrDefault();

                if (activitySessionId == null)
                {
                   // await UpdateTicketStatusAsync(applicationDbContext, session, ticketId, userId, cancellationToken);
                    await CreateNewWorkLogEntryAsync(applicationDbContext, session, userId, activityType, systemSessionDetails, cancellationToken);
                }
                else
                {
                    await UpdateExistingWorkLogEntryAsync(applicationDbContext, session,userId, activitySessionId, systemSessionDetails, cancellationToken);
                   // await ResetTicketStatusAsync(applicationDbContext, session, ticketId, userId, cancellationToken);
                }

                return "OK";
            }
            catch (Exception)
            {
                return null;
            }
        }


        private async Task CreateNewWorkLogEntryAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string userId, string activityType, SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
        {
            var ticketLogSessionId = Guid.NewGuid().ToString();
            var userWorkLog = new UserWorkLogEntity
            {
                UserId = userId,
                ActivityType = activityType,
                ActivityStartTime = DateTime.Now,
                TicketId = null,
                StartActivityStatusId = "BREAK_START",
                StartActivityTypeId = activityType,

                ActivitySessionId = ticketLogSessionId,
                CreatedBy = systemSessionDetails.UserId,
                CreatedOn = DateTime.Now,
                CompanyCode = systemSessionDetails.CompanyCode,
                LocationCode = systemSessionDetails.LocationCode,
                BranchCode = systemSessionDetails.BranchCode,
                NodeCode = systemSessionDetails.NodeCode,
                SessionId = systemSessionDetails.SessionId,
                FinancialYearId = systemSessionDetails.FinancialYearId
            };

            await applicationDbContext.UserWorkLog.InsertOneAsync(session, userWorkLog, cancellationToken: cancellationToken);
        }

        public async Task UpdateExistingWorkLogEntryAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string activitySessionId,  string activityTypeId, SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
        {
            var filter = Builders<UserWorkLogEntity>.Filter.Eq(x => x.ActivitySessionId, activitySessionId);
            var update = Builders<UserWorkLogEntity>.Update
                .Set(x => x.EndActivityStatusId, "BREAK_END")
                .Set(x => x.EndActivityTypeId, activityTypeId)
                .Set(x => x.ActivityEndTme, DateTime.Now)
                .Set(x => x.LastModifiedBy, systemSessionDetails.UserId)
                .Set(x => x.LastModifiedOn, DateTime.Now);

            await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }


    }
}
