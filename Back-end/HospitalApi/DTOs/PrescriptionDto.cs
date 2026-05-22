namespace HospitalApi.DTOs;

/// <summary>Payload for creating a new prescription.</summary>
public class CreatePrescriptionDto
{
    public int RecordId { get; set; }
    public string MedicationName { get; set; } = null!;
    public string? Dosage { get; set; }
    public string? Instructions { get; set; }
}

/// <summary>Prescription read response.</summary>
public class PrescriptionResponseDto
{
    public int PrescriptionId { get; set; }
    public int RecordId { get; set; }
    public string MedicationName { get; set; } = null!;
    public string? Dosage { get; set; }
    public string? Instructions { get; set; }
}
