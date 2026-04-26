using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Entities;

namespace PensionSystem.Domain.Interfaces;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
    Task<Student> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student entity);
    Task UpdateAsync(Student entity);
    Task DeleteAsync(int id);
}