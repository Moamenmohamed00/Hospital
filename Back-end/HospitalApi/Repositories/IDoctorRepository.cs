using HospitalApi.Models;

namespace HospitalApi.Repositories;

public interface IDoctorRepository
{
    Task<IEnumerable<Doctor>> GetAllAsync();
    Task<Doctor?> GetByIdAsync(int id);
    Task<Doctor> AddAsync(Doctor doctor);
    Task<Doctor?> UpdateAsync(Doctor doctor);
    Task<bool> DeleteAsync(int id);
}
