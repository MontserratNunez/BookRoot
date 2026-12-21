using Persistence.Demo;
using Application.Interfaces;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Contexts;
using Persistence.Repositories;
using Supabase;

namespace Persistence
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddPersistenceLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            if (string.Equals(config["DEMO_MODE"], "true", StringComparison.OrdinalIgnoreCase))
                return services.AddDemoPersistence(); // sin Supabase: datos en memoria

            #region Supabase Config
            var url = config["SUPABASE_URL"]
                ?? throw new InvalidOperationException("No se encontró la configuración 'SUPABASE_URL'.");
            var key = config["SUPABASE_KEY"]
                ?? throw new InvalidOperationException("No se encontró la configuración 'SUPABASE_KEY'.");

            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false
            };

            services.AddSingleton<Supabase.Client>(provider =>
            {
                var client = new Supabase.Client(url, key, options);
                client.InitializeAsync().Wait();
                return client;
            });

            services.AddSingleton<ISupabaseClientProvider, SupabaseClientProvider>();
            #endregion

            #region Repositories
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IInteractionRepository, InteractionRepository>();
            services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFollowRepository, FollowRepository>();
            services.AddScoped<IBookListRepository, BookListRepository>();
            services.AddScoped<IAchievementRepository, AchievementRepository>();
            #endregion

            return services;
        }
    }
}