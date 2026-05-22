using HospitalApi.DTOs;
using HospitalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/medical-records")]
[Authorize(Roles = "Admin,Doctor")]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _service;

    public MedicalRecordsController(IMedicalRecordService service) => _service = service;

    /// <summary>Get medical records (paginated). Roles: Admin, Doctor</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams p)
        => Ok(await _service.GetAllPagedAsync(p));

    /// <summary>Get medical record by ID. Roles: Admin, Doctor</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var record = await _service.GetByIdAsync(id);
        return record is null ? NotFound() : Ok(record);
    }

    /// <summary>Create a medical record for a completed appointment. Roles: Admin, Doctor</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMedicalRecordDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.RecordId }, created);
    }

    /// <summary>Update diagnosis / treatment / visit notes. Roles: Admin, Doctor</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalRecordDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }
}
