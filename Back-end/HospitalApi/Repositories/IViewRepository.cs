using HospitalApi.Models;
using HospitalApi.DTOs;

namespace HospitalApi.Repositories;

public interface IViewRepository
{
    Task<PagedResult<CompletedAppointmentsView>> GetCompletedAppointmentsAsync(PaginationParams pagination, DateTime? fromDate, DateTime? toDate);
    Task<IEnumerable<DailyAppointmentsSummary>> GetDailyAppointmentsSummaryAsync(DateOnly? fromDate, DateOnly? toDate);
    Task<IEnumerable<DepartmentDoctorsView>> GetDepartmentDoctorsAsync();
    Task<PagedResult<DoctorScheduleView>> GetDoctorScheduleAsync(PaginationParams pagination, int? doctorId, DateTime? fromDate, DateTime? toDate, string? status);
    Task<PagedResult<PatientMedicalHistoryView>> GetPatientMedicalHistoryAsync(int patientId, PaginationParams pagination);
    Task<PagedResult<UnpaidBillsView>> GetUnpaidBillsAsync(PaginationParams pagination);
}
