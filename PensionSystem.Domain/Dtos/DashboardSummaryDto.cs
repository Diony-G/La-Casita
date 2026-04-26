namespace PensionSystem.Domain.Dtos
{
    public class DashboardSummaryDto
    {
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int PendingIncidents { get; set; }
        public decimal PaymentsToday { get; set; }
    }
}
