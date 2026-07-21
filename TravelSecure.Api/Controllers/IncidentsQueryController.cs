using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelSecure.Aplication.Incidents.Queries.GetIncidentsByUser;

namespace TravelSecure.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class IncidentsQueryController : ControllerBase
{
    private readonly IMediator _mediator;

    public IncidentsQueryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyIncidents()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "Usuario no identificado en el token" });
        }

        var result = await _mediator.Send(new GetIncidentsByUserQuery(userId));

        return Ok(result);
    }
}
