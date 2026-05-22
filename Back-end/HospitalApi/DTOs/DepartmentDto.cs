namespace HospitalApi.DTOs;

/// <summary>Payload for creating a new department.</summary>
public class CreateDepartmentDto
{
    public string DepartmentName { get; set; } = null!;
    public string? Location { get; set; }
}

/// <summary>Payload for updating an existing department.</summary>
public class UpdateDepartmentDto
{
    public string DepartmentName { get; set; } = null!;
    public string? Location { get; set; }
}

/// <summary>Department read response.</summary>
public class DepartmentResponseDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = null!;
    public string? Location { get; set; }
}
