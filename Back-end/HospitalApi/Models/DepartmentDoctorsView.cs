using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class DepartmentDoctorsView
{
    public int DoctorId { get; set; }

    public string FullName { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public decimal? Salary { get; set; }

    public string DepartmentName { get; set; } = null!;

    public string? Location { get; set; }
}
