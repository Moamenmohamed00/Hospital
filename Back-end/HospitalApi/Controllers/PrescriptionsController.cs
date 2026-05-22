using HospitalApi.DTOs;
using HospitalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/prescriptions")]
[Authorize(Roles = "Admin,Doctor")]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _service;

    public PrescriptionsController(IPrescriptionService service) => _service = service;

    /// <summary>Get all prescriptions. Roles: Admin, Doctor</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    /// <summary>Get prescription by ID. Roles: Admin, Doctor</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var prescription = await _service.GetByIdAsync(id);
        return prescription is null ? NotFound() : Ok(prescription);
    }

    /// <summary>Get all prescriptions for a medical record. Roles: Admin, Doctor</summary>
    [HttpGet("record/{recordId:int}")]
    public async Task<IActionResult> GetByRecord(int recordId)
        => Ok(await _service.GetByRecordIdAsync(recordId));

    /// <summary>Add a prescription to a medical record. Roles: Admin, Doctor</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePrescriptionDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.PrescriptionId }, created);
    }

    /// <summary>Delete a prescription. Roles: Admin, Doctor</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
