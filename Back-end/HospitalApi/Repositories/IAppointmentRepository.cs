using HospitalApi.Models;

namespace HospitalApi.Repositories;

public interface IAppointmentRepository
{
    Task<(IEnumerable<Appointment> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize);
    Task<IEnumerable<Appointment>> GetAllAsync();
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment> AddAsync(Appointment appointment);
    Task<Appointment?> UpdateAsync(Appointment appointment);
    Task<bool> DeleteAsync(int id);
}
