using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.Industry;

public class CrmMstIndustryUtility
{
    public string? GetIndustry(string industryId,ICrMDbContext applicationDbContext)
    {
        string? Industry = applicationDbContext.CrmMstIndustry
               .Find(x => x.IndustryId == industryId).FirstOrDefault().Industry;
        if (Industry != null)
        {
            return Industry.ToString();
        }
        else
        {
            return null;
        }
    }
}
