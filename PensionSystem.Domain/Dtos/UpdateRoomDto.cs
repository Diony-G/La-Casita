using PensionSystem.Domain.Enums;

namespace PensionSystem.Domain.Dtos
{
    public class UpdateRoomDto
    {
        public string Number { get; set; }
        public int Capacity { get; set; }
        public RoomStatus Status { get; set; }
    }
}