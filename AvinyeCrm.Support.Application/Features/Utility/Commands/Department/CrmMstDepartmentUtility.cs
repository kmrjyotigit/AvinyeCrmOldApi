using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.Department
{
    public class CrmMstDepartmentUtilityCommand
    {
        public List<string?> GetDepartmentCode(ICrMDbContext applicationDbContext)
        {
            List<string?> departmentPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstDepartment.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            departmentPrefixCode.Add(recordNumber.ToString());
            departmentPrefixCode.Add( "CTYP-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return departmentPrefixCode;
        }


    }
}
