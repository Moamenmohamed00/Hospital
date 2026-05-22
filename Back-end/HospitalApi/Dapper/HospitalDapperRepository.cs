using System.Data;
using Dapper;

namespace HospitalApi.Dapper;

/// <summary>
/// Dapper implementation.
/// Uses IDbConnection (SqlConnection) registered as Scoped in Program.cs.
///
/// SP calls     → CommandType.StoredProcedure via Dapper ExecuteAsync / QueryAsync
/// Scalar fns   → SELECT dbo.FunctionName(@param) via ExecuteScalarAsync
/// TVFs         → SELECT * FROM dbo.FunctionName(@param) via QueryAsync
/// </summary>
public class HospitalDapperRepository : IHospitalDapperRepository
{
    private readonly IDbConnection _db;

    public HospitalDapperRepository(IDbConnection db)
    {
        _db = db;
    }

    // ──────────────────────────────────────────────────────────────────────
    // Stored Procedures
    // ──────────────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task AddNewPatientAsync(
        string fullName,
        DateOnly dateOfBirth,
        string? gender,
        string? phoneNumber,
        string? address,
        string nationalId,
        string? bloodType)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@full_name",    fullName);
        parameters.Add("@date_of_birth", dateOfBirth.ToDateTime(TimeOnly.MinValue), DbType.DateTime);
        parameters.Add("@gender",       gender);
        parameters.Add("@phone_number", phoneNumber);
        parameters.Add("@address",      address);
        parameters.Add("@national_id",  nationalId);
        parameters.Add("@blood_type",   bloodType);

        await _db.ExecuteAsync(
            "AddNewPatient",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    /// <inheritdoc/>
    public async Task BookAppointmentAsync(
        int patientId,
        int doctorId,
        DateTime appointmentDate,
        string? notes)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@patient_id",       patientId);
        parameters.Add("@doctor_id",         doctorId);
        parameters.Add("@appointment_date",  appointmentDate, DbType.DateTime);
        parameters.Add("@notes",             notes);

        await _db.ExecuteAsync(
            "BookAppointment",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    /// <inheritdoc/>
    public async Task GenerateBillAsync(int patientId, decimal totalAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@patient_id",   patientId);
        parameters.Add("@total_amount", totalAmount, DbType.Decimal);

        await _db.ExecuteAsync(
            "GenerateBill",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DoctorScheduleResult>> GetDoctorScheduleAsync(int doctorId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@doctor_id", doctorId);

        return await _db.QueryAsync<DoctorScheduleResult>(
            "GetDoctorSchedule",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<PatientSearchResult>> SearchPatientAsync(string keyword)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@keyword", keyword);

        return await _db.QueryAsync<PatientSearchResult>(
            "SearchPatient",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // ──────────────────────────────────────────────────────────────────────
    // Scalar Functions
    // Syntax: SELECT dbo.FunctionName(@param)
    // ──────────────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<decimal> CalculateTotalBillsAsync(int patientId)
    {
        var result = await _db.ExecuteScalarAsync<decimal>(
            "SELECT dbo.CalculateTotalBills(@patient_id)",
            new { patient_id = patientId });

        return result;
    }

    /// <inheritdoc/>
    public async Task<int> CountDoctorAppointmentsAsync(int doctorId)
    {
        var result = await _db.ExecuteScalarAsync<int>(
            "SELECT dbo.CountDoctorAppointments(@doctor_id)",
            new { doctor_id = doctorId });

        return result;
    }

    /// <inheritdoc/>
    public async Task<int> GetPatientAgeAsync(DateOnly dateOfBirth)
    {
        // SQL Server DATE parameter — convert DateOnly to DateTime
        var dob = dateOfBirth.ToDateTime(TimeOnly.MinValue);

        var result = await _db.ExecuteScalarAsync<int>(
            "SELECT dbo.GetPatientAge(@date_of_birth)",
            new { date_of_birth = dob });

        return result;
    }

    // ──────────────────────────────────────────────────────────────────────
    // Table-Valued Functions
    // Syntax: SELECT * FROM dbo.FunctionName(@param)
    // ──────────────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<IEnumerable<PatientAppointmentResult>> GetPatientAppointmentsAsync(int patientId)
    {
        return await _db.QueryAsync<PatientAppointmentResult>(
            "SELECT * FROM dbo.GetPatientAppointments(@patient_id)",
            new { patient_id = patientId });
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DoctorPatientResult>> GetDoctorPatientsAsync(int doctorId)
    {
        return await _db.QueryAsync<DoctorPatientResult>(
            "SELECT * FROM dbo.GetDoctorPatients(@doctor_id)",
            new { doctor_id = doctorId });
    }
}
