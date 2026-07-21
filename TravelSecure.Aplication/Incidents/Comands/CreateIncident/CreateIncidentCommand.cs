using MediatR;
using TravelSecure.Aplication.Incidents.Comands.CreateIncident.DTOs;
using TravelSecure.Core.Entities;

namespace TravelSecure.Aplication.Incidents.Comands.CreateIncident;

public class CreateIncidentCommand : IRequest<CreateIncidentResponse>
{
    public int UserId { get; set; }
    public IncidentType Type { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
