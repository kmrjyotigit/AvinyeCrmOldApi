using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.LeadType;

public class CrmMstLeadTypeUtility
{
    public string? GetLeadTypeName(string leadTypeId,ICrMDbContext applicationDbContext)
    {
        var leadType = applicationDbContext.CrmMstLeadType
            .Find(x => x.LeadTypeId == leadTypeId).FirstOrDefault().LeadType?.ToString();
        return leadType;
    }
}
