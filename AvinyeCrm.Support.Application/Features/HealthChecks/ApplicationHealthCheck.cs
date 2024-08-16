using System.Reflection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AvinyeCrm.Support.Application.Features.HealthChecks
{
    public abstract class ApplicationHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var assembly = Assembly.Load("NetWebApiTemplate.Api");
            var versionNumber = assembly.GetName().Version;

            return Task.FromResult(HealthCheckResult.Healthy(description: $"Build {versionNumber}"));
        }
    }
}
