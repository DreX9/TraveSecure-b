using MediatR;
using TravelSecure.Aplication.Auth.Comands.DTOs;

namespace TravelSecure.Aplication.Auth.Comands.Login;

public class LoginCommand : IRequest<LoginResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
