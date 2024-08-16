using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.OrganizationType;

public class CrmMstOrganizationTypeUtility
{
    public string? GetOrganizationTypeName(string organizationTypeId,ICrMDbContext applicationDbContext)
    {
        var organizationType = applicationDbContext.CrmMstOrganizationType
            .Find(x => x.organizationTypeId == organizationTypeId).FirstOrDefault().OrganizationType?.ToString();


        return organizationType;
    }
}
