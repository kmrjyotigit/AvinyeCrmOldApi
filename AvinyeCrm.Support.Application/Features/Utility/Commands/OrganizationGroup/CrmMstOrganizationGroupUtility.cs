using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationGroup
{
    public class CrmMstOrganizationGroupUtilityCommand
    {
        public List<string?> GetOrganizationGroupCode(ICrMDbContext applicationDbContext)
        {
            List<string?> organizationGroupPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstOrganizationGroup.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            organizationGroupPrefixCode.Add(recordNumber.ToString());
            organizationGroupPrefixCode.Add( "COTM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return organizationGroupPrefixCode;
        }


    }
}
