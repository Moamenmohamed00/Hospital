using HospitalApi.DTOs;
using HospitalApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/views")]
[Authorize]
public class ViewsController : ControllerBase
{
    private readonly IViewRepository _repo;
    public ViewsController(IViewRepository repo) => _repo = repo;

    /// <summary>Completed appointments view. Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("completed-appointments")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> CompletedAppointments(
        [FromQuery] PaginationParams pagination,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
        => Ok(await _repo.GetCompletedAppointmentsAsync(pagination, fromDate, toDate));

    /// <summary>Daily appointments summary view. Roles: Admin, Receptionist, Accountant</summary>
    [HttpGet("daily-summary")]
    [Authorize(Roles = "Admin,Receptionist,Accountant")]
    public async Task<IActionResult> DailySummary(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate)
        => Ok(await _repo.GetDailyAppointmentsSummaryAsync(fromDate, toDate));

    /// <summary>Department-doctors view. Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("department-doctors")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> DepartmentDoctors()
        => Ok(await _repo.GetDepartmentDoctorsAsync());

    /// <summary>Doctor schedule view. Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("doctor-schedule")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> DoctorSchedule(
        [FromQuery] PaginationParams pagination,
        [FromQuery] int? doctorId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? status)
        => Ok(await _repo.GetDoctorScheduleAsync(pagination, doctorId, fromDate, toDate, status));

    /// <summary>Patient medical history view filtered by patient ID. Roles: Admin, Doctor, Receptionist</summary>
    [HttpGet("patient-history/{patientId:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> PatientHistory(
        int patientId,
        [FromQuery] PaginationParams pagination)
        => Ok(await _repo.GetPatientMedicalHistoryAsync(patientId, pagination));

    /// <summary>Unpaid bills view. Roles: Admin, Accountant, Receptionist</summary>
    [HttpGet("unpaid-bills")]
    [Authorize(Roles = "Admin,Accountant,Receptionist")]
    public async Task<IActionResult> UnpaidBills([FromQuery] PaginationParams pagination)
        => Ok(await _repo.GetUnpaidBillsAsync(pagination));
}
