namespace HospitalApi.DTOs;

/// <summary>Payload for booking a new appointment.</summary>
public class CreateAppointmentDto
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Payload for updating an existing appointment (status / date / notes).</summary>
public class UpdateAppointmentDto
{
    public DateTime AppointmentDate { get; set; }
    /// <summary>Allowed values: Scheduled | Completed | Cancelled</summary>
    public string? Status { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Appointment read response — enriched with patient and doctor names.</summary>
public class AppointmentResponseDto
{
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public int DoctorId { get; set; }
    public string? DoctorName { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? Status { get; set; }
    public string? Notes { get; set; }
}
