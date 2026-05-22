namespace HospitalApi.DTOs;

/// <summary>Payload for creating a new medical record.</summary>
public class CreateMedicalRecordDto
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int AppointmentId { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
    public string? VisitNotes { get; set; }
}

/// <summary>Payload for updating an existing medical record.</summary>
public class UpdateMedicalRecordDto
{
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
    public string? VisitNotes { get; set; }
}

/// <summary>Medical record read response — enriched with names.</summary>
public class MedicalRecordResponseDto
{
    public int RecordId { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public int DoctorId { get; set; }
    public string? DoctorName { get; set; }
    public int AppointmentId { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
    public string? VisitNotes { get; set; }
    public DateTime? CreatedAt { get; set; }
}
