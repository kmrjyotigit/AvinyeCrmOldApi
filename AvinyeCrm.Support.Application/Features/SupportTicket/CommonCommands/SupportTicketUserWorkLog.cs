using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonCommands
{
    public class SupportTicketUserWorkLogCommand
    {
        public async Task<string> SupportTicketUserWorkLogTicketOpen(ICrMDbContext applicationDbContext,
            IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails,
            string TicketId)
        {
            try
            {
              var  checkOpenStatus=applicationDbContext.UserTicketWorkLogActivity.AsQueryable().Where(x=>x.TicketId==TicketId && x.CurrentStatus=="OPEN").Select(x=> new{x.SessionId,x.UserId,x.WorkLogUniqId,x.CurrentStatus}).FirstOrDefault();
              if (checkOpenStatus == null)
              {
                  var filter = Builders<UserTicketWorkLogActivity>.Filter.And(
                      Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.UserId, systemSessionDetails.UserId),
                      Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.CurrentStatus,"OPEN")
                  );
                  var updateTicket = Builders<UserTicketWorkLogActivity>.Update
                      .Set(x => x.WorkActivityEndDateTime, DateTime.Now)
                      .Set(x => x.CurrentStatus,"CLOSED")
                      .Set(x => x.CloseMode, "ACTIVITY_SYSTEM_CLOSE");
                  var results = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(filter, updateTicket, cancellationToken: cancellationToken);

                  string  workLogUniqId = Guid.NewGuid().ToString();
                  UserTicketWorkLogActivity userTicketWorkLogActivity = new UserTicketWorkLogActivity();
                  userTicketWorkLogActivity.WorkLogUniqId = workLogUniqId;
                  userTicketWorkLogActivity.UserId = systemSessionDetails.UserId;
                  userTicketWorkLogActivity.TicketId = TicketId;
                  userTicketWorkLogActivity.WorkActivityStartDateTime = DateTime.Now;
                  userTicketWorkLogActivity.SessionId = systemSessionDetails.SessionId;
                  userTicketWorkLogActivity.CurrentStatus = "OPEN";
                  await applicationDbContext.UserTicketWorkLogActivity.InsertOneAsync(session,
                      userTicketWorkLogActivity,
                      cancellationToken: cancellationToken);
                  return workLogUniqId;
              }
              else
              {
                  // if (checkOpenStatus.SessionId == systemSessionDetails.SessionId &&
                  //     checkOpenStatus.UserId == systemSessionDetails.UserId && checkOpenStatus.CurrentStatus == "OPEN")
                  // {
                      return checkOpenStatus.WorkLogUniqId;
                  // }
                  // else
                  // {
                  //     return "TICKET_ALL_READY_OPEN";
                  // }

              }


            }
            catch (Exception e)
            {
              return e.Message;
            }
        }
        public async Task<string> SupportTicketUserWorkLogTicketActivity(ICrMDbContext applicationDbContext,
            IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails,
            string workLogUniqId, string ticketId,string activityTypeCode,string activityStatusCode,string activityCategory,string contactBookId,string contactPersonId,string organizationId,string childOrganizationId,string activityId)
        {
            try
            {
                if (activityCategory == "SHORT_ACTIVITY")
                {
                    UserTicketWorkLogActivityDetail userTicketWorkLogActivityDetail =
                        new UserTicketWorkLogActivityDetail();
                    userTicketWorkLogActivityDetail.ActivityWorkLogUniqId = workLogUniqId;
                    userTicketWorkLogActivityDetail.ActivityUserId = systemSessionDetails.UserId;
                    userTicketWorkLogActivityDetail.ActivityTicketId = ticketId;
                    userTicketWorkLogActivityDetail.ActivityTypeCode = activityTypeCode;
                    userTicketWorkLogActivityDetail.ActivitySessionId = systemSessionDetails.SessionId;
                    userTicketWorkLogActivityDetail.ActivityStatusCode = activityStatusCode;
                    userTicketWorkLogActivityDetail.ActivityContactBookId = contactBookId;
                    userTicketWorkLogActivityDetail.ActivityContactPersonId = contactPersonId;
                    userTicketWorkLogActivityDetail.ActivityOrganizationId = organizationId;
                    userTicketWorkLogActivityDetail.ActivityChildOrganizationId = childOrganizationId;
                    userTicketWorkLogActivityDetail.ActivityActivityId = activityId;
                    var filter = Builders<UserTicketWorkLogActivity>.Filter.And(
                        Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.TicketId, ticketId),
                        Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.WorkLogUniqId, workLogUniqId)
                    );
                    var updateInitialize = Builders<UserTicketWorkLogActivity>.Update
                        .Set(x => x.ActivityDetail, new List<UserTicketWorkLogActivityDetail>());

                    var resultInitialize = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(
                        filter & Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.ActivityDetail, null),
                        updateInitialize
                    );
                    var updatePush = Builders<UserTicketWorkLogActivity>.Update
                        .Push(x => x.ActivityDetail, userTicketWorkLogActivityDetail);
                    var resultPush = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(filter, updatePush);
                    var updateTicket = Builders<UserTicketWorkLogActivity>.Update
                        .Set(x => x.ContactBookId, contactBookId)
                        .Set(x => x.ContactPersonId, contactPersonId)
                        .Set(x => x.OrganizationId, organizationId)
                        .Set(x => x.ChildOrganizationId, childOrganizationId)
                        .Set(x => x.WorkActivityEndDateTime, DateTime.Now)
                        .Set(x => x.CurrentStatus,"CLOSED")
                        .Set(x => x.CloseMode, "SHORT_ACTIVITY_CLOSE");
                    var results = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(filter, updateTicket, cancellationToken: cancellationToken);
                }
                else if (activityCategory == "PROBLEM_DETAILS")
                {
                    UserTicketWorkLogActivityDetail userTicketWorkLogActivityDetail =
                        new UserTicketWorkLogActivityDetail();
                    userTicketWorkLogActivityDetail.ActivityWorkLogUniqId = workLogUniqId;
                    userTicketWorkLogActivityDetail.ActivityUserId = systemSessionDetails.UserId;
                    userTicketWorkLogActivityDetail.ActivityTicketId = ticketId;
                    userTicketWorkLogActivityDetail.ActivityTypeCode = activityTypeCode;
                    userTicketWorkLogActivityDetail.ActivitySessionId = systemSessionDetails.SessionId;
                    userTicketWorkLogActivityDetail.ActivityStatusCode = activityStatusCode;
                    userTicketWorkLogActivityDetail.ActivityContactBookId = contactBookId;
                    userTicketWorkLogActivityDetail.ActivityContactPersonId = contactPersonId;
                    userTicketWorkLogActivityDetail.ActivityOrganizationId = organizationId;
                    userTicketWorkLogActivityDetail.ActivityChildOrganizationId = childOrganizationId;
                    userTicketWorkLogActivityDetail.ActivityActivityId = activityId;
                    var filter = Builders<UserTicketWorkLogActivity>.Filter.And(
                        Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.TicketId, ticketId),
                        Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.WorkLogUniqId, workLogUniqId)
                    );
                    var updateInitialize = Builders<UserTicketWorkLogActivity>.Update
                        .Set(x => x.ActivityDetail, new List<UserTicketWorkLogActivityDetail>());

                    var resultInitialize = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(
                        filter & Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.ActivityDetail, null),
                        updateInitialize
                    );
                    var updatePush = Builders<UserTicketWorkLogActivity>.Update
                        .Push(x => x.ActivityDetail, userTicketWorkLogActivityDetail);
                    var resultPush = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(filter, updatePush);
                }
                else if (activityCategory == "CLOSE_ACTIVITY")
                {
                    var filter = Builders<UserTicketWorkLogActivity>.Filter.And(
                        Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.TicketId, ticketId),
                        Builders<UserTicketWorkLogActivity>.Filter.Eq(x => x.WorkLogUniqId, workLogUniqId)
                    );
                    var updateTicket = Builders<UserTicketWorkLogActivity>.Update
                        .Set(x => x.ContactBookId, contactBookId)
                        .Set(x => x.ContactPersonId, contactPersonId)
                        .Set(x => x.OrganizationId, organizationId)
                        .Set(x => x.ChildOrganizationId, childOrganizationId)
                        .Set(x => x.WorkActivityEndDateTime, DateTime.Now)
                        .Set(x => x.CurrentStatus,"CLOSED")
                        .Set(x => x.CloseMode, "ACTIVITY_CLOSE");
                    var results = await applicationDbContext.UserTicketWorkLogActivity.UpdateOneAsync(filter, updateTicket, cancellationToken: cancellationToken);
                }
                return "SUCCESS";
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }

