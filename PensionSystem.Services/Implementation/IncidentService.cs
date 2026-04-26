using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Enums;
using PensionSystem.Domain.Interfaces;
using PensionSystem.Services.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Services.Implementations;

public class IncidentService : IIncidentService
{
    private readonly IIncidentRepository _repo;

    public IncidentService(IIncidentRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Incident>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task<Incident?> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<Incident> CreateAsync(Incident incident)
        => await _repo.CreateAsync(incident);

    public async Task UpdateStatusAsync(int id, IncidentStatus status)
    {
        var incident = await _repo.GetByIdAsync(id);
        if (incident == null) return;

        incident.Status = status;
        await _repo.UpdateAsync(incident);
    }

    public async Task<IEnumerable<Incident>> GetPendingAsync()
    => await _repo.GetPendingAsync();
}