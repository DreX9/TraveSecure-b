namespace TravelSecure.Infrastructure.Auth;

/// <summary>
/// Clase de configuración que contiene los parámetros necesarios para generar y validar tokens JWT.
/// Estos valores se cargan desde la configuración de la aplicación (appsettings.json).
/// </summary>
public class JwtSettings
{
    /// <summary>Identificador de la aplicación que emite el token (Issuer del JWT).</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Identificador de la aplicación que puede validar el token (Audience del JWT).</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Clave secreta para firmar el token (mínimo 32 caracteres). NUNCA debe exponerse.</summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Tiempo en minutos para la expiración del token de acceso.</summary>
    public int ExpirationMinutes { get; set; } = 60;
}
