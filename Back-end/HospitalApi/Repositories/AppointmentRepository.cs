using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly HospitalManagementSystemContext _context;

    public AppointmentRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Appointment> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize)
    {
        var query = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsNoTracking()
            .OrderByDescending(a => a.AppointmentDate);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync()
        => await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Appointment?> GetByIdAsync(int id)
        => await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AppointmentId == id);

    public async Task<Appointment> AddAsync(Appointment appointment)
    {
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<Appointment?> UpdateAsync(Appointment appointment)
    {
        var existing = await _context.Appointments.FindAsync(appointment.AppointmentId);
        if (existing is null) return null;

        existing.AppointmentDate = appointment.AppointmentDate;
        existing.Status          = appointment.Status;
        existing.Notes           = appointment.Notes;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null) return false;

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }
}
