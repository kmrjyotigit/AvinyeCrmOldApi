using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;

public class CrmMstOrganizationUtility
{
    public string? GetOrganizationName(string? organizationId,ICrMDbContext applicationDbContext)
    {
        if (!string.IsNullOrEmpty(organizationId))
        {
            var organizationName = applicationDbContext.CrmMstOrganization
                .Find(x => x.OrganizationId == organizationId).FirstOrDefault().OrganizationName;
            return organizationName ?? null;
        }
        else
        {
            return null;
        }

    }


}
