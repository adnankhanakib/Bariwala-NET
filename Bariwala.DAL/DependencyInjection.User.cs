using Bariwala.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.DAL
{
    public static partial class DependencyInjection
    {
        static partial void AddUserRepositories(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
        }
    }
}
