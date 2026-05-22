namespace HospitalApi.Dapper;

/// <summary>
/// Dapper layer for all non-EF database objects:
/// Stored Procedures, Scalar Functions, and Table-Valued Functions.
///
/// Triggers are NOT called here — they fire automatically on the SQL Server
/// side when EF Core / Dapper mutate the underlying tables.
/// </summary>
public interface IHospitalDapperRepository
{
    // ── Stored Procedures ──────────────────────────────────────────────────

    /// <summary>
    /// SP: AddNewPatient — inserts a patient after checking national_id uniqueness.
    /// Returns false if national_id already exists (SP uses PRINT + RETURN, not throw).
    /// </summary>
    Task AddNewPatientAsync(
        string fullName,
        DateOnly dateOfBirth,
        string? gender,
        string? phoneNumber,
        string? address,
        string nationalId,
        string? bloodType);

    /// <summary>
    /// SP: BookAppointment — validates patient/doctor existence and prevents
    /// overlapping Scheduled appointments before inserting.
    /// </summary>
    Task BookAppointmentAsync(
        int patientId,
        int doctorId,
        DateTime appointmentDate,
        string? notes);

    /// <summary>
    /// SP: GenerateBill — creates a new Unpaid bill for the given patient.
    /// </summary>
    Task GenerateBillAsync(int patientId, decimal totalAmount);

    /// <summary>
    /// SP: GetDoctorSchedule — returns all appointments for a doctor ordered by date.
    /// </summary>
    Task<IEnumerable<DoctorScheduleResult>> GetDoctorScheduleAsync(int doctorId);

    /// <summary>
    /// SP: SearchPatient — searches by full_name OR national_id (LIKE %keyword%).
    /// </summary>
    Task<IEnumerable<PatientSearchResult>> SearchPatientAsync(string keyword);

    // ── Scalar Functions ───────────────────────────────────────────────────

    /// <summary>
    /// Scalar fn: CalculateTotalBills(@patient_id) → DECIMAL(10,2)
    /// Returns sum of all bills for the patient (0 if none).
    /// </summary>
    Task<decimal> CalculateTotalBillsAsync(int patientId);

    /// <summary>
    /// Scalar fn: CountDoctorAppointments(@doctor_id) → INT
    /// Returns total appointment count for the doctor (all statuses).
    /// </summary>
    Task<int> CountDoctorAppointmentsAsync(int doctorId);

    /// <summary>
    /// Scalar fn: GetPatientAge(@date_of_birth) → INT
    /// Returns the age in years calculated from the given date.
    /// </summary>
    Task<int> GetPatientAgeAsync(DateOnly dateOfBirth);

    // ── Table-Valued Functions ─────────────────────────────────────────────

    /// <summary>
    /// TVF: GetPatientAppointments(@patient_id)
    /// Returns appointment_id, doctor_name, appointment_date, status, notes.
    /// </summary>
    Task<IEnumerable<PatientAppointmentResult>> GetPatientAppointmentsAsync(int patientId);

    /// <summary>
    /// TVF: GetDoctorPatients(@doctor_id)
    /// Returns distinct patients (patient_id, full_name, phone_number, blood_type)
    /// who have had at least one appointment with this doctor.
    /// </summary>
    Task<IEnumerable<DoctorPatientResult>> GetDoctorPatientsAsync(int doctorId);
}
