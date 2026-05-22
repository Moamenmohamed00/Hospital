using HospitalApi.Models;

namespace HospitalApi.Repositories;

public interface IMedicalRecordRepository
{
    Task<(IEnumerable<MedicalRecord> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize);
    Task<IEnumerable<MedicalRecord>> GetAllAsync();
    Task<MedicalRecord?> GetByIdAsync(int id);
    Task<MedicalRecord> AddAsync(MedicalRecord record);
    Task<MedicalRecord?> UpdateAsync(MedicalRecord record);
}
