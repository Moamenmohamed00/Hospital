namespace HospitalApi.Dapper;

// ─── Stored Procedure Results ──────────────────────────────────────────────

/// <summary>
/// Row returned by SP: GetDoctorSchedule(@doctor_id)
/// </summary>
public class DoctorScheduleResult
{
    public int AppointmentId { get; set; }
    public string PatientName { get; set; } = null!;
    public DateTime AppointmentDate { get; set; }
    public string? Status { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Row returned by SP: SearchPatient(@keyword)
/// Maps the full Patients table columns.
/// </summary>
public class PatientSearchResult
{
    public int PatientId { get; set; }
    public string FullName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string NationalId { get; set; } = null!;
    public string? BloodType { get; set; }
}

// ─── Table-Valued Function Results ────────────────────────────────────────

/// <summary>
/// Row returned by TVF: GetPatientAppointments(@patient_id)
/// SELECT appointment_id, doctor_name, appointment_date, status, notes
/// </summary>
public class PatientAppointmentResult
{
    public int AppointmentId { get; set; }
    public string DoctorName { get; set; } = null!;
    public DateTime AppointmentDate { get; set; }
    public string? Status { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Row returned by TVF: GetDoctorPatients(@doctor_id)
/// SELECT patient_id, full_name, phone_number, blood_type
/// </summary>
public class DoctorPatientResult
{
    public int PatientId { get; set; }
    public string FullName { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string? BloodType { get; set; }
}

// ─── Trigger Info ──────────────────────────────────────────────────────────
// NOTE: Triggers fire automatically on the SQL Server side — they are NOT
// called directly. They are invoked when EF Core / Dapper mutates data:
//
//   trg_AuditAppointments           → fires on Appointments INSERT/UPDATE/DELETE
//   trg_PreventOverlappingAppts     → fires on Appointments INSERT (blocks overlap)
//   trg_AuditDepartments            → fires on Departments INSERT/UPDATE/DELETE
//   trg_AuditDoctors                → fires on Doctors    INSERT/UPDATE/DELETE
//   trg_AuditPatients               → fires on Patients   INSERT/UPDATE/DELETE
//   trg_PreventPatientDeletion      → fires on Patients   DELETE (blocks deletion
//                                     if patient has appointments/bills)
//
// When the trigger fires it writes to Audit_Logs — query that via AuditLogRepository.
