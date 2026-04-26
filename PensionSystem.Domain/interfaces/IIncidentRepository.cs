using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Entities;

public interface IIncidentRepository
{
    Task<List<Incident>> GetAllAsync();
    Task<Incident> GetByIdAsync(int id);
    Task<Incident> CreateAsync(Incident entity);
    Task UpdateAsync(Incident entity);
    Task<int> CountPendingAsync();
    Task<IEnumerable<Incident>> GetPendingAsync();
}