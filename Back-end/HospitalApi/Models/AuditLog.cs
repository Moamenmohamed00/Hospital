using System;
using System.Collections.Generic;

namespace HospitalApi.Models;

public partial class AuditLog
{
    public int AuditId { get; set; }

    public string TableName { get; set; } = null!;

    public string OperationType { get; set; } = null!;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? PerformedBy { get; set; }

    public DateTime? ChangedAt { get; set; }
}
