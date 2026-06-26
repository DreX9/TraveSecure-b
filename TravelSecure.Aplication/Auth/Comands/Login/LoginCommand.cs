using MediatR;
using TravelSecure.Aplication.Auth.Comands.DTOs;

namespace TravelSecure.Aplication.Auth.Comands.Login;

/// <summary>
/// Comando CQRS para autenticar un usuario existente.
/// Contiene las credenciales necesarias para generar tokens de acceso y refresco.
/// </summary>
public class LoginCommand : IRequest<LoginResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
