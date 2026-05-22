using HospitalApi.DTOs;
using HospitalApi.Models;
using HospitalApi.Repositories;

namespace HospitalApi.Services;

public class BillService : IBillService
{
    private readonly IBillRepository _repo;

    public BillService(IBillRepository repo) => _repo = repo;

    public async Task<PagedResult<BillResponseDto>> GetAllPagedAsync(PaginationParams p)
    {
        var (items, totalCount) = await _repo.GetAllPagedAsync(p.Page, p.PageSize);
        return new PagedResult<BillResponseDto>
        {
            Data = items.Select(ToDto),
            Page = p.Page,
            PageSize = p.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<IEnumerable<BillResponseDto>> GetAllAsync()
    {
        var bills = await _repo.GetAllAsync();
        return bills.Select(ToDto);
    }

    public async Task<BillResponseDto?> GetByIdAsync(int id)
    {
        var bill = await _repo.GetByIdAsync(id);
        return bill is null ? null : ToDto(bill);
    }

    public async Task<BillResponseDto> CreateAsync(CreateBillDto dto)
    {
        var bill = new Bill
        {
            PatientId     = dto.PatientId,
            TotalAmount   = dto.TotalAmount,
            PaymentStatus = "Unpaid"
        };
        var created = await _repo.AddAsync(bill);
        var fetched = await _repo.GetByIdAsync(created.BillId);
        return ToDto(fetched!);
    }

    public Task<bool> UpdatePaymentStatusAsync(int id, UpdateBillPaymentDto dto)
        => _repo.UpdatePaymentStatusAsync(id, dto.PaymentStatus);

    // ── Mapping ────────────────────────────────────────────────────────────
    private static BillResponseDto ToDto(Bill b) => new()
    {
        BillId        = b.BillId,
        PatientId     = b.PatientId,
        PatientName   = b.Patient?.FullName,
        TotalAmount   = b.TotalAmount,
        PaymentStatus = b.PaymentStatus,
        IssuedDate    = b.IssuedDate
    };
}
