using Microsoft.AspNetCore.Mvc;
using PensionSystem.Services.interfaces;


namespace PensionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _service;

    public AssignmentsController(IAssignmentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Assign(int studentId, int roomId) { 
        await _service.AssignRoomAsync(studentId, roomId, DateTime.UtcNow);
        return Ok();
    }


    [HttpPut("checkout/{assignmentId}")]
    public async Task<IActionResult> Checkout(int assignmentId)
    {
        await _service.CheckOutAsync(assignmentId, DateTime.UtcNow);
        return NoContent();
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetActiveByStudent(int studentId)
    {
        var assignment = await _service.GetActiveByStudentAsync(studentId);
        if (assignment == null) return NotFound();
        return Ok(assignment);
    }
}
