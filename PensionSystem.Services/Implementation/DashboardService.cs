using PensionSystem.Domain.Dtos;
using PensionSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class DashboardService : IDashboardService
{
    private readonly IRoomRepository _roomRepo;
    private readonly IIncidentRepository _incidentRepo;
    private readonly IPaymentRepository _paymentRepo;

    public DashboardService(
        IRoomRepository roomRepo,
        IIncidentRepository incidentRepo,
        IPaymentRepository paymentRepo)
    {
        _roomRepo = roomRepo;
        _incidentRepo = incidentRepo;
        _paymentRepo = paymentRepo;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        return new DashboardSummaryDto
        {
            AvailableRooms = await _roomRepo.CountByStatusAsync("Available"),
            OccupiedRooms = await _roomRepo.CountByStatusAsync("Occupied"),
            PendingIncidents = await _incidentRepo.CountPendingAsync(),
            PaymentsToday = await _paymentRepo.CountTodayAsync()
        };
    }
}