using HospitalApi.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/functions")]
[Authorize]
public class FunctionsController : ControllerBase
{
    private readonly IHospitalDapperRepository _dapper;
    public FunctionsController(IHospitalDapperRepository dapper) => _dapper = dapper;

    /// <summary>Scalar fn: CalculateTotalBills — sum of all bills for a patient.
    /// Roles: Admin, Accountant</summary>
    [HttpGet("total-bills/{patientId:int}")]
    [Authorize(Roles = "Admin,Accountant")]
    public async Task<IActionResult> TotalBills(int patientId)
    {
        var total = await _dapper.CalculateTotalBillsAsync(patientId);
        return Ok(new { patientId, totalBills = total });
    }

    /// <summary>Scalar fn: CountDoctorAppointments — total appointment count for a doctor.
    /// Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("doctor-appointment-count/{doctorId:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> DoctorAppointmentCount(int doctorId)
    {
        var count = await _dapper.CountDoctorAppointmentsAsync(doctorId);
        return Ok(new { doctorId, appointmentCount = count });
    }

    /// <summary>Scalar fn: GetPatientAge — calculates age from date of birth.
    /// Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("patient-age")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> PatientAge([FromQuery] DateOnly dateOfBirth)
    {
        var age = await _dapper.GetPatientAgeAsync(dateOfBirth);
        return Ok(new { dateOfBirth, age });
    }

    /// <summary>TVF: GetPatientAppointments — appointments for a patient with doctor names.
    /// Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("patient-appointments/{patientId:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> PatientAppointments(int patientId)
        => Ok(await _dapper.GetPatientAppointmentsAsync(patientId));

    /// <summary>TVF: GetDoctorPatients — distinct patients treated by a doctor.
    /// Roles: Admin, Receptionist, Doctor</summary>
    [HttpGet("doctor-patients/{doctorId:int}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> DoctorPatients(int doctorId)
        => Ok(await _dapper.GetDoctorPatientsAsync(doctorId));
}
