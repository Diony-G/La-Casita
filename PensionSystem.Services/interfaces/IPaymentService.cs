using PensionSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Services.interfaces
{
    public interface IPaymentService
    {
        Task RegisterPaymentAsync(Payment payment);
        Task<List<Payment>> GetPaymentsByStudentAsync(int studentId);
    }
}
