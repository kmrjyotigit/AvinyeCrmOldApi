using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.Profession;

public class CrmMstProfessionUtility
{
    public string? GetProfessionName(string masterProfessionId,ICrMDbContext applicationDbContext)
    {
        if (!string.IsNullOrEmpty(masterProfessionId))
        {
            string? professionName = applicationDbContext.CrmMstProfession
                .Find(x => x.ProfessionId == masterProfessionId).FirstOrDefault().Profession;
            if (professionName != null)
            {
                return professionName;
            }
            else
            {
                return null;
            }
        }
        else
        {
            return null;
        }

    }
}
