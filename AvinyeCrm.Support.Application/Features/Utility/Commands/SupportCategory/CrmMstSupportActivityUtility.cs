using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportCategory
{
    public class CrmMstSupportCategoryUtilityCommand
    {
        public List<string?> GetSupportCategoryCode(ICrMDbContext applicationDbContext)
        {
            List<string?> supportCategoryPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstSupportActivity.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            supportCategoryPrefixCode.Add(recordNumber.ToString());
            supportCategoryPrefixCode.Add( "CSSC-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return supportCategoryPrefixCode;
        }


    }
}
