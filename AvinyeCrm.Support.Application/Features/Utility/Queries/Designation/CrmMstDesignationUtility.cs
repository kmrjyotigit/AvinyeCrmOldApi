using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.Designation;

public class CrmMstDesignationUtility
{
    public string? GetDesignationName(string departmentId,ICrMDbContext applicationDbContext)
    {
        string? designation = applicationDbContext.CrmMstDesignation
               .Find(x => x.DesignationId == departmentId).FirstOrDefault().Designation;
        if (designation != null)
        {
            return designation.ToString();
        }
        else
        {
            return null;
        }

    }
}
