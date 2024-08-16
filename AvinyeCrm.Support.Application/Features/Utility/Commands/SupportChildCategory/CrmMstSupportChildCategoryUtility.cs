using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportChildCategory
{
    public class CrmMstSupportChildCategoryUtilityCommand
    {
        public List<string?> CrmMstSupportChildCategoryUtility(ICrMDbContext applicationDbContext)
        {
            List<string?> supportChildCategoryPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstSupportActivity.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            supportChildCategoryPrefixCode.Add(recordNumber.ToString());
            supportChildCategoryPrefixCode.Add( "CSSC-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return supportChildCategoryPrefixCode;
        }


    }
}
