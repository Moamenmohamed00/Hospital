using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly HospitalManagementSystemContext _context;

    public PatientRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Patient>> GetAllAsync()
        => await _context.Patients.AsNoTracking().ToListAsync();

    public async Task<Patient?> GetByIdAsync(int id)
        => await _context.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.PatientId == id);

    public async Task<Patient> AddAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<Patient?> UpdateAsync(Patient patient)
    {
        var existing = await _context.Patients.FindAsync(patient.PatientId);
        if (existing is null) return null;

        existing.FullName    = patient.FullName;
        existing.DateOfBirth = patient.DateOfBirth;
        existing.Gender      = patient.Gender;
        existing.PhoneNumber = patient.PhoneNumber;
        existing.Address     = patient.Address;
        existing.BloodType   = patient.BloodType;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient is null) return false;

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }
}
