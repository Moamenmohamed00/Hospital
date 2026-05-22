namespace HospitalApi.DTOs;

/// <summary>Payload for generating a new bill.</summary>
public class CreateBillDto
{
    public int PatientId { get; set; }
    public decimal TotalAmount { get; set; }
}

/// <summary>Payload for updating payment status only.</summary>
public class UpdateBillPaymentDto
{
    /// <summary>Allowed values: Unpaid | Paid | Partially Paid</summary>
    public string PaymentStatus { get; set; } = null!;
}

/// <summary>Bill read response — enriched with patient name.</summary>
public class BillResponseDto
{
    public int BillId { get; set; }
    public int PatientId { get; set; }
    public string? PatientName { get; set; }
    public decimal? TotalAmount { get; set; }
    public string? PaymentStatus { get; set; }
    public DateTime? IssuedDate { get; set; }
}
