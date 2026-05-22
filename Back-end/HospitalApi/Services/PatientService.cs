using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _repo;

    public PatientService(IPatientRepository repo) => _repo = repo;

    public async Task<IEnumerable<PatientResponseDto>> GetAllAsync()
    {
        var patients = await _repo.GetAllAsync();
        return patients.Select(ToDto);
    }

    public async Task<PatientResponseDto?> GetByIdAsync(int id)
    {
        var patient = await _repo.GetByIdAsync(id);
        return patient is null ? null : ToDto(patient);
    }

    public async Task<PatientResponseDto> CreateAsync(CreatePatientDto dto)
    {
        var patient = new Patient
        {
            FullName    = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Gender      = dto.Gender,
            PhoneNumber = dto.PhoneNumber,
            Address     = dto.Address,
            NationalId  = dto.NationalId,
            BloodType   = dto.BloodType
        };
        var created = await _repo.AddAsync(patient);
        return ToDto(created);
    }

    public async Task<PatientResponseDto?> UpdateAsync(int id, UpdatePatientDto dto)
    {
        var patient = new Patient
        {
            PatientId   = id,
            FullName    = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Gender      = dto.Gender,
            PhoneNumber = dto.PhoneNumber,
            Address     = dto.Address,
            BloodType   = dto.BloodType
        };
        var updated = await _repo.UpdateAsync(patient);
        return updated is null ? null : ToDto(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    // ── Mapping ────────────────────────────────────────────────────────────
    private static PatientResponseDto ToDto(Patient p) => new()
    {
        PatientId   = p.PatientId,
        FullName    = p.FullName,
        DateOfBirth = p.DateOfBirth,
        Gender      = p.Gender,
        PhoneNumber = p.PhoneNumber,
        Address     = p.Address,
        NationalId  = p.NationalId,
        BloodType   = p.BloodType
    };
}
