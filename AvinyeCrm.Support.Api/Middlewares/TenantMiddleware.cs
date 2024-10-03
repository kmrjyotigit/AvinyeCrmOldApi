namespace AvinyeCrm.Support.Api.Middlewares;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Extract tenantId and apiKey from headers
        if (context.Request.Headers.TryGetValue("tenantId", out var tenantId) &&
            context.Request.Headers.TryGetValue("apiKey", out var apiKey))
        {
            context.Items["TenantId"] = tenantId.ToString();
            context.Items["ApiKey"] = apiKey.ToString();
        }

        await _next(context);
    }
}
// public static class TenantMiddlewareExtensions
// {
//     public static IApplicationBuilder UseTenantMiddleware(this IApplicationBuilder builder)
//     {
//         return builder.UseMiddleware<TenantMiddleware>();
//     }
// }
