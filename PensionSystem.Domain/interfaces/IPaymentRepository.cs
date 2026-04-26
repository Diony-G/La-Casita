using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PensionSystem.Domain.Entities;

namespace PensionSystem.Domain.Interfaces;

public interface IPaymentRepository
{
    Task<List<Payment>> GetByStudentAsync(int studentId);
    Task CreateAsync(Payment entity);
    Task<int> CountTodayAsync();
}