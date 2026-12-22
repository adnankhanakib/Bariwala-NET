using Bariwala.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.BLL
{
    public static partial class DependencyInjection
    {
        static partial void AddUserServices(IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
        }
    }
}
