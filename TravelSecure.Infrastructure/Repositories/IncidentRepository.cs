using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelSecure.Core.Entities;
using TravelSecure.Core.Interfaces;
using TravelSecure.Infrastructure.Data;

namespace TravelSecure.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio de incidentes que persiste IncidentEntity usando EF Core.
    /// </summary>
    public class IncidentRepository : IIncidentRepository
    {
        private readonly AppDbContext _context;

        public IncidentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(IncidentEntity incident)
        {
            await _context.IncidentEntity.AddAsync(incident);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<IncidentEntity>> GetByUserIdAsync(int userId)
        {
            return await _context.IncidentEntity
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
    }
}
