using Microsoft.AspNetCore.Mvc;
using PensionSystem.Domain.Dtos;
using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Enums;
using PensionSystem.Services.interfaces;
using PensionSystem.Services.Interfaces;

namespace PensionSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]


    public class RoomsController : ControllerBase
    {

        private readonly IRoomService _service;


        public RoomsController(IRoomService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto? dto)
        {
            var roomEntity = new Room
            {
                Number = dto.Number,
                Capacity = dto.Capacity,
                Status = RoomStatus.Available
            };

            var room = await _service.CreateAsync(roomEntity);
            return Ok(room);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRoomDto dto)
        {
            var room = new Room
            {
                Id = id,
                Number = dto.Number,
                Capacity = dto.Capacity,
                Status = dto.Status
            };

            await _service.UpdateAsync(room);
            return NoContent();
        }

        [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
        }
    }