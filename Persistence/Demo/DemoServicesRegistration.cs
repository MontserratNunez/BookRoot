using Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence.Demo
{
    public static class DemoServicesRegistration
    {
        /// <summary>Registra repositorios en memoria con datos de ejemplo. No crea ningún cliente de Supabase.</summary>
        public static IServiceCollection AddDemoPersistence(this IServiceCollection services)
        {
            services.AddSingleton(_ =>
            {
                var store = new DemoStore();
                DemoSeeder.Populate(store);
                Console.WriteLine(DemoSeeder.Describe());
                return store;
            });

            services.AddScoped<Application.Interfaces.IOpenLibraryService, DemoOpenLibraryService>(); // sin OpenLibrary
            services.AddScoped<IBookRepository, DemoBookRepository>();
            services.AddScoped<IInteractionRepository, DemoInteractionRepository>();
            services.AddScoped<IAuthenticationRepository, DemoAuthenticationRepository>();
            services.AddScoped<IUserRepository, DemoUserRepository>();
            services.AddScoped<IFollowRepository, DemoFollowRepository>();
            services.AddScoped<IBookListRepository, DemoBookListRepository>();
            services.AddScoped<IAchievementRepository, DemoAchievementRepository>();
            return services;
        }
    }
}
