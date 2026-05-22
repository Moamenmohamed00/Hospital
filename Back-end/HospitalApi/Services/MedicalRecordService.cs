using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IMedicalRecordRepository _repo;

    public MedicalRecordService(IMedicalRecordRepository repo) => _repo = repo;

    public async Task<PagedResult<MedicalRecordResponseDto>> GetAllPagedAsync(PaginationParams p)
    {
        var (items, totalCount) = await _repo.GetAllPagedAsync(p.Page, p.PageSize);
        return new PagedResult<MedicalRecordResponseDto>
        {
            Data = items.Select(ToDto),
            Page = p.Page,
            PageSize = p.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<IEnumerable<MedicalRecordResponseDto>> GetAllAsync()
    {
        var records = await _repo.GetAllAsync();
        return records.Select(ToDto);
    }

    public async Task<MedicalRecordResponseDto?> GetByIdAsync(int id)
    {
        var record = await _repo.GetByIdAsync(id);
        return record is null ? null : ToDto(record);
    }

    public async Task<MedicalRecordResponseDto> CreateAsync(CreateMedicalRecordDto dto)
    {
        var record = new MedicalRecord
        {
            PatientId     = dto.PatientId,
            DoctorId      = dto.DoctorId,
            AppointmentId = dto.AppointmentId,
            Diagnosis     = dto.Diagnosis,
            Treatment     = dto.Treatment,
            VisitNotes    = dto.VisitNotes
        };
        var created = await _repo.AddAsync(record);
        var fetched = await _repo.GetByIdAsync(created.RecordId);
        return ToDto(fetched!);
    }

    public async Task<MedicalRecordResponseDto?> UpdateAsync(int id, UpdateMedicalRecordDto dto)
    {
        var record = new MedicalRecord
        {
            RecordId   = id,
            Diagnosis  = dto.Diagnosis,
            Treatment  = dto.Treatment,
            VisitNotes = dto.VisitNotes
        };
        var updated = await _repo.UpdateAsync(record);
        if (updated is null) return null;
        var fetched = await _repo.GetByIdAsync(id);
        return fetched is null ? null : ToDto(fetched);
    }

    // ── Mapping ────────────────────────────────────────────────────────────
    private static MedicalRecordResponseDto ToDto(MedicalRecord r) => new()
    {
        RecordId      = r.RecordId,
        PatientId     = r.PatientId,
        PatientName   = r.Patient?.FullName,
        DoctorId      = r.DoctorId,
        DoctorName    = r.Doctor?.FullName,
        AppointmentId = r.AppointmentId,
        Diagnosis     = r.Diagnosis,
        Treatment     = r.Treatment,
        VisitNotes    = r.VisitNotes,
        CreatedAt     = r.CreatedAt
    };
}
