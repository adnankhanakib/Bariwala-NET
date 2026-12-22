using Bariwala.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.DAL
{
    public static partial class DependencyInjection
    {
        static partial void AddFlatRepositories(IServiceCollection services)
        {
            services.AddScoped<IFlatRepository, FlatRepository>();
            services.AddScoped<IBillRepository, BillRepository>();
        }
    }
}
