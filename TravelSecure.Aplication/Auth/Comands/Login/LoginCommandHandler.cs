using MediatR;
using Microsoft.AspNetCore.Identity;
using TravelSecure.Aplication.Auth.Comands.DTOs;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;

namespace TravelSecure.Aplication.Auth.Comands.Login;

/// <summary>
/// Handler que procesa el comando de login. Verifica credenciales, valida la contraseña
/// y genera tokens JWT (access token y refresh token).
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<UserEntity> _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IUserRepository userRepository, IPasswordHasher<UserEntity> passwordHasher, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Buscar usuario por email en la base de datos
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas.");
        }

        // Verificar que la contraseña coincide con el hash almacenado
        // VerifyHashedPassword retorna: Success, SuccessRehashNeeded o Failed
        var result = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas.");
        }

        // Generar JWT access token con información del usuario (claims)
        var accessToken = _tokenService.GenerateToken(user);

        // Generar refresh token para renovar la sesión después de la expiración
        var refreshToken = _tokenService.GenerateRefreshToken();

        // Guardar refresh token en la base de datos para validaciones posteriores
        user.RefreshToken = refreshToken;
        await _userRepository.UpdateAsync(user);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}
