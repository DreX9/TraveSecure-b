using System.Threading.Tasks;
using TravelSecure.Core.Entities;

namespace TravelSecure.Core.Interfaces
{
    /// <summary>
    /// Contrato del repositorio de incidentes.
    /// </summary>
    public interface IIncidentRepository
    {
        Task AddAsync(IncidentEntity incident);
        Task<IEnumerable<IncidentEntity>> GetByUserIdAsync(int userId);
    }
}
