using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Entities;

namespace PensionSystem.Domain.Interfaces;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<Room> GetByIdAsync(int id);
    Task<Room> CreateAsync(Room entity);
    Task UpdateAsync(Room entity);
    Task DeleteAsync(int id);
    Task<int> CountByStatusAsync(string status);
}