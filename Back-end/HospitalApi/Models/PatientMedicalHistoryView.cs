using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class PatientMedicalHistoryView
{
    public int PatientId { get; set; }

    public string PatientName { get; set; } = null!;

    public string DoctorName { get; set; } = null!;

    public string? Diagnosis { get; set; }

    public string? Treatment { get; set; }

    public string? VisitNotes { get; set; }

    public DateTime? CreatedAt { get; set; }
}
