using AppAuth;
using DB.Core;
using DB.Core.Mapping;
using DB.Core.Migration;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DB.EF
{
    public static class DBServiceCollectionExtension
    {
        public static IServiceCollection AddDBCoreService(
            this IServiceCollection services,
            IConfiguration config)
        {
            _ = config.GetConnectionString("SQLConnection") ?? throw new InvalidOperationException("Connection string 'SQLConnection' is missing from configuration.");
            _ = config["DatabaseName"] ?? throw new InvalidOperationException("Configuration value 'DatabaseName' is missing.");

            services.AddScoped<DBContextClass>(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var authService = (sp.GetRequiredService<AuthenticationStateProvider>());
                var userSession = ((UserAuthStateProvider)authService).userSession;
                var userProfile = userSession?.ToUserProfile();

                var cs = configuration.GetConnectionString("SQLConnection")
                    ?? throw new InvalidOperationException("Connection string 'SQLConnection' is missing.");

                var name = configuration["DatabaseName"]
                    ?? throw new InvalidOperationException("Configuration value 'DatabaseName' is missing.");

                return new DBContextClass(cs, name, userProfile);
            });

            //services.AddScoped<Operation>(sp =>
            //    new Operation(sp.GetRequiredService<DBContextClass>()));

            services.AddScoped<MigrationService>(sp =>
                new MigrationService(
                    new MigrationClient(),
                    sp.GetRequiredService<DBContextClass>(),
                    sp.GetRequiredService<Operation>()));

            return services;
        }
    }
}
