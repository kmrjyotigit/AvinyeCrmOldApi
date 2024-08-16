using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.SupportChildCategory;

public class CrmMstSupportChildCategoryUtility
{
    public string? GetSupportCategoryName(string masterSupportChildCategoryId,ICrMDbContext applicationDbContext)
    {
        string? professionName;
        if (!string.IsNullOrEmpty(masterSupportChildCategoryId))
        {
           professionName = applicationDbContext.CrmMstSupportChildCategory
                .Find(x => x.MasterSupportChildCategoryId == masterSupportChildCategoryId).FirstOrDefault().SupportChildCategory?.ToString();
        }
        else
        {
            professionName = "Primary";

        }

        return professionName;
    }
}