// public class SupportTicketUserWorkLogCommand
    // {
    //     public async Task<string> TicketWorkLog(
    //         ICrMDbContext applicationDbContext,
    //         IClientSessionHandle session,
    //         CancellationToken cancellationToken,
    //         SystemSessionDetail systemSessionDetails,
    //         string userId,
    //         string activityType,
    //         string ticketId,
    //         string activityStatusId,
    //         string activityTypeId,
    //         string ticketActivityStatusId,
    //         string ticketActivityTypeId
    //        )
    //     {
    //         try
    //         {
    //             var activitySessionId = applicationDbContext.UserWorkLog
    //                 .AsQueryable()
    //                 .Where(x => x.TicketId == ticketId && x.ActivityEndTme == null)
    //                 .Select(x => x.ActivitySessionId)
    //                 .FirstOrDefault();
    //
    //             if (activitySessionId == null)
    //             {
    //                // await UpdateTicketStatusAsync(applicationDbContext, session, ticketId, userId, cancellationToken);
    //                 await CreateNewWorkLogEntryAsync(applicationDbContext, session, userId, activityType, ticketId, activityStatusId, activityTypeId, ticketActivityStatusId, ticketActivityTypeId, systemSessionDetails, cancellationToken);
    //             }
    //             else
    //             {
    //                 await UpdateExistingWorkLogEntryAsync(applicationDbContext, session, activitySessionId, activityStatusId, activityTypeId, ticketActivityStatusId, ticketActivityTypeId, systemSessionDetails, cancellationToken);
    //                // await ResetTicketStatusAsync(applicationDbContext, session, ticketId, userId, cancellationToken);
    //             }
    //
    //             return "OK";
    //         }
    //         catch (Exception)
    //         {
    //             return null;
    //         }
    //     }
    //
    //     private async Task UpdateTicketStatusAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string ticketId, string userId, CancellationToken cancellationToken)
    //     {
    //         if (!string.IsNullOrEmpty(ticketId))
    //         {
    //             var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
    //             var update = Builders<CrmSupportTicketEntity>.Update
    //                 .Set(x => x.TicketCurrentWorkingStatus, "WORKING")
    //                 .Set(x => x.TicketCurrentWorkingDateTimeStart, DateTime.Now)
    //                 .Set(x => x.TicketCurrentWorkingBy, userId);
    //
    //             await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
    //         }
    //     }
    //
    //     private async Task CreateNewWorkLogEntryAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string userId, string activityType, string ticketId, string activityStatusId, string activityTypeId, string ticketActivityStatusId, string ticketActivityTypeId, SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
    //     {
    //         var ticketLogSessionId = Guid.NewGuid().ToString();
    //         var userWorkLog = new UserWorkLogEntity
    //         {
    //             UserId = userId,
    //             ActivityType = activityType,
    //             ActivityStartTime = DateTime.Now,
    //             TicketId = ticketId,
    //             StartActivityStatusId = activityStatusId,
    //             StartActivityTypeId = activityTypeId,
    //             StartTicketActivityStatusId = ticketActivityStatusId,
    //             StartTicketActivityTypeId = ticketActivityTypeId,
    //             ActivitySessionId = ticketLogSessionId,
    //             CreatedBy = systemSessionDetails.UserId,
    //             CreatedOn = DateTime.Now,
    //             CompanyCode = systemSessionDetails.CompanyCode,
    //             LocationCode = systemSessionDetails.LocationCode,
    //             BranchCode = systemSessionDetails.BranchCode,
    //             NodeCode = systemSessionDetails.NodeCode,
    //             SessionId = systemSessionDetails.SessionId,
    //             FinancialYearId = systemSessionDetails.FinancialYearId
    //         };
    //
    //         await applicationDbContext.UserWorkLog.InsertOneAsync(session, userWorkLog, cancellationToken: cancellationToken);
    //     }
    //
    //     public async Task UpdateExistingWorkLogEntryAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string activitySessionId, string activityStatusId, string activityTypeId, string ticketActivityStatusId, string ticketActivityTypeId, SystemSessionDetail systemSessionDetails, CancellationToken cancellationToken)
    //     {
    //         var filter = Builders<UserWorkLogEntity>.Filter.Eq(x => x.ActivitySessionId, activitySessionId);
    //         var update = Builders<UserWorkLogEntity>.Update
    //             .Set(x => x.EndActivityStatusId, activityStatusId)
    //             .Set(x => x.EndActivityTypeId, activityTypeId)
    //             .Set(x => x.EndTicketActivityStatusId, ticketActivityStatusId)
    //             .Set(x => x.EndTicketActivityTypeId, ticketActivityTypeId)
    //             .Set(x => x.ActivityEndTme, DateTime.Now)
    //             .Set(x => x.LastModifiedBy, systemSessionDetails.UserId)
    //             .Set(x => x.LastModifiedOn, DateTime.Now);
    //
    //         await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
    //     }
    //
    //     private async Task ResetTicketStatusAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, string ticketId, string userId, CancellationToken cancellationToken)
    //     {
    //         if (!string.IsNullOrEmpty(ticketId))
    //         {
    //             var filter = Builders<CrmSupportTicketEntity>.Filter.Eq(x => x.TicketId, ticketId);
    //             var update = Builders<CrmSupportTicketEntity>.Update
    //                 .Set(x => x.TicketCurrentWorkingStatus, null)
    //                 .Set(x => x.TicketCurrentWorkingDateTimeEnd, DateTime.Now)
    //                 .Set(x => x.TicketCurrentWorkingBy, userId);
    //
    //             await applicationDbContext.CrmSupportTicket.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
    //         }
    //     }
    //
    //     public async Task UpdateExistingWorkLogOutAsync(ICrMDbContext applicationDbContext, IClientSessionHandle session, CancellationToken cancellationToken, SystemSessionDetail systemSessionDetails)
    //     {
    //         if (!string.IsNullOrEmpty(systemSessionDetails.SessionId))
    //         {
    //             var filter = Builders<UserWorkLogEntity>.Filter.Eq(x => x.SessionId, systemSessionDetails.SessionId);
    //             var update = Builders<UserWorkLogEntity>.Update
    //                 .Set(x => x.ActivityEndTme, DateTime.Now)
    //                 .Set(x => x.EndActivityStatusId, "WORK_END")
    //                 .Set(x => x.EndActivityTypeId, "LOG_OUT");
    //
    //             await applicationDbContext.UserWorkLog.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
    //         }
    //     }
    // }
}
