using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repo;

    public AppointmentService(IAppointmentRepository repo) => _repo = repo;

    public async Task<PagedResult<AppointmentResponseDto>> GetAllPagedAsync(PaginationParams p)
    {
        var (items, totalCount) = await _repo.GetAllPagedAsync(p.Page, p.PageSize);
        return new PagedResult<AppointmentResponseDto>
        {
            Data = items.Select(ToDto),
            Page = p.Page,
            PageSize = p.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetAllAsync()
    {
        var appointments = await _repo.GetAllAsync();
        return appointments.Select(ToDto);
    }

    public async Task<AppointmentResponseDto?> GetByIdAsync(int id)
    {
        var appointment = await _repo.GetByIdAsync(id);
        return appointment is null ? null : ToDto(appointment);
    }

    public async Task<AppointmentResponseDto> CreateAsync(CreateAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            PatientId       = dto.PatientId,
            DoctorId        = dto.DoctorId,
            AppointmentDate = dto.AppointmentDate,
            Status          = "Scheduled",
            Notes           = dto.Notes
        };
        var created = await _repo.AddAsync(appointment);
        // Re-fetch to get Patient/Doctor names
        var fetched = await _repo.GetByIdAsync(created.AppointmentId);
        return ToDto(fetched!);
    }

    public async Task<AppointmentResponseDto?> UpdateAsync(int id, UpdateAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            AppointmentId   = id,
            AppointmentDate = dto.AppointmentDate,
            Status          = dto.Status,
            Notes           = dto.Notes
        };
        var updated = await _repo.UpdateAsync(appointment);
        if (updated is null) return null;
        var fetched = await _repo.GetByIdAsync(id);
        return fetched is null ? null : ToDto(fetched);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    // ── Mapping ────────────────────────────────────────────────────────────
    private static AppointmentResponseDto ToDto(Appointment a) => new()
    {
        AppointmentId   = a.AppointmentId,
        PatientId       = a.PatientId,
        PatientName     = a.Patient?.FullName,
        DoctorId        = a.DoctorId,
        DoctorName      = a.Doctor?.FullName,
        AppointmentDate = a.AppointmentDate,
        Status          = a.Status,
        Notes           = a.Notes
    };
}
