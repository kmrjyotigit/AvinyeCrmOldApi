using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Queries.login
{
    public class UserLoginQuery : IRequest<ApiResponse<UserSessionDetailDto>>
    {
        public string? CompanyCode { get; set; }
        public string? LocationCode { get; set; }
        public string?BranchCode { get; set; }
        public string?NodeCode { get; set; }
        public string?FinancialYearId { get; set; }
        public string?IpAddress { get; set; }
        public string?Longitude { get; set; }
        public string?Latitude { get; set; }
        public required string LoginId { get; set; }
        public required string Password { get; set; }
        internal class UserLoginQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<UserLoginQuery,ApiResponse<UserSessionDetailDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<UserSessionDetailDto>> Handle(UserLoginQuery request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
               // var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
               // var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_TICKET");
               // session.StartTransaction();
                UserSessionDetailDto userSessionDetailDto = new UserSessionDetailDto();
                try
                {
                   // session.StartTransaction();
                    var userDetail = applicationDbContext.MstSystemUser
                        .AsQueryable().First(x => x.LoginId == request.LoginId && x.LoginPassword == request.Password);
                    if (!string.IsNullOrEmpty(userDetail.UserId))
                    {
                        var checkSession = applicationDbContext.UserSessionManagement.AsQueryable().Where(x => x.UserId==userDetail.UserId).OrderByDescending(x=>x.SessionCreateDateTime).FirstOrDefault();
                        if (checkSession?.SessionIsActive == "ACTIVE")
                        {
                            var filterSession =
                                Builders<UserSessionManagementEntity>.Filter.Eq(x => x.UserId, userDetail.UserId);
                            var updateSession = Builders<UserSessionManagementEntity>.Update
                                .Set(x => x.SessionAbandonStatus, "SYSTEM_LOGIN_ABANDON")
                                .Set(x => x.SessionIsActive, "DE_ACTIVE")
                                .Set(x => x.SessionEndDateTime, DateTime.Now);
                            await applicationDbContext.UserSessionManagement.UpdateOneAsync( filterSession,
                                updateSession,
                                cancellationToken: cancellationToken);
                        }

                        string sessionId = string.Empty;
                        sessionId = Guid.NewGuid().ToString();
                        UserSessionManagementEntity userSessionManagement = new UserSessionManagementEntity();
                        userSessionManagement.UserId = userDetail.UserId;
                        userSessionManagement.SessionId = sessionId.ToString();
                        userSessionManagement.CompanyCode = request.CompanyCode;
                        userSessionManagement.LocationCode = request.LocationCode;
                        userSessionManagement.BranchCode = request.BranchCode;
                        userSessionManagement.NodeCode = request.NodeCode;
                        userSessionManagement.FinancialYearId = request.FinancialYearId;
                        userSessionManagement.SessionToken = "";
                        userSessionManagement.SessionLife = DateTime.Now.AddHours(72);
                        userSessionManagement.IpAddress = request.IpAddress;
                        userSessionManagement.Longitude = request.Longitude;
                        userSessionManagement.Latitude = request.Latitude;
                        userSessionManagement.SessionCreateDateTime = DateTime.Now;
                        userSessionManagement.SessionIsActive = "ACTIVE";
                        await applicationDbContext.UserSessionManagement.InsertOneAsync(
                            userSessionManagement,
                            cancellationToken: cancellationToken);
                        userSessionDetailDto.UserId = userDetail.UserId;
                        userSessionDetailDto.LoginStatus = "SUCCESS";
                        userSessionDetailDto.ProfileName = userDetail.FirstName;
                        userSessionDetailDto.SessionToken = "";
                        userSessionDetailDto.SessionId = sessionId.ToString();
                        userSessionDetailDto.TicketAllotmentMode = userDetail.TicketAllotmentMode;
                        userSessionDetailDto.NewTicketStatus = userDetail.NewTicketStatus;
                        UserWorkLogEntity userWorkLog = new UserWorkLogEntity();
                        userWorkLog.UserId = userDetail.UserId;
                        userWorkLog.ActivityType = "LOGIN";
                        userWorkLog.ActivityStartTime = DateTime.Now;
                        userWorkLog.TicketId = null;
                        userWorkLog.StartActivityStatusId = "LOGIN";
                        userWorkLog.StartActivityTypeId = "LOGIN";
                        userWorkLog.ActivitySessionId = sessionId.ToString();
                        await applicationDbContext.UserWorkLog.InsertOneAsync( userWorkLog,
                            cancellationToken: cancellationToken);
                       // await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<UserSessionDetailDto>(userSessionDetailDto,"SUCCESS",
                            "Session All ready is Active", "SUCCESS");
                    }
                    else
                    {
                        return new ApiResponse<UserSessionDetailDto>(null,"LOGIN_FAILED",
                            "User id or password is wrong", "LOGIN_FAILED");
                    }
                }
                catch (Exception ex)
                {
                    return new ApiResponse<UserSessionDetailDto>(null,"LOGIN_FAILED",
                        "Something is wrong <b>Please Contact Service Provider</b>"+"------"+ex.Message, "LOGIN_FAILED");

                }
            }
        }
    }
}
