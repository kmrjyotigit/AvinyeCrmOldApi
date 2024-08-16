using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.ContactGroup
{
    public class CrmMstContactGroupUtility
    {
        public string? GetContactGroupName(string contactGroupId,ICrMDbContext applicationDbContext)
        {
            var professionName = applicationDbContext.CrmMstContactGroup
                    .Find(x => x.ContactGroupId == contactGroupId).FirstOrDefault().ContactGroup?.ToString();


            return professionName;
        }
    }
}
