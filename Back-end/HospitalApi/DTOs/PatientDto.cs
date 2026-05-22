namespace HospitalApi.DTOs;

/// <summary>Payload for creating a new patient.</summary>
public class CreatePatientDto
{
    public string FullName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }          // "Male" | "Female"
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string NationalId { get; set; } = null!;
    public string? BloodType { get; set; }
}

/// <summary>Payload for updating an existing patient.</summary>
public class UpdatePatientDto
{
    public string FullName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? BloodType { get; set; }
}

/// <summary>Safe read-only response — no sensitive internal IDs leaked.</summary>
public class PatientResponseDto
{
    public int PatientId { get; set; }
    public string FullName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string NationalId { get; set; } = null!;
    public string? BloodType { get; set; }
}
