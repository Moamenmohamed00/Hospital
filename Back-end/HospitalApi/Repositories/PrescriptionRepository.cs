using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class PrescriptionRepository : IPrescriptionRepository
{
    private readonly HospitalManagementSystemContext _context;

    public PrescriptionRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Prescription>> GetAllAsync()
        => await _context.Prescriptions.AsNoTracking().ToListAsync();

    public async Task<Prescription?> GetByIdAsync(int id)
        => await _context.Prescriptions.AsNoTracking()
            .FirstOrDefaultAsync(p => p.PrescriptionId == id);

    public async Task<IEnumerable<Prescription>> GetByRecordIdAsync(int recordId)
        => await _context.Prescriptions
            .Where(p => p.RecordId == recordId)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Prescription> AddAsync(Prescription prescription)
    {
        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();
        return prescription;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var prescription = await _context.Prescriptions.FindAsync(id);
        if (prescription is null) return false;

        _context.Prescriptions.Remove(prescription);
        await _context.SaveChangesAsync();
        return true;
    }
}
