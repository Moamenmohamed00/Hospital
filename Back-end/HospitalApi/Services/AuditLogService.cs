using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repo;

    public AuditLogService(IAuditLogRepository repo) => _repo = repo;

    public async Task<IEnumerable<AuditLogResponseDto>> GetAllAsync()
    {
        var logs = await _repo.GetAllAsync();
        return logs.Select(ToDto);
    }

    public async Task<IEnumerable<AuditLogResponseDto>> GetByTableAsync(string tableName)
    {
        var logs = await _repo.GetByTableAsync(tableName);
        return logs.Select(ToDto);
    }

    public async Task<IEnumerable<AuditLogResponseDto>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var logs = await _repo.GetByDateRangeAsync(from, to);
        return logs.Select(ToDto);
    }

    // ── Mapping ────────────────────────────────────────────────────────────
    private static AuditLogResponseDto ToDto(AuditLog a) => new()
    {
        AuditId       = a.AuditId,
        TableName     = a.TableName,
        OperationType = a.OperationType,
        OldValue      = a.OldValue,
        NewValue      = a.NewValue,
        PerformedBy   = a.PerformedBy,
        ChangedAt     = a.ChangedAt
    };
}
