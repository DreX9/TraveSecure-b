using MediatR;
using TravelSecure.Aplication.Auth.Comands.DTOs;
using TravelSecure.Core.Entities;

namespace TravelSecure.Aplication.Auth.Comands.Register;

/// <summary>
/// Comando CQRS para registrar un nuevo usuario en el sistema.
/// Hereda de IRequest<RegisterResponse> del patrón MediatR.
/// </summary>
public class RegisterCommand : IRequest<RegisterResponse>
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public LicenseCategory? License { get; set; }
    public string TransportCompany { get; set; } = string.Empty;
}
