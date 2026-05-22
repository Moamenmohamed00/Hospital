using HospitalApi.Data;
using HospitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly HospitalManagementSystemContext _context;

    public DepartmentRepository(HospitalManagementSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
        => await _context.Departments.AsNoTracking().ToListAsync();

    public async Task<Department?> GetByIdAsync(int id)
        => await _context.Departments.AsNoTracking()
            .FirstOrDefaultAsync(d => d.DepartmentId == id);

    public async Task<Department> AddAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return department;
    }

    public async Task<Department?> UpdateAsync(Department department)
    {
        var existing = await _context.Departments.FindAsync(department.DepartmentId);
        if (existing is null) return null;

        existing.DepartmentName = department.DepartmentName;
        existing.Location       = department.Location;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department is null) return false;

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return true;
    }
}
