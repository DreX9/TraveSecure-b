using MediatR;
using TravelSecure.Core.Entities;

namespace TravelSecure.Aplication.Incidents.Queries.GetIncidentsByUser;

public record GetIncidentsByUserQuery(int UserId) : IRequest<IEnumerable<IncidentEntity>>;

public class GetIncidentsByUserQueryHandler : IRequestHandler<GetIncidentsByUserQuery, IEnumerable<IncidentEntity>>
{
    private readonly TravelSecure.Core.Interfaces.IIncidentService _incidentService;

    public GetIncidentsByUserQueryHandler(TravelSecure.Core.Interfaces.IIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    public async Task<IEnumerable<IncidentEntity>> Handle(GetIncidentsByUserQuery request, CancellationToken cancellationToken)
    {
        return await _incidentService.GetByUserAsync(request.UserId);
    }
}
