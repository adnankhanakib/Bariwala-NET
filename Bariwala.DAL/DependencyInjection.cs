using Bariwala.DAL.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.DAL
{
    // "partial" lets each model pair register its repositories in its own file
    // (DependencyInjection.User.cs, DependencyInjection.Flat.cs ...), so teammates never edit the same file
    public static partial class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
            AddUserRepositories(services);
            AddFlatRepositories(services);
            AddPaymentRepositories(services);
            AddMaintenanceRepositories(services);
            return services;
        }

        // Each pair fills one of these in its own file. A missing one is simply skipped.
        static partial void AddUserRepositories(IServiceCollection services);
        static partial void AddFlatRepositories(IServiceCollection services);
        static partial void AddPaymentRepositories(IServiceCollection services);
        static partial void AddMaintenanceRepositories(IServiceCollection services);

        // Applies the migrations, so the database is created on the first run
        public static async Task MigrateDatabase(this IServiceProvider services)
        {
            await services.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        }
    }
}
