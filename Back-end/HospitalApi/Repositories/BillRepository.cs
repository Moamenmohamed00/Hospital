using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class BillRepository : IBillRepository
{
    private readonly HospitalManagementSystemContext _context;

    public BillRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Bill> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize)
    {
        var query = _context.Bills
            .Include(b => b.Patient)
            .AsNoTracking()
            .OrderByDescending(b => b.IssuedDate);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<Bill>> GetAllAsync()
        => await _context.Bills
            .Include(b => b.Patient)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Bill?> GetByIdAsync(int id)
        => await _context.Bills
            .Include(b => b.Patient)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.BillId == id);

    public async Task<Bill> AddAsync(Bill bill)
    {
        _context.Bills.Add(bill);
        await _context.SaveChangesAsync();
        return bill;
    }

    public async Task<bool> UpdatePaymentStatusAsync(int id, string paymentStatus)
    {
        var bill = await _context.Bills.FindAsync(id);
        if (bill is null) return false;

        bill.PaymentStatus = paymentStatus;
        await _context.SaveChangesAsync();
        return true;
    }
}
