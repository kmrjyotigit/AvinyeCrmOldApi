using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Commands.knowledgeBase
{
    public class CrmMstKnowledgeBaseUtilityCommand
    {
        public List<string?> KnowledgeBaseCode(ICrMDbContext applicationDbContext)
        {
            List<string?> knowledgeBasePrefixCode = new List<string?>();
            var recordNumbers = applicationDbContext.CrmMstKnowledgeBaseCategory.Find(_ => true)
                .SortBy(x => x.RecordNumber).ToList().Select(x => x.RecordNumber).OrderDescending().FirstOrDefault();

            var recordNumber = recordNumbers != null ? Convert.ToInt16(recordNumbers) + 1 : 1;
            knowledgeBasePrefixCode.Add(recordNumber.ToString());
            knowledgeBasePrefixCode.Add( "KBCO-" + Convert.ToInt16(1000 + recordNumber).ToString());
            return knowledgeBasePrefixCode;
        }


    }
}
