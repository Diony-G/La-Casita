using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Enums;
using PensionSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PensionSystem.Services.interfaces;

namespace PensionSystem.Services.Implementation
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAssignmentRepository _assignmentRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly IStudentRepository _studentRepo;

        public AssignmentService(
            IAssignmentRepository assignmentRepo,
            IRoomRepository roomRepo,
            IStudentRepository studentRepo)
        {
            _assignmentRepo = assignmentRepo;
            _roomRepo = roomRepo;
            _studentRepo = studentRepo;
        }

        public async Task AssignRoomAsync(int studentId, int roomId, DateTime checkIn)
        {
            var room = await _roomRepo.GetByIdAsync(roomId);
            if (room.Status != RoomStatus.Available)
                throw new Exception("Room is not available");

            var activeAssignment = await _assignmentRepo.GetActiveByStudentAsync(studentId);
            if (activeAssignment != null)
                throw new Exception("Student already has a room");

            var assignment = new Assignment
            {
                StudentId = studentId,
                RoomId = roomId,
                CheckIn = checkIn
            };

            await _assignmentRepo.CreateAsync(assignment);

            room.Status = RoomStatus.Occupied;
            await _roomRepo.UpdateAsync(room);
        }

        public async Task CheckOutAsync(int assignmentId, DateTime checkOut)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId);
            assignment.CheckOut = checkOut;

            await _assignmentRepo.UpdateAsync(assignment);

            var room = await _roomRepo.GetByIdAsync(assignment.RoomId);
            room.Status = RoomStatus.Available;

            await _roomRepo.UpdateAsync(room);
        }

        public async Task<Assignment> GetActiveByStudentAsync(int studentId)
            => await _assignmentRepo.GetActiveByStudentAsync(studentId);

    }
}
