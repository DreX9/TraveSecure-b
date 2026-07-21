using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelSecure.Core.Interfaces;
using TravelSecure.Infrastructure.Auth;
using TravelSecure.Infrastructure.Data;
using TravelSecure.Infrastructure.Repositories;

namespace TravelSecure.Infrastructure;

/// <summary>
/// Clase de extensión que configura la inyección de dependencias para la capa Infrastructure.
/// Registra el contexto de base de datos, repositorios y servicios de autenticación.
/// Se utiliza en Program.cs para inicializar todos los servicios de infraestructura.
/// </summary>
public static class DependencyInyection
{
    public static IServiceCollection AddInfrestructureDI(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer("Server=.;Database=ClimateDb;User Id=sa;Password=admin123; TrustServerCertificate=True;");
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IIncidentRepository, IncidentRepository>();
        services.AddScoped<ITokenService, JwtTokenService>();

        return services;
    }
}
