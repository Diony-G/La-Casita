using Microsoft.AspNetCore.Mvc;
using PensionSystem.Services.Interfaces;
using PensionSystem.Domain.Dtos;

namespace PensionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetSummary()
        => Ok(await _service.GetSummaryAsync());
}