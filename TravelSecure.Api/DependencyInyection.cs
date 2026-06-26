using Microsoft.Extensions.Configuration;
using TravelSecure.Aplication;
using TravelSecure.Infrastructure;

namespace TravelSecure.Api
{
    public static class DependencyInyection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddAplicationDI();
            return services;
        }

        public static IServiceCollection AddAppDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAplicationDI();
            services.AddInfrestructureDI(configuration);
            return services;
        }
    }
}
