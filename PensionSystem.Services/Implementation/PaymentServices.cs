using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Interfaces;
using PensionSystem.Services.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Services.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;

        public PaymentService(IPaymentRepository repo)
        {
            _repo = repo;
        }

        public async Task RegisterPaymentAsync(Payment payment)
        {
            payment.Date = DateTime.Now;
            await _repo.CreateAsync(payment);
        }

        public async Task<List<Payment>> GetPaymentsByStudentAsync(int studentId)
        {
            return await _repo.GetByStudentAsync(studentId);
        }
    }
}
