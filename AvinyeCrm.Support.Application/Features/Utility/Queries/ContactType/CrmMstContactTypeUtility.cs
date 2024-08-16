using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.ContactType;

public class CrmMstContactTypeUtility
{
    public string? GetContactTypeName(string contactTypeId,ICrMDbContext applicationDbContext)
    {
        string? contactType = applicationDbContext.CrmMstContactType
               .Find(x => x.ContactTypeId == contactTypeId).FirstOrDefault().ContactType?.ToString();

        return contactType;
    }
}
