using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.SupportActivity
{
    public class CrmMstSupportActivityUtilityCommand
    {
        public List<string?> GetSupportActivityCode(ICrMDbContext applicationDbContext)
        {
            List<string?> supportActivityPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstSupportActivity.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            supportActivityPrefixCode.Add(recordNumber.ToString());
            supportActivityPrefixCode.Add( "CSAM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return supportActivityPrefixCode;
        }


    }
}
