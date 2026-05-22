using HospitalApi.DTOs;
using HospitalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service) => _service = service;

    /// <summary>Get appointments (paginated). Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams p)
        => Ok(await _service.GetAllPagedAsync(p));

    /// <summary>Get appointment by ID. Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> GetById(int id)
    {
        var appointment = await _service.GetByIdAsync(id);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    /// <summary>Book a new appointment. Roles: Admin, Receptionist
    /// Note: trg_PreventOverlappingAppointments fires on the DB side.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.AppointmentId }, created);
    }

    /// <summary>Update appointment (date / status / notes). Roles: Admin, Receptionist, Doctor</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Cancel / delete an appointment. Roles: Admin, Receptionist</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
