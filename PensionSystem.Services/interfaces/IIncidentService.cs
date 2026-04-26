using PensionSystem.Domain.Dtos;
using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Services.interfaces
{
    public interface IIncidentService
    {
        Task<Incident> CreateAsync(Incident incident);
        Task UpdateStatusAsync(int incidentId, IncidentStatus status);

        Task<IEnumerable<Incident>> GetPendingAsync();
    }
}
