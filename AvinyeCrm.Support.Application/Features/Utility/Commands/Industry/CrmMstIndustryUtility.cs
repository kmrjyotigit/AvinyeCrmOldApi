using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.Industry
{
    public class CrmMstIndustryUtilityCommand
    {
        public List<string?> GetIndustryCode(ICrMDbContext applicationDbContext)
        {
            List<string?> industryPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstIndustry.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            industryPrefixCode.Add(recordNumber.ToString());
            industryPrefixCode.Add( "CGRO-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return industryPrefixCode;
        }


    }
}
