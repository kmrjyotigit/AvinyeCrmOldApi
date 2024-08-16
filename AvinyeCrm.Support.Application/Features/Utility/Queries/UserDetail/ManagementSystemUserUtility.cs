using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail
{
    public class ManagementSystemUserUtility
    {
        public string? GetSystemUserName(string? userId,ICrMDbContext applicationDbContext)
        {

                var userName = applicationDbContext.MstSystemUser
                    .Find(x => x.UserId == userId).FirstOrDefault();
                if (userName != null)
                {
                  return  userName.FirstName?.ToString();
                }
                else
                {
                    return null;
                }

        }



    }
}
