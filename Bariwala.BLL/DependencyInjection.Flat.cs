using Bariwala.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.BLL
{
    public static partial class DependencyInjection
    {
        static partial void AddFlatServices(IServiceCollection services)
        {
            services.AddScoped<IFlatService, FlatService>();
            services.AddScoped<IBillService, BillService>();
        }
    }
}
