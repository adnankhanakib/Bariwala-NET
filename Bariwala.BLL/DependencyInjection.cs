using Bariwala.BLL.Mapper;
using Bariwala.DAL;
using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.BLL
{
    // "partial" lets each model pair register its services in its own file
    // (DependencyInjection.User.cs, DependencyInjection.Flat.cs ...), so teammates never edit the same file
    public static partial class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddAutoMapper(cfg => { }, typeof(ProgramMapper).Assembly);
            AddUserServices(services);
            AddFlatServices(services);
            AddPaymentServices(services);
            AddMaintenanceServices(services);
            return services;
        }

        // Each pair fills one of these in its own file. A missing one is simply skipped.
        static partial void AddUserServices(IServiceCollection services);
        static partial void AddFlatServices(IServiceCollection services);
        static partial void AddPaymentServices(IServiceCollection services);
        static partial void AddMaintenanceServices(IServiceCollection services);

        // Runs once when the app starts
        public static async Task SetupDatabase(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            await scope.ServiceProvider.MigrateDatabase();
            await CreateFirstAdmin(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        }

        // Admins cannot register, so the first one is created by the app
        private static async Task CreateFirstAdmin(AppDbContext context)
        {
            if (!await context.Users.AnyAsync(u => u.Email == "admin@bariwala.com"))
            {
                context.Users.Add(new User
                {
                    Name = "Admin",
                    Email = "admin@bariwala.com",
                    Phone = "01700000000",
                    Password = PasswordHelper.Hash("admin123"),
                    Role = Roles.Admin
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
