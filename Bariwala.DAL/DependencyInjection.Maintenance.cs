using Bariwala.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.DAL
{
    public static partial class DependencyInjection
    {
        static partial void AddMaintenanceRepositories(IServiceCollection services)
        {
            services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
            services.AddScoped<IVendorRepository, VendorRepository>();
        }
    }
}
