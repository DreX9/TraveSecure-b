namespace TravelSecure.Aplication.Auth.Comands.DTOs;

/// <summary>
/// DTO que se devuelve tras un login exitoso. Contiene los tokens necesarios
/// para hacer peticiones autenticadas a la API.
/// </summary>
public class LoginResponse
{
    /// <summary>Token JWT de acceso. Se incluye en el header Authorization de cada petición.</summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>Token de refresco para renovar el access token cuando expire.</summary>
    public string RefreshToken { get; set; } = string.Empty;
}
