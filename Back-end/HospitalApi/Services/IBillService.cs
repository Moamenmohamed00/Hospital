using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IBillService
{
    Task<PagedResult<BillResponseDto>> GetAllPagedAsync(PaginationParams p);
    Task<IEnumerable<BillResponseDto>> GetAllAsync();
    Task<BillResponseDto?> GetByIdAsync(int id);
    Task<BillResponseDto> CreateAsync(CreateBillDto dto);
    Task<bool> UpdatePaymentStatusAsync(int id, UpdateBillPaymentDto dto);
}
