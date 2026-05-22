using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IAppointmentService
{
    Task<PagedResult<AppointmentResponseDto>> GetAllPagedAsync(PaginationParams p);
    Task<IEnumerable<AppointmentResponseDto>> GetAllAsync();
    Task<AppointmentResponseDto?> GetByIdAsync(int id);
    Task<AppointmentResponseDto> CreateAsync(CreateAppointmentDto dto);
    Task<AppointmentResponseDto?> UpdateAsync(int id, UpdateAppointmentDto dto);
    Task<bool> DeleteAsync(int id);
}
