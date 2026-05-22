using HospitalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = "Admin")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _service;
    public AuditLogsController(IAuditLogService service) => _service = service;

    /// <summary>Get all audit log entries. Role: Admin only</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>Get audit logs by table name. Role: Admin only</summary>
    [HttpGet("table/{tableName}")]
    public async Task<IActionResult> GetByTable(string tableName)
        => Ok(await _service.GetByTableAsync(tableName));

    /// <summary>Get audit logs in a date range. Role: Admin only</summary>
    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
        => Ok(await _service.GetByDateRangeAsync(from, to));
}
