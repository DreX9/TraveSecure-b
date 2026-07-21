using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelSecure.Aplication.Incidents.Comands.CreateIncident;

namespace TravelSecure.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public IncidentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIncidentCommand request)
    {
        // Extraer UserId desde el token JWT (ClaimTypes.NameIdentifier o sub)
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "Usuario no identificado en el token" });
        }

        // Sobrescribir el UserId del request por seguridad
        request.UserId = userId;

        var result = await _mediator.Send(request);

        return Ok(result);
    }
}
