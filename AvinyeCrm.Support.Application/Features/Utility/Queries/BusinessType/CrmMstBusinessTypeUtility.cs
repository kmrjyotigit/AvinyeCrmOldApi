using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.BusinessType
{
    public class CrmMstBusinessTypeUtility
    {
        public string? GetBusinessTypeName(string businessTypeId,ICrMDbContext applicationDbContext)
        {
            var professionName = applicationDbContext.CrmMstBusinessType
                    .Find(x => x.BusinessTypeId == businessTypeId).FirstOrDefault().BusinessType?.ToString();
            return professionName;
        }
    }
}
