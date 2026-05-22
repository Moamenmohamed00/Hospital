using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class DoctorScheduleView
{
    public int AppointmentId { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = null!;

    public int PatientId { get; set; }

    public string PatientName { get; set; } = null!;

    public DateTime AppointmentDate { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }
}
