using AvinyeCrm.Support.Application.Shared.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AvinyeCrm.Support.Persistance
{
    public static class ServiceExtentions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            // // // Register Dapper DbContext and Repositories
            // services.AddScoped<ITenantRepository, TenantRepository>();
            //
            // // //
            // // // // Retrieve the MongoDB connection string from the configuration
            // var mongoConnectionString = configuration.GetConnectionString("MongoConnection");
            // //
            // services.Configure<MongoDatabaseConnection>(options =>
            // {
            //     options.ConnectionString = mongoConnectionString;
            //     options.DatabaseName = "YourDefaultDatabaseName"; // Optional default database
            // });
            // // //
            // // // // Register your CrmDbContext, which could be dependent on MongoDB or any other context.
            // services.AddScoped<ITenantDbContext, TenantDbContext>();
             services.AddScoped<ICrMDbContext, CrmDbContext>();

            //
            // // Register your custom service for handling tenant-specific databases
            // services.AddScoped<TenantDatabaseService>();

            return services;
        }
    }
}
