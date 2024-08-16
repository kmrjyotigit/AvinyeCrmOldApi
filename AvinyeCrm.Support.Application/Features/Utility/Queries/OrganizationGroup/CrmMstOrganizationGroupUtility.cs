using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationGroup;

public class CrmMstOrganizationGroupUtility
{
    public string? GetOrganizationGroup(string organizationGroupId,ICrMDbContext applicationDbContext)
    {
        var organizationType = applicationDbContext.CrmMstOrganizationGroup
            .Find(x => x.OrganizationGroupId == organizationGroupId).FirstOrDefault().OrganizationGroup?.ToString();


        return organizationType;
    }
}
