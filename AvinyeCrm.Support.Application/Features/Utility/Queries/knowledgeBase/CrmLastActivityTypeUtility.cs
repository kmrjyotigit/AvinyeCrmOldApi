using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.knowledgeBase
{
    public class CrmknowledgeBaseUtility
    {
        public string? GetKnowledgeCategory(string? knowledgeCategoryId,ICrMDbContext applicationDbContext)
        {
            var knowledgeBaseCategory = applicationDbContext.CrmMstKnowledgeBaseCategory
                    .Find(x => x.KnowledgeBaseCategoryId == knowledgeCategoryId).FirstOrDefault();
            if (knowledgeBaseCategory != null)
            {
                return knowledgeBaseCategory.KnowledgeBaseCategory;

            }
            else
            {
                 return null;
            }
           
        }
    }
}
