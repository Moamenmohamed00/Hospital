using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class DailyAppointmentsSummary
{
    public DateOnly? AppointmentDay { get; set; }

    public int? TotalAppointments { get; set; }

    public int? CompletedAppointments { get; set; }

    public int? CancelledAppointments { get; set; }
}
