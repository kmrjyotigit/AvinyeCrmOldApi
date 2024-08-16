using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.OrganizationCategory
{
    public class CrmMstOrganizationCategoryUtilityCommand
    {
        public List<string?> GetOrganizationCategoryCode(ICrMDbContext applicationDbContext)
        {
            List<string?> organizationCategoryPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstOrganizationCategory.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            organizationCategoryPrefixCode.Add(recordNumber.ToString());
            organizationCategoryPrefixCode.Add( "COTM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return organizationCategoryPrefixCode;
        }


    }
}
