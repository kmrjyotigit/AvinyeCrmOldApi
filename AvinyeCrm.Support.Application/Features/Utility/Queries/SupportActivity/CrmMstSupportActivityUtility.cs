using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.SupportActivity;

public class CrmMstSupportActivityUtility
{
    public string? GetSupportActivityAcordingMasterId(string masterSupportActivityId,ICrMDbContext applicationDbContext)
    {
        string? activityName = applicationDbContext.CrmMstSupportActivity
               .Find(x => x.SupportActivityId == masterSupportActivityId).FirstOrDefault().SupportActivity?.ToString();

        return activityName;
    }


}
