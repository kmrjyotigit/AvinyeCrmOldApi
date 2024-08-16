using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Entity.Master;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType
{
    public class CrmLastActivityTypeUtility(ICacheService _cacheService)
    {
        public string? GetLastActivityType(string? lastActivityTypeId,ICrMDbContext applicationDbContext)
        {
            string SupportTypeName = string.Empty;
            var   activityType= _cacheService.Get<List<CrmMstSupportActivityTypeEntity>>("activityType");
            if (activityType != null)
            {
                 SupportTypeName = activityType.FirstOrDefault().SupportType;
            }
            else
            {
                var SupportType = applicationDbContext.CrmMstSupportActivityType
                    .Find(x => x.SupportTypeId == lastActivityTypeId).FirstOrDefault();
                _cacheService.Set("activityType", SupportType, TimeSpan.FromSeconds(1));
                SupportTypeName = SupportType.SupportType;
            }

            return SupportTypeName;
        }
    }
}
