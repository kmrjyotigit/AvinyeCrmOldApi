using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.BusinessType
{
    public class CrmMstBusinessTypeUtilityCommand
    {
        public List<string?> GetBusinessTypeCode(ICrMDbContext applicationDbContext)
        {
            List<string?> businessPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstBusinessType.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            businessPrefixCode.Add(recordNumber.ToString());
            businessPrefixCode.Add( "CBTM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return businessPrefixCode;
        }


    }
}
