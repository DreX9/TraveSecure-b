using Microsoft.Extensions.Configuration;
using TravelSecure.Aplication;
using TravelSecure.Infrastructure;

namespace TravelSecure.Api
{
    /// <summary>
    /// Extensión de configuración de inyección de dependencias para la API.
    /// Centraliza el registro de servicios de todas las capas.
    /// </summary>
    public static class DependencyInyection
    {
        /// <summary>
        /// Registra solo servicios de Application (sin Infrastructure).
        /// Útil para pruebas o contextos que no requieren acceso a datos.
        /// </summary>
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddAplicationDI();
            return services;
        }

        /// <summary>
        /// Registra servicios de Application e Infrastructure con configuración.
        /// Llamado en Program.cs para initializar todas las capas.
        /// </summary>
        public static IServiceCollection AddAppDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAplicationDI();
            services.AddInfrestructureDI(configuration);
            return services;
        }
    }
}
