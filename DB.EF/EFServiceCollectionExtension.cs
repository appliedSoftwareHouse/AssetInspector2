using DB.EF.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DB.EF
{
    public static class EFServiceCollectionExtension
    {
        public static IServiceCollection AddEFServices(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("Web2Connection")
                ?? throw new InvalidOperationException(
                    "Connection string 'Web2Connection' is missing from configuration.");

            // 1) Factory — for Blazor components, background jobs, anything that needs
            //    short-lived contexts (avoids the "DbContext is not thread-safe" trap).
            services.AddDbContextFactory<Web2Context>(options =>
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.EnableRetryOnFailure();
                    sql.CommandTimeout(120);
                }),
                lifetime: ServiceLifetime.Scoped); // <-- important for Blazor Server

            // 2) Scoped context for repositories/APIs — resolved from the factory
            services.AddScoped<Web2Context>(sp =>
                sp.GetRequiredService<IDbContextFactory<Web2Context>>().CreateDbContext());

            return services;
        }
    }
}