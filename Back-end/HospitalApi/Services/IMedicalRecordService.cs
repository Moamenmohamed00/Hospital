using HospitalApi.DTOs;

namespace HospitalApi.Services;

public interface IMedicalRecordService
{
    Task<PagedResult<MedicalRecordResponseDto>> GetAllPagedAsync(PaginationParams p);
    Task<IEnumerable<MedicalRecordResponseDto>> GetAllAsync();
    Task<MedicalRecordResponseDto?> GetByIdAsync(int id);
    Task<MedicalRecordResponseDto> CreateAsync(CreateMedicalRecordDto dto);
    Task<MedicalRecordResponseDto?> UpdateAsync(int id, UpdateMedicalRecordDto dto);
}
