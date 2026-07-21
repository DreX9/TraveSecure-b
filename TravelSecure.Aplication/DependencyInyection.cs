using Microsoft.Extensions.DependencyInjection;

namespace TravelSecure.Aplication;

/// <summary>
/// Clase de extensión que configura la inyección de dependencias para la capa Application.
/// Registra MediatR (para CQRS) y HttpClient.
/// </summary>
public static class DependencyInyection
{
    public static IServiceCollection AddAplicationDI(this IServiceCollection services)
    {
        // Registrar MediatR: scan automático de Handlers, Validators y Pipelines
        // en el mismo assembly que DependencyInyection
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInyection).Assembly));

        // Registrar HttpClient factory para consumir servicios HTTP externos
        services.AddHttpClient();

        // Registrar servicios específicos de Application
        services.AddScoped<TravelSecure.Core.Interfaces.IIncidentService, TravelSecure.Aplication.Incidents.Services.IncidentService>();


        return services;
    }
}
