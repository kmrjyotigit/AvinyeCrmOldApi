using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus
{
    public class CrmLastActivityStatusUtility
    {
        public string? GetLastActivityStatus(string? lastActivityStatusId,ICrMDbContext applicationDbContext)
        {
            var supportStatus = applicationDbContext.CrmMstSupportActivityStatus
                .Find(x => x.SupportStatusId == lastActivityStatusId).FirstOrDefault();
            if (supportStatus != null)
            {
                return supportStatus.SupportStatus;
            }
            else
            {
                return null;
            }
           
        }
    }
}
