namespace HospitalApi.DTOs;

/// <summary>Payload for creating a new doctor.</summary>
public class CreateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Specialization { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public decimal? Salary { get; set; }
    public int DepartmentId { get; set; }
}

/// <summary>Payload for updating an existing doctor.</summary>
public class UpdateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Specialization { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public decimal? Salary { get; set; }
    public int DepartmentId { get; set; }
}

/// <summary>Doctor read response — includes department name for convenience.</summary>
public class DoctorResponseDto
{
    public int DoctorId { get; set; }
    public string FullName { get; set; } = null!;
    public string Specialization { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public decimal? Salary { get; set; }
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }   // joined from Department
}
