using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationCategory;

public class CrmMstOrganizationCategoryUtility
{
    public string? GetOrganizationCategoery(string organizationCategoryId,ICrMDbContext applicationDbContext)
    {
        var organizationType = applicationDbContext.CrmMstOrganizationCategory
            .Find(x => x.OrganizationCategoryId == organizationCategoryId).FirstOrDefault().OrganizationCategory?.ToString();


        return organizationType;
    }
}
