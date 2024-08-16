using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.LeadSource
{
    public class CrmMstLeadSourceUtilityCommand
    {
        public List<string?> GetLeadSourceCode(ICrMDbContext applicationDbContext)
        {
            List<string?> leadSourcePrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstLeadSource.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            leadSourcePrefixCode.Add(recordNumber.ToString());
            leadSourcePrefixCode.Add( "CLSM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return leadSourcePrefixCode;
        }


    }
}
