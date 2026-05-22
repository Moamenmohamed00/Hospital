using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogResponseDto>> GetAllAsync();
    Task<IEnumerable<AuditLogResponseDto>> GetByTableAsync(string tableName);
    Task<IEnumerable<AuditLogResponseDto>> GetByDateRangeAsync(DateTime from, DateTime to);
}
