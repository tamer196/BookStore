using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Routing;

namespace Acme.BookStore.HealthChecks;

public static class HealthChecksBuilderExtensions
{
    public const string DatabaseTag = "database";

    /// <summary>
    /// Plain probes for containers and orchestrators (System Design): <c>/health/live</c> only proves the process
    /// answers; <c>/health/ready</c> also runs the checks tagged "database". Both are anonymous and return no details.
    /// </summary>
    public static void AddBookStoreHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<BookStoreDatabaseCheck>("BookStore DbContext Check", tags: new[] { DatabaseTag });

        services.Configure<AbpEndpointRouterOptions>(options =>
        {
            options.EndpointConfigureActions.Add(endpointContext =>
            {
                endpointContext.Endpoints.MapHealthChecks(
                    "/health/live",
                    new HealthCheckOptions { Predicate = _ => false, AllowCachingResponses = false });
                endpointContext.Endpoints.MapHealthChecks(
                    "/health/ready",
                    new HealthCheckOptions { Predicate = check => check.Tags.Contains(DatabaseTag), AllowCachingResponses = false });
            });
        });
    }
}
