using System.Linq.Expressions;
using AvinyeCrm.Support.Domain.Entity.Master;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Persistance;

public class CreateIndexDatabase(IOptions<MongoDatabaseConnection> mongoDatabaseSettings)
{

    public void CreateIndexes<T>(IMongoDatabase database, string collectionName, Expression<Func<T, object>> indexExpression)
    {
        var collection = database.GetCollection<T>(collectionName);
        var indexKeysDefinition = Builders<T>.IndexKeys.Ascending(indexExpression);
        var indexOptions = new CreateIndexOptions { Unique = true };
        var indexModel = new CreateIndexModel<T>(indexKeysDefinition, indexOptions);
        collection.Indexes.CreateOne(indexModel);

        // Usage example:
        var mongoClient = new MongoClient(mongoDatabaseSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseSettings.Value.DatabaseName);

        CreateIndexes<CrmMstBudgetEntity>(mongoDatabase, mongoDatabaseSettings.Value.MstBudgetCollectionName, u => u.BudgetCode);
    }
}
