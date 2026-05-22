using HospitalApi.Models;

namespace HospitalApi.Repositories;

public interface IPrescriptionRepository
{
    Task<IEnumerable<Prescription>> GetAllAsync();
    Task<Prescription?> GetByIdAsync(int id);
    Task<IEnumerable<Prescription>> GetByRecordIdAsync(int recordId);
    Task<Prescription> AddAsync(Prescription prescription);
    Task<bool> DeleteAsync(int id);
}
