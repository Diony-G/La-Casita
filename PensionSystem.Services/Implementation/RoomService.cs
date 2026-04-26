using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Interfaces;
using PensionSystem.Services.Interfaces;

namespace PensionSystem.Services.Implementations;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _repo;

    public RoomService(IRoomRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Room>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task<Room?> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<Room> CreateAsync(Room room)
        => await _repo.CreateAsync(room);

    public async Task UpdateAsync(Room room)
    {
        var existing = await _repo.GetByIdAsync(room.Id);

        if (existing == null)
            throw new Exception("Habitación no encontrada");

        existing.Number = room.Number;
        existing.Capacity = room.Capacity;
        existing.Status = room.Status;

        await _repo.UpdateAsync(existing);
    }


    public async Task DeleteAsync(int id)
        => await _repo.DeleteAsync(id);
}
