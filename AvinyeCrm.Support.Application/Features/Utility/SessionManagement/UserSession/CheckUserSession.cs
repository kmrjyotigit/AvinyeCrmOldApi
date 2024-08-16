using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
public class CheckUserSession
{
    public SystemSessionDetail CheckUserSystemSession(ICrMDbContext applicationDbContext, string userId, string sessionId)
    {
        var systemSessionDetail = applicationDbContext.UserSessionManagement
            .AsQueryable().FirstOrDefault(x => x.SessionId == sessionId
                                               && x.UserId == userId
                                               && x.SessionIsActive == "ACTIVE");

        if (systemSessionDetail != null)
        {
            var systemSessionDetails = MapToSystemSessionDetail(systemSessionDetail);
            return systemSessionDetails;
        }

        return null;
    }

    private SystemSessionDetail MapToSystemSessionDetail(UserSessionManagementEntity systemSessionDetail)
    {
        SystemSessionDetail systemSessionDetails = new SystemSessionDetail
        {
            UserId = systemSessionDetail.UserId,
            CompanyCode = systemSessionDetail.CompanyCode,
            BranchCode = systemSessionDetail.BranchCode,
            LocationCode = systemSessionDetail.LocationCode,
            NodeCode = systemSessionDetail.NodeCode,
            FinancialYearId = systemSessionDetail.FinancialYearId,
            SessionId = systemSessionDetail.SessionId
        };
        return systemSessionDetails;
    }
}
