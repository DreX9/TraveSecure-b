using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TravelSecure.Core.Interfaces;
using TravelSecure.Infrastructure.Auth;
using TravelSecure.Infrastructure.Data;
using TravelSecure.Infrastructure.Repositories;

namespace TravelSecure.Infrastructure;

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
        services.AddScoped<ITokenService, JwtTokenService>();

        return services;
    }
}
