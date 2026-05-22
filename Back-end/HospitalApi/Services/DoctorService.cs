using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _repo;

    public DoctorService(IDoctorRepository repo) => _repo = repo;

    public async Task<IEnumerable<DoctorResponseDto>> GetAllAsync()
    {
        var doctors = await _repo.GetAllAsync();
        return doctors.Select(ToDto);
    }

    public async Task<DoctorResponseDto?> GetByIdAsync(int id)
    {
        var doctor = await _repo.GetByIdAsync(id);
        return doctor is null ? null : ToDto(doctor);
    }

    public async Task<DoctorResponseDto> CreateAsync(CreateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            FullName       = dto.FullName,
            Specialization = dto.Specialization,
            PhoneNumber    = dto.PhoneNumber,
            Salary         = dto.Salary,
            DepartmentId   = dto.DepartmentId
        };
        var created = await _repo.AddAsync(doctor);
        return ToDto(created);
    }

    public async Task<DoctorResponseDto?> UpdateAsync(int id, UpdateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            DoctorId       = id,
            FullName       = dto.FullName,
            Specialization = dto.Specialization,
            PhoneNumber    = dto.PhoneNumber,
            Salary         = dto.Salary,
            DepartmentId   = dto.DepartmentId
        };
        var updated = await _repo.UpdateAsync(doctor);
        return updated is null ? null : ToDto(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    // ── Mapping ────────────────────────────────────────────────────────────
    private static DoctorResponseDto ToDto(Doctor d) => new()
    {
        DoctorId       = d.DoctorId,
        FullName       = d.FullName,
        Specialization = d.Specialization,
        PhoneNumber    = d.PhoneNumber,
        Salary         = d.Salary,
        DepartmentId   = d.DepartmentId,
        DepartmentName = d.Department?.DepartmentName
    };
}
