using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;

namespace TravelSecure.Aplication.Incidents.Services;

public class IncidentService : IIncidentService
{
    private readonly IIncidentRepository _incidentRepository;

    public IncidentService(IIncidentRepository incidentRepository)
    {
        _incidentRepository = incidentRepository;
    }

    public async Task ReportIncidentAsync(IncidentEntity incident)
    {
        // Aquí se pueden añadir validaciones adicionales o lógica de negocio
        await _incidentRepository.AddAsync(incident);
    }

    public async Task<IEnumerable<IncidentEntity>> GetByUserAsync(int userId)
    {
        return await _incidentRepository.GetByUserIdAsync(userId);
    }
}
