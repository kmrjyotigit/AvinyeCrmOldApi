using AvinyeCrm.Support.Application.Shared.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace AvinyeCrm.Support.Persistance
{
    public static class ServiceExtentions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services )
        {
            // Register Dapper DbContext and Repositories
            services.AddScoped<ICrMDbContext, CrmDbContext>();
            //services.AddScoped<IFaqRepository, FaqRepository>();
            return services;
        }
    }
}
