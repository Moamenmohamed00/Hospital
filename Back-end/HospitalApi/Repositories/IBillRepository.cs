using HospitalApi.Models;

namespace HospitalApi.Repositories;

public interface IBillRepository
{
    Task<(IEnumerable<Bill> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize);
    Task<IEnumerable<Bill>> GetAllAsync();
    Task<Bill?> GetByIdAsync(int id);
    Task<Bill> AddAsync(Bill bill);
    Task<bool> UpdatePaymentStatusAsync(int id, string paymentStatus);
}
