using Microsoft.AspNetCore.Mvc;
using PensionSystem.Domain.Dtos;
using PensionSystem.Domain.Entities;
using PensionSystem.Services.interfaces;
using PensionSystem.Services.Interfaces;

namespace PensionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePaymentDto dto)
    {
        var payment = new Payment
        {
            StudentId = dto.StudentId,
            Amount = dto.Amount,
            Date = DateTime.Now // Puedes ajustar esto si el servicio lo sobreescribe
        };
        await _service.RegisterPaymentAsync(payment);
        return Ok();
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetByStudent(int studentId)
        => Ok(await _service.GetPaymentsByStudentAsync(studentId));
}