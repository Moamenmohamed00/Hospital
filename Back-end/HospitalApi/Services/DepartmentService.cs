using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;

    public DepartmentService(IDepartmentRepository repo) => _repo = repo;

    public async Task<IEnumerable<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _repo.GetAllAsync();
        return departments.Select(ToDto);
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
    {
        var department = await _repo.GetByIdAsync(id);
        return department is null ? null : ToDto(department);
    }

    public async Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName,
            Location       = dto.Location
        };
        var created = await _repo.AddAsync(department);
        return ToDto(created);
    }

    public async Task<DepartmentResponseDto?> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentId   = id,
            DepartmentName = dto.DepartmentName,
            Location       = dto.Location
        };
        var updated = await _repo.UpdateAsync(department);
        return updated is null ? null : ToDto(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    // ── Mapping ────────────────────────────────────────────────────────────
    private static DepartmentResponseDto ToDto(Department d) => new()
    {
        DepartmentId   = d.DepartmentId,
        DepartmentName = d.DepartmentName,
        Location       = d.Location
    };
}
