using TravelSecure.Core.Entities;

namespace TravelSecure.Core.Interfaces;

/// <summary>
/// Interfaz que define el contrato para la generación y gestión de tokens de autenticación.
/// 
/// Esta interfaz establece las operaciones necesarias para crear tokens JWT (JSON Web Tokens)
/// utilizados en la autenticación de usuarios. Es un contrato que debe ser implementado
/// en la capa Infrastructure (JwtTokenService).
/// 
/// Responsabilidades:
/// - Generar tokens JWT de acceso para autenticar usuarios
/// - Generar tokens de refresco para renovar sesiones expiradas
/// - Proporcionar una capa de abstracción entre la lógica de autenticación y la implementación
/// 
/// Métodos:
/// - GenerateToken: Crea un token JWT válido basado en los datos del usuario
/// - GenerateRefreshToken: Crea un token de refresco para extender la sesión del usuario
/// 
/// Nota: Esta interfaz se define en Core como contrato, pero su implementación concreta
/// se encuentra en Infrastructure (JwtTokenService).
/// </summary>
public interface ITokenService
{
    string GenerateToken(UserEntity user);
    string GenerateRefreshToken();
}
