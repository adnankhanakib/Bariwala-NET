using Bariwala.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bariwala.BLL
{
    public static partial class DependencyInjection
    {
        static partial void AddPaymentServices(IServiceCollection services)
        {
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IFamilyMemberService, FamilyMemberService>();
        }
    }
}
