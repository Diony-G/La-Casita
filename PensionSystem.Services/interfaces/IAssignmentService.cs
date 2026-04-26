using PensionSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PensionSystem.Services.interfaces
{
    public interface IAssignmentService
    {
        Task AssignRoomAsync(int studentId, int roomId, DateTime checkIn);
        Task CheckOutAsync(int assignmentId, DateTime checkOut);

        Task<Assignment> GetActiveByStudentAsync(int studentId);
    }
}
