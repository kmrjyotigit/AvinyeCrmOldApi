using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.Designation
{
    public class CrmMstDesignationUtilityCommand
    {
        public List<string?> GetDesignationCode(ICrMDbContext applicationDbContext)
        {
            List<string?> designationPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstDesignation.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            designationPrefixCode.Add(recordNumber.ToString());
            designationPrefixCode.Add( "CTYP-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return designationPrefixCode;
        }


    }
}
