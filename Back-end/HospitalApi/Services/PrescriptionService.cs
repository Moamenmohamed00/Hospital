using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _repo;

    public PrescriptionService(IPrescriptionRepository repo) => _repo = repo;

    public async Task<IEnumerable<PrescriptionResponseDto>> GetAllAsync()
    {
        var prescriptions = await _repo.GetAllAsync();
        return prescriptions.Select(ToDto);
    }

    public async Task<PrescriptionResponseDto?> GetByIdAsync(int id)
    {
        var prescription = await _repo.GetByIdAsync(id);
        return prescription is null ? null : ToDto(prescription);
    }

    public async Task<IEnumerable<PrescriptionResponseDto>> GetByRecordIdAsync(int recordId)
    {
        var prescriptions = await _repo.GetByRecordIdAsync(recordId);
        return prescriptions.Select(ToDto);
    }

    public async Task<PrescriptionResponseDto> CreateAsync(CreatePrescriptionDto dto)
    {
        var prescription = new Prescription
        {
            RecordId       = dto.RecordId,
            MedicationName = dto.MedicationName,
            Dosage         = dto.Dosage,
            Instructions   = dto.Instructions
        };
        var created = await _repo.AddAsync(prescription);
        return ToDto(created);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    // ── Mapping ────────────────────────────────────────────────────────────
    private static PrescriptionResponseDto ToDto(Prescription p) => new()
    {
        PrescriptionId = p.PrescriptionId,
        RecordId       = p.RecordId,
        MedicationName = p.MedicationName,
        Dosage         = p.Dosage,
        Instructions   = p.Instructions
    };
}
