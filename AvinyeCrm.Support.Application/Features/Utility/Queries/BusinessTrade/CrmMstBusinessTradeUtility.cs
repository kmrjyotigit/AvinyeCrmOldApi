using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.BusinessTrade
{
    public class CrmMstBusinessTradeUtility
    {
        public string? GetBusinessTradeName(string businessTradeId,ICrMDbContext applicationDbContext)
        {
            var professionName = applicationDbContext.CrmMstBusinessTrade
                    .Find(x => x.BusinessTradeId == businessTradeId).FirstOrDefault().BusinessTrade?.ToString();

            return professionName;
        }

    }
}
