using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Entities;

namespace PensionSystem.Domain.Interfaces;

public interface IAssignmentRepository
{
    Task<List<Assignment>> GetAllAsync();
    Task<Assignment> GetByIdAsync(int id);
    Task<Assignment> CreateAsync(Assignment entity);
    Task UpdateAsync(Assignment entity);
    Task<Assignment?> GetActiveByStudentAsync(int studentId);
}