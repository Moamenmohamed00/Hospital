using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class MedicalRecordRepository : IMedicalRecordRepository
{
    private readonly HospitalManagementSystemContext _context;

    public MedicalRecordRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<MedicalRecord> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize)
    {
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<MedicalRecord>> GetAllAsync()
        => await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .AsNoTracking()
            .ToListAsync();

    public async Task<MedicalRecord?> GetByIdAsync(int id)
        => await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Prescriptions)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.RecordId == id);

    public async Task<MedicalRecord> AddAsync(MedicalRecord record)
    {
        _context.MedicalRecords.Add(record);
        await _context.SaveChangesAsync();
        return record;
    }

    public async Task<MedicalRecord?> UpdateAsync(MedicalRecord record)
    {
        var existing = await _context.MedicalRecords.FindAsync(record.RecordId);
        if (existing is null) return null;

        existing.Diagnosis  = record.Diagnosis;
        existing.Treatment  = record.Treatment;
        existing.VisitNotes = record.VisitNotes;

        await _context.SaveChangesAsync();
        return existing;
    }
}
