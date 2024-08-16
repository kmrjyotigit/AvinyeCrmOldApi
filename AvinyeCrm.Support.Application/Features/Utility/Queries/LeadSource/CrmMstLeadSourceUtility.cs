using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.LeadSource;

public class CrmMstLeadSourceUtility
{
    public string? GetLeadSourceName(string leadSourceId,ICrMDbContext applicationDbContext)
    {
        var leadSourceName = applicationDbContext.CrmMstLeadSource
            .Find(x => x.LeadSourceId == leadSourceId).FirstOrDefault().LeadSource?.ToString();

        return leadSourceName;
    }
}
