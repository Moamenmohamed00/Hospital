using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class CompletedAppointmentsView
{
    public int AppointmentId { get; set; }

    public string PatientName { get; set; } = null!;

    public string DoctorName { get; set; } = null!;

    public DateTime AppointmentDate { get; set; }

    public string? Notes { get; set; }

    public string? Status { get; set; }
}
