namespace TravelSecure.Aplication.Auth.Comands.DTOs;

/// <summary>
/// DTO que se devuelve tras un registro exitoso. Contiene los datos del usuario
/// recién creado y un mensaje de confirmación.
/// </summary>
public class RegisterResponse
{
    /// <summary>Mensaje de confirmación del registro.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>ID único del usuario creado en la base de datos.</summary>
    public int UserId { get; set; }

    /// <summary>Nombre completo del usuario.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Email del usuario registrado.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>DNI del usuario.</summary>
    public string Dni { get; set; } = string.Empty;

    /// <summary>Categoría de licencia de conducir.</summary>
    public string? License { get; set; }

    /// <summary>Empresa de transporte.</summary>
    public string TransportCompany { get; set; } = string.Empty;

    /// <summary>Contraseña encriptada (nunca se debe enviar al cliente en producción).</summary>
    public string Password { get; set; } = string.Empty;
}
