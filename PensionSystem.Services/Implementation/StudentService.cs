using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Interfaces;
using PensionSystem.Services.Interfaces;

namespace PensionSystem.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;

    public StudentService(IStudentRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Student>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task<Student?> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<Student> CreateAsync(Student student)
        => await _repo.CreateAsync(student);

    public async Task UpdateAsync(Student student)
    {
        var existing = await _repo.GetByIdAsync(student.Id);
        if (existing == null)
        {
            throw new Exception("Estudiante no encontrado");
        }
        existing.FullName = student.FullName;
        existing.Document = student.Document;
        existing.Career = student.Career;
        existing.IsActive = student.IsActive;

        await _repo.UpdateAsync(student);
    }

    public async Task DeleteAsync(int id)
        => await _repo.DeleteAsync(id);
}