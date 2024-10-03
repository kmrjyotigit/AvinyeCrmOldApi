using System.Reflection;
using AvinyeCrm.Crm.Application.Shared.Beahaviors;
using AvinyeCrm.Support.Application.Features.HealthChecks;
using AvinyeCrm.Support.Application.Shared.Beahaviors;
using AvinyeCrm.Support.Application.Shared.Interface;
using FluentValidation;
using HashidsCore.NET;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace AvinyeCrm.Support.Application
{
    public static class ServiceExtentions
    {
        public static void AddApplication(this IServiceCollection services)
        {    // Register Application Health Checks
            services.AddHealthChecks()
                .AddCheck<ApplicationHealthCheck>(name: "NetWebApiTemplate API");
            // Register Hash ids service that allows you to hash ids like youtube
            services.AddSingleton<IHashids>(_ => new Hashids("salt", 11));
            //Register Mediar
            services.AddMediatR(conf => conf.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            //Register Of Automapper
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            //Registration of fulent validation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            //services.AddScoped<TenantDatabaseService>();
            services.AddSingleton<ICacheService, MemoryCacheService>();
           // services.AddTransient<IFileService, FileService>();
            //Pipeline
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviors<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            services.AddSingleton(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
            services.AddSingleton(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));

        }
    }
}
