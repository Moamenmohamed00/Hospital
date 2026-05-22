using HospitalApi.Data;
using HospitalApi.DTOs;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class ViewRepository : IViewRepository
{
    private readonly HospitalManagementSystemContext _context;

    public ViewRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CompletedAppointmentsView>> GetCompletedAppointmentsAsync(
        PaginationParams pagination,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _context.CompletedAppointmentsViews.AsNoTracking();

        if (fromDate.HasValue)
            query = query.Where(v => v.AppointmentDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(v => v.AppointmentDate < toDate.Value);

        return await ToPagedResultAsync(
            query.OrderByDescending(v => v.AppointmentDate),
            pagination);
    }

    public async Task<IEnumerable<DailyAppointmentsSummary>> GetDailyAppointmentsSummaryAsync(
        DateOnly? fromDate,
        DateOnly? toDate)
    {
        var query = _context.DailyAppointmentsSummaries.AsNoTracking();

        if (fromDate.HasValue)
            query = query.Where(v => v.AppointmentDay >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(v => v.AppointmentDay <= toDate.Value);

        return await query
            .OrderByDescending(v => v.AppointmentDay)
            .ToListAsync();
    }

    public async Task<IEnumerable<DepartmentDoctorsView>> GetDepartmentDoctorsAsync()
        => await _context.DepartmentDoctorsViews.AsNoTracking().ToListAsync();

    public async Task<PagedResult<DoctorScheduleView>> GetDoctorScheduleAsync(
        PaginationParams pagination,
        int? doctorId,
        DateTime? fromDate,
        DateTime? toDate,
        string? status)
    {
        var query = _context.DoctorScheduleViews.AsNoTracking();

        if (doctorId.HasValue)
            query = query.Where(v => v.DoctorId == doctorId.Value);

        if (fromDate.HasValue)
            query = query.Where(v => v.AppointmentDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(v => v.AppointmentDate < toDate.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(v => v.Status == status);

        return await ToPagedResultAsync(
            query.OrderByDescending(v => v.AppointmentDate),
            pagination);
    }

    public async Task<PagedResult<PatientMedicalHistoryView>> GetPatientMedicalHistoryAsync(
        int patientId,
        PaginationParams pagination)
    {
        var query = _context.PatientMedicalHistoryViews
            .Where(v => v.PatientId == patientId)
            .AsNoTracking();

        return await ToPagedResultAsync(
            query.OrderByDescending(v => v.CreatedAt),
            pagination);
    }

    public async Task<PagedResult<UnpaidBillsView>> GetUnpaidBillsAsync(PaginationParams pagination)
    {
        var query = _context.UnpaidBillsViews
            .AsNoTracking()
            .OrderByDescending(v => v.IssuedDate);

        return await ToPagedResultAsync(query, pagination);
    }

    private static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        IQueryable<T> query,
        PaginationParams pagination)
    {
        var page = pagination.Page < 1 ? 1 : pagination.Page;
        var pageSize = pagination.PageSize < 1 ? 50 : pagination.PageSize;
        var totalCount = await query.CountAsync();

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<T>
        {
            Data = data,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
