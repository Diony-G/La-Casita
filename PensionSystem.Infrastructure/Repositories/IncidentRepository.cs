using PensionSystem.Domain.Entities;
using PensionSystem.Persistence.context;
using PensionSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PensionSystem.Infrastructure.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly PensionSystemDbContext _context;

        public IncidentRepository(PensionSystemDbContext context)
        {
            _context = context;
        }

        public async Task<List<Incident>> GetAllAsync()
            => await _context.Incidents.ToListAsync();

        public async Task<Incident?> GetByIdAsync(int id)
            => await _context.Incidents.FindAsync(id);

        public async Task<Incident> CreateAsync(Incident incident)
        {
            _context.Incidents.Add(incident);
            await _context.SaveChangesAsync();
            return incident;
        }

        public async Task UpdateAsync(Incident incident)
        {
            _context.Incidents.Update(incident);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);
            if (incident != null)
            {
                _context.Incidents.Remove(incident);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> CountPendingAsync()
        {
            return await _context.Incidents
            .CountAsync(i => i.Status != IncidentStatus.Resolved);
        }

        public async Task<IEnumerable<Incident>> GetPendingAsync()
        {
            return await _context.Incidents
            .Where(i => i.Status != IncidentStatus.Resolved)
            .ToListAsync();
        }
    }
}
