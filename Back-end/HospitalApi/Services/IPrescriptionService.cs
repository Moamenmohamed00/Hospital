using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IPrescriptionService
{
    Task<IEnumerable<PrescriptionResponseDto>> GetAllAsync();
    Task<PrescriptionResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<PrescriptionResponseDto>> GetByRecordIdAsync(int recordId);
    Task<PrescriptionResponseDto> CreateAsync(CreatePrescriptionDto dto);
    Task<bool> DeleteAsync(int id);
}
