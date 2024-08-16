using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessTrade
{
    public class CrmMstBusinessTradeUtilityCommand
    {
        public List<string?> GetBusinessTradeCode(ICrMDbContext applicationDbContext)
        {
            List<string?> businessPrefixCode = new List<string?>();

            var recordNumbers = applicationDbContext.CrmMstBusinessTrade.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            businessPrefixCode.Add(recordNumber.ToString());
            businessPrefixCode.Add( "CBTT-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return businessPrefixCode;
        }


    }
}
