using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly HospitalManagementSystemContext _context;

    public DoctorRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Doctor>> GetAllAsync()
        => await _context.Doctors
            .Include(d => d.Department)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Doctor?> GetByIdAsync(int id)
        => await _context.Doctors
            .Include(d => d.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DoctorId == id);

    public async Task<Doctor> AddAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        return doctor;
    }

    public async Task<Doctor?> UpdateAsync(Doctor doctor)
    {
        var existing = await _context.Doctors.FindAsync(doctor.DoctorId);
        if (existing is null) return null;

        existing.FullName       = doctor.FullName;
        existing.Specialization = doctor.Specialization;
        existing.PhoneNumber    = doctor.PhoneNumber;
        existing.Salary         = doctor.Salary;
        existing.DepartmentId   = doctor.DepartmentId;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor is null) return false;

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();
        return true;
    }
}
