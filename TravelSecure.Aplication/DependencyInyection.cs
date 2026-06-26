using Microsoft.Extensions.DependencyInjection;

namespace TravelSecure.Aplication;

public static class DependencyInyection
{
    public static IServiceCollection AddAplicationDI(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInyection).Assembly));

        services.AddHttpClient();

        return services;
    }
}
