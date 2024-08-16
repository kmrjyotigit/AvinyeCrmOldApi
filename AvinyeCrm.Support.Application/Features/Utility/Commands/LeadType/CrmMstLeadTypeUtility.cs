using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.LeadType
{
    public class CrmMstLeadTypeUtilityCommand
    {
        public List<string?> GetLeadTypeCode(ICrMDbContext applicationDbContext)
        {
            List<string?> leadTypePrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstLeadType.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            leadTypePrefixCode.Add(recordNumber.ToString());
            leadTypePrefixCode.Add( "CLST-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return leadTypePrefixCode;
        }


    }
}
