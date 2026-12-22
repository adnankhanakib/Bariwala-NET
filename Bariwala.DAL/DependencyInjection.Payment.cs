using Bariwala.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.DAL
{
    public static partial class DependencyInjection
    {
        static partial void AddPaymentRepositories(IServiceCollection services)
        {
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IFamilyMemberRepository, FamilyMemberRepository>();
        }
    }
}
