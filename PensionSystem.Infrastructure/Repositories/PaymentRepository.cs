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
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PensionSystemDbContext _context;

        public PaymentRepository(PensionSystemDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetAllAsync()
            => await _context.Payments.ToListAsync();

        public async Task<Payment?> GetByIdAsync(int id)
            => await _context.Payments.FindAsync(id);

        public async Task<List<Payment>> GetByStudentAsync(int studentId)
        {
            return await _context.Payments
                .Where(p => p.StudentId == studentId)
                .ToListAsync();
        }

        public async Task CreateAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Payment payment)
        {
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> CountTodayAsync()
        {
            var today = DateTime.Today;

            return await _context.Payments
                .CountAsync(p => p.Date.Date == today);
        }
    }
}
