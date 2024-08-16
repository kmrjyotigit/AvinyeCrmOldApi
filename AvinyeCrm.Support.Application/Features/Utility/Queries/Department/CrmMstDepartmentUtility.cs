using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.Department;

public class CrmMstDepartmentUtility
{
    public string? GetDepartmentName(string departmentId,ICrMDbContext applicationDbContext)
    {
        string? Department = applicationDbContext.CrmMstDepartment
               .Find(x => x.DepartmentId == departmentId).FirstOrDefault().Department;
        if (Department != null)
        {
            return Department.ToString();
        }
        else
        {
            return null;
        }
    }
}
