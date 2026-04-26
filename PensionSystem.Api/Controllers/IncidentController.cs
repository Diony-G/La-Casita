using Microsoft.AspNetCore.Mvc;
using PensionSystem.Domain.Dtos;
using PensionSystem.Domain.Entities;
using PensionSystem.Domain.Enums;
using PensionSystem.Services.interfaces;
using PensionSystem.Services.Interfaces;

namespace PensionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly IIncidentService _service;

    public IncidentsController(IIncidentService service)
    {
        _service = service;
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    => Ok(await _service.GetPendingAsync());

    [HttpPost]
    public async Task<Incident> CreateAsync(Incident incident)
    {
        var dto = new Incident
        {
            Description = incident.Description,
        };
        await _service.CreateAsync(dto);
        return dto;
    }

        [HttpPut("{id}/resolve")]
    public async Task<IActionResult> Resolve(int id)
    {
        await _service.UpdateStatusAsync(id, IncidentStatus.Resolved); 
        return NoContent();
    }
}