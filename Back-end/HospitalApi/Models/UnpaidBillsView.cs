using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class UnpaidBillsView
{
    public int BillId { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = null!;

    public decimal? TotalAmount { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? IssuedDate { get; set; }
}
