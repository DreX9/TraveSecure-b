using MediatR;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;
using TravelSecure.Aplication.Incidents.Comands.CreateIncident.DTOs;

namespace TravelSecure.Aplication.Incidents.Comands.CreateIncident;

public class CreateIncidentCommandHandler : IRequestHandler<CreateIncidentCommand, CreateIncidentResponse>
{
    private readonly IIncidentRepository _incidentRepository;

    public CreateIncidentCommandHandler(IIncidentRepository incidentRepository)
    {
        _incidentRepository = incidentRepository;
    }

    public async Task<CreateIncidentResponse> Handle(CreateIncidentCommand request, CancellationToken cancellationToken)
    {
        var incident = new IncidentEntity
        {
            UserId = request.UserId,
            Type = request.Type,
            Description = request.Description,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CreatedAt = DateTime.UtcNow
        };

        await _incidentRepository.AddAsync(incident);

        return new CreateIncidentResponse
        {
            IncidentId = incident.Id,
            Message = "Incidente registrado correctamente"
        };
    }
}
