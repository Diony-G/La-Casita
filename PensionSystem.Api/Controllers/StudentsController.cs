using Microsoft.AspNetCore.Mvc;
using PensionSystem.Services.Interfaces;
using PensionSystem.Domain.Dtos;
using PensionSystem.Domain.Entities;

namespace PensionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto? dto)
    { 
        var studentEntity = new Student
        {
            FullName = dto.FullName,
            Document = dto.Document,
            Career = dto.Career,
            IsActive = true
        };
        var student = await _service.CreateAsync(studentEntity);
        return Ok(student);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        var student = new Student
        {
            Id = id,
            FullName = dto.FullName,
            Document = dto.Document,
            Career = dto.Career,
            IsActive = dto.IsActive
        };
        await _service.UpdateAsync(student);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}