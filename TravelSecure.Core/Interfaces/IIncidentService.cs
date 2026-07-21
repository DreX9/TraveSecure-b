using System.Threading.Tasks;
using TravelSecure.Core.Entities;

namespace TravelSecure.Core.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de incidentes en la capa Core.
    /// </summary>
    public interface IIncidentService
    {
        Task ReportIncidentAsync(IncidentEntity incident);
        Task<IEnumerable<IncidentEntity>> GetByUserAsync(int userId);
    }
}
