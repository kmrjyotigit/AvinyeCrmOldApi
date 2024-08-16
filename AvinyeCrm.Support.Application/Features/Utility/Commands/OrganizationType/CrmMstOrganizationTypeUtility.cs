using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationType
{
    public class CrmMstOrganizationTypeUtilityCommand
    {
        public List<string?> GetOrganizationTypeCode(ICrMDbContext applicationDbContext)
        {
            List<string?> organizationTypePrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstLeadType.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            organizationTypePrefixCode.Add(recordNumber.ToString());
            organizationTypePrefixCode.Add( "COTM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return organizationTypePrefixCode;
        }


    }
}
