using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class Bill
{
    public int BillId { get; set; }

    public int PatientId { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? IssuedDate { get; set; }

    public virtual Patient Patient { get; set; } = null!;
}
