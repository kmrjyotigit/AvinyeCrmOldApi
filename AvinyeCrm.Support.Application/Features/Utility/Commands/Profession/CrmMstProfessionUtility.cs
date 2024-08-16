using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.Profession
{
    public class CrmMstProfessionUtilityCommand
    {
        public List<string?> GetProfessionCode(ICrMDbContext applicationDbContext)
        {
            List<string?> professionPrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstProfession.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            professionPrefixCode.Add(recordNumber.ToString());
            professionPrefixCode.Add( "COPM-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return professionPrefixCode;
        }


    }
}
