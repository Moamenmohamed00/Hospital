using HospitalApi.Dapper;
using HospitalApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/sp")]
[Authorize]
public class StoredProceduresController : ControllerBase
{
    private readonly IHospitalDapperRepository _dapper;
    public StoredProceduresController(IHospitalDapperRepository dapper) => _dapper = dapper;

    /// <summary>SP: AddNewPatient — validates national_id uniqueness then inserts.
    /// Roles: Admin, Receptionist</summary>
    [HttpPost("add-patient")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> AddPatient([FromBody] CreatePatientDto dto)
    {
        await _dapper.AddNewPatientAsync(
            dto.FullName, dto.DateOfBirth, dto.Gender,
            dto.PhoneNumber, dto.Address, dto.NationalId, dto.BloodType);
        return Ok(new { message = "Patient added via stored procedure." });
    }

    /// <summary>SP: BookAppointment — validates patient/doctor and prevents overlap.
    /// Roles: Admin, Receptionist</summary>
    [HttpPost("book-appointment")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> BookAppointment([FromBody] CreateAppointmentDto dto)
    {
        await _dapper.BookAppointmentAsync(
            dto.PatientId, dto.DoctorId, dto.AppointmentDate, dto.Notes);
        return Ok(new { message = "Appointment booked via stored procedure." });
    }

    /// <summary>SP: GenerateBill — creates an Unpaid bill for the patient.
    /// Roles: Admin, Accountant, Receptionist</summary>
    [HttpPost("generate-bill")]
    [Authorize(Roles = "Admin,Accountant,Receptionist")]
    public async Task<IActionResult> GenerateBill([FromBody] CreateBillDto dto)
    {
        await _dapper.GenerateBillAsync(dto.PatientId, dto.TotalAmount);
        return Ok(new { message = "Bill generated via stored procedure." });
    }

    /// <summary>SP: GetDoctorSchedule — returns appointments for a doctor ordered by date.
    /// Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("doctor-schedule/{doctorId:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> GetDoctorSchedule(int doctorId)
        => Ok(await _dapper.GetDoctorScheduleAsync(doctorId));

    /// <summary>SP: SearchPatient — searches by name or national_id (LIKE %keyword%).
    /// Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("search-patient")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> SearchPatient([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "keyword is required." });
        return Ok(await _dapper.SearchPatientAsync(keyword));
    }
}
