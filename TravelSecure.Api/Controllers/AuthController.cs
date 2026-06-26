using MediatR;
using Microsoft.AspNetCore.Mvc;
using TravelSecure.Aplication.Auth.Comands.Login;
using TravelSecure.Aplication.Auth.Comands.Register;

namespace TravelSecure.Api.Controllers;

/// <summary>
/// Controlador encargado de exponer los endpoints de autenticación del sistema.
/// Maneja registro de usuarios y login (autenticación).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registra un nuevo usuario en el sistema.
    /// </summary>
    /// <remarks>
    /// Parámetros: name, lastname, email, password.
    /// Valida que el email sea único y la contraseña cumpla con requisitos mínimos.
    /// </remarks>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        try
        {
            // MediatR envía el comando al handler correspondiente (RegisterCommandHandler)
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            // Si el email ya existe
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Autentica al usuario y devuelve los tokens de acceso y refresco.
    /// </summary>
    /// <remarks>
    /// Parámetros: email, password.
    /// Si las credenciales son válidas, retorna accessToken y refreshToken.
    /// </remarks>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        try
        {
            // MediatR envía el comando al handler correspondiente (LoginCommandHandler)
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Si email no existe o contraseña es incorrecta
            return Unauthorized(new { message = ex.Message });
        }
    }
}
