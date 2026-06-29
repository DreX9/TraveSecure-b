using MediatR;
using Microsoft.AspNetCore.Identity;
using TravelSecure.Aplication.Auth.Comands.DTOs;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;

namespace TravelSecure.Aplication.Auth.Comands.Register;

/// <summary>
/// Handler que procesa el comando de registro. Valida el email, encripta la contraseña
/// y guarda el nuevo usuario en la base de datos.
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<UserEntity> _passwordHasher;

    public RegisterCommandHandler(IUserRepository userRepository, IPasswordHasher<UserEntity> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Verificar si el email ya existe en el sistema
        var emailExists = await _userRepository.EmailExistsAsync(request.Email);
        if (emailExists)
        {
            throw new InvalidOperationException("El email ya está registrado.");
        }

        // Crear nueva instancia de usuario con datos del comando
        var user = new UserEntity
        {
            Name = request.Name,
            Email = request.Email,
            Password = string.Empty,
            Dni = request.Dni,
            License = request.License,
            TransportCompany = request.TransportCompany
        };

        // Encriptar la contraseña usando el algoritmo de ASP.NET Core Identity (PBKDF2)
        user.Password = _passwordHasher.HashPassword(user, request.Password);

        // Guardar usuario en la base de datos
        await _userRepository.AddAsync(user);

        return new RegisterResponse
        {
            Message = "Registro exitoso",
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Dni = user.Dni,
            License = user.License?.ToString(),
            TransportCompany = user.TransportCompany,
            Password = user.Password
        };
    }
}

