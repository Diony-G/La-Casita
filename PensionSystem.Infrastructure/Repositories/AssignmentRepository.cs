using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Interfaces;
using PensionSystem.Persistence.context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PensionSystem.Infrastructure.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly PensionSystemDbContext _context;

        public AssignmentRepository(PensionSystemDbContext context)
        {
            _context = context;
        }

        public async Task<List<Assignment>> GetAllAsync()
            => await _context.Assignments
                .Include(a => a.Room)
                .Include(a => a.Student)
                .ToListAsync();

        public async Task<Assignment?> GetByIdAsync(int id)
            => await _context.Assignments.FindAsync(id);

        public async Task<Assignment> CreateAsync(Assignment assignment)
        {
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task UpdateAsync(Assignment assignment)
        {
            _context.Assignments.Update(assignment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment != null)
            {
                _context.Assignments.Remove(assignment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Assignment> GetActiveByStudentAsync(int studentId)
        {
            return await _context.Assignments
                .Include(a => a.Room)
                .FirstOrDefaultAsync(a =>
                a.StudentId == studentId &&
                a.CheckOut == null);
        }
    }
}
