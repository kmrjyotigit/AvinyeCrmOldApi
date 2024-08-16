using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.SystemSettings
{
    public class SystemSettingsSessionCheckUtility
    {
        public SystemSessionDetail CheckSystemSession(ICrMDbContext applicationDbContext, string userId,
            string sessionId)
        {
            SystemSessionDetail systemSessionDetails =new SystemSessionDetail();
            var systemSessionDetail = applicationDbContext.UserSessionManagement
                .AsQueryable().FirstOrDefault(x => x.SessionId == sessionId && x.UserId == userId && x.SessionIsActive=="ACTIVE");
            if (systemSessionDetail != null)
            {
                systemSessionDetails.UserId = systemSessionDetail.UserId;
                systemSessionDetails.CompanyCode = systemSessionDetail.CompanyCode;
                systemSessionDetails.BranchCode = systemSessionDetail.BranchCode;
                systemSessionDetails.LocationCode = systemSessionDetail.LocationCode;
                systemSessionDetails.NodeCode = systemSessionDetail.NodeCode;
                systemSessionDetails.FinancialYearId=systemSessionDetail.FinancialYearId;
                systemSessionDetails.SessionId = systemSessionDetail.SessionId;
                return systemSessionDetails;
            }
            else
            {
                return null;
            }
        }
    }
}
