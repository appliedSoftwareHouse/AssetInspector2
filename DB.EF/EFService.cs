using DB.EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DB.EF
{
    public static class EFServiceCollectionExtension
    {
        public static IServiceCollection AddEFServices(
            this IServiceCollection services,
            IConfiguration config)
        {
            var connectionString = config.GetConnectionString("Web2Connection")
                ?? throw new InvalidOperationException(
                    "Connection string 'Web2Connection' is missing from configuration.");

            // Preferred pattern: DbContextFactory for Blazor / background work
            services.AddDbContextFactory<Web2Context>(options =>
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.EnableRetryOnFailure();
                    sql.CommandTimeout(120);
                }));

            // Also register a scoped DbContext for normal DI (repositories, APIs, etc.)
            services.AddScoped(sp =>
                sp.GetRequiredService<IDbContextFactory<Web2Context>>().CreateDbContext());

            return services;
        }
    }
}