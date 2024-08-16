using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.CommunicationType
{
    public class CrmCommunicationTypeUtility
    {
        public string? CommunicationType(string communicationTypeId,ICrMDbContext applicationDbContext)
        {
            var communicationType = applicationDbContext.CrmSystemCommunicationType
                    .Find(x => x.CommunicationTypeId == communicationTypeId).FirstOrDefault().CommunicationType;
            return communicationType?.ToString();

        }
    }
}
