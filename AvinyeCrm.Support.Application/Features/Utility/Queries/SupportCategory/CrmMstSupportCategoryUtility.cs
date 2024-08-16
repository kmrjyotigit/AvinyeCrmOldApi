using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.SupportCategory;

public class CrmMstSupportCategoryUtility
{
    public string? GetSupportCategoryName(string masterSupportCategoryId,ICrMDbContext applicationDbContext)
    {
        string? professionName;
        if (!string.IsNullOrEmpty(masterSupportCategoryId))
        {
           professionName = applicationDbContext.CrmMstSupportCategory
                .Find(x => x.MasterSupportCategoryId == masterSupportCategoryId).FirstOrDefault().SupportCategory?.ToString();
        }
        else
        {
            professionName = "Primary";

        }

        return professionName;
    }
    public string? GetSupportCategoryNameAcordingCategryId(string supportCategoryId,ICrMDbContext applicationDbContext)
    {
        string? professionName;
        if (!string.IsNullOrEmpty(supportCategoryId))
        {
            professionName = applicationDbContext.CrmMstSupportCategory
                .Find(x => x.SupportCategoryId == supportCategoryId).FirstOrDefault().SupportCategory?.ToString();
        }
        else
        {
            professionName = "Primary";

        }

        return professionName;
    }
}
