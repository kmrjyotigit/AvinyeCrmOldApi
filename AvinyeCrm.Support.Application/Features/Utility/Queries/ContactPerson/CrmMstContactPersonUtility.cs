using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;

public class CrmMstContactPersonUtility
{
    public string? GetContactPerson(string? contactPersonId,ICrMDbContext applicationDbContext)
    {
        var contactPersonName = applicationDbContext.CrmMstContact
               .Find(x => x.ContactId == contactPersonId).FirstOrDefault().FirstName;
        return contactPersonName?.ToString();
    }


}
