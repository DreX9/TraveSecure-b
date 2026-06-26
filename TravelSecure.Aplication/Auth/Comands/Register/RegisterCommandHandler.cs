using MediatR;
using Microsoft.AspNetCore.Identity;
using TravelSecure.Aplication.Auth.Comands.DTOs;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;

namespace TravelSecure.Aplication.Auth.Comands.Register;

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
        var emailExists = await _userRepository.EmailExistsAsync(request.Email);
        if (emailExists)
        {
            throw new InvalidOperationException("El email ya está registrado.");
        }

        var user = new UserEntity
        {
            Name = request.Name,
            Lastname = request.Lastname,
            Email = request.Email,
            Password = string.Empty
        };

        user.Password = _passwordHasher.HashPassword(user, request.Password);

        await _userRepository.AddAsync(user);

        return new RegisterResponse
        {
            Message = "Registro exitoso",
            UserId = user.Id,
            Name = user.Name,
            Lastname = user.Lastname,
            Email = user.Email,
            Password = user.Password
        };
    }
}
