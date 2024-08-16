using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;
using System.Threading;
using System.Threading.Tasks;

namespace AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;

public class DatabaseSession
{
    private readonly ICrMDbContext _applicationDbContext;

    public DatabaseSession(ICrMDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    private IMongoClient CreateMongoClient()
    {
        return new MongoClient(_applicationDbContext.ConnectionStrings);
    }

    public async Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken)
    {
        var client = CreateMongoClient();
        var session = await client.StartSessionAsync(null,cancellationToken);
        session.StartTransaction();
        return session;
    }
}
