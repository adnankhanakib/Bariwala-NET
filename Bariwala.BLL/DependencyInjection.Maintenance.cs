using Bariwala.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.BLL
{
    public static partial class DependencyInjection
    {
        static partial void AddMaintenanceServices(IServiceCollection services)
        {
            services.AddScoped<IMaintenanceService, MaintenanceService>();
            services.AddScoped<IVendorService, VendorService>();
        }
    }
}
