using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly HospitalManagementSystemContext _context;

    public AuditLogRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AuditLog>> GetAllAsync()
        => await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.ChangedAt)
            .ToListAsync();

    public async Task<IEnumerable<AuditLog>> GetByTableAsync(string tableName)
        => await _context.AuditLogs
            .Where(a => a.TableName == tableName)
            .AsNoTracking()
            .OrderByDescending(a => a.ChangedAt)
            .ToListAsync();

    public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime from, DateTime to)
        => await _context.AuditLogs
            .Where(a => a.ChangedAt >= from && a.ChangedAt <= to)
            .AsNoTracking()
            .OrderByDescending(a => a.ChangedAt)
            .ToListAsync();
}
