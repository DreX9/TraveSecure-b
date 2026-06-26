using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;

namespace TravelSecure.Infrastructure.Auth;

/// <summary>
/// Implementación del servicio de tokens JWT. Genera tokens de acceso y refresh tokens
/// para autenticación de usuarios basada en tokens.
/// </summary>
public class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public string GenerateToken(UserEntity user)
    {
        // Crear lista de claims (información que viaja en el JWT)
        var claims = new List<Claim>
        {
            // Subject: Identificador único del usuario (obligatorio en JWT)
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

            // Email del usuario
            new(JwtRegisteredClaimNames.Email, user.Email),

            // ID del usuario (duplicado con Sub para compatibilidad)
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),

            // Nombre de usuario para identificación
            new(ClaimTypes.Name, user.Email),

            // Nombre completo como claim personalizado
            new("fullName", $"{user.Name} {user.Lastname}".Trim())
        };

        // Crear la clave de seguridad a partir del SecretKey (no menos de 32 caracteres)
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));

        // Crear credenciales de firma usando algoritmo HMAC SHA-256
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Construir el token JWT con todos los parámetros
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,              // Quién emitió el token
            audience: _settings.Audience,          // Para quién es válido el token
            claims: claims,                        // Información del usuario
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes),  // Tiempo de expiración
            signingCredentials: credentials);      // Credenciales de firma

        // Convertir el token a formato string (serializar)
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        // Generar 64 bytes aleatorios de forma criptográfica
        var bytes = RandomNumberGenerator.GetBytes(64);

        // Convertir a Base64 para que sea una cadena válida
        return Convert.ToBase64String(bytes);
    }
}
