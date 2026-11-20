using EmployeeMGMTUsingDBFirst.Models;
using EmployeeMGMTUsingDBFirst.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMGMTUsingDBFirst.Repositories.Implementations;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly EmployeeManagementDbContext _context;

    public DepartmentRepository(EmployeeManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.Departments.FindAsync(id);
    }

    public async Task<Department> AddAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return department;
    }

    public async Task<bool> UpdateAsync(int id, Department department)
    {
        var existing = await _context.Departments.FindAsync(id);

        if (existing == null)
            return false;

        existing.DepartmentName = department.DepartmentName;
        existing.Location = department.Location;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _context.Departments.FindAsync(id);

        if (department == null)
            return false;

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return true;
    }
}