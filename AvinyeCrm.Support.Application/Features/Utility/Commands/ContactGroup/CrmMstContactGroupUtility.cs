using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.ContactGroup
{
    public class CrmMstContactGroupUtilityCommand
    {
        public List<string?> GetContactGroupCode(ICrMDbContext applicationDbContext)
        {
            List<string?> businessPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstContactGroup.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            businessPrefixCode.Add(recordNumber.ToString());
            businessPrefixCode.Add( "CGRO-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return businessPrefixCode;
        }


    }
}
