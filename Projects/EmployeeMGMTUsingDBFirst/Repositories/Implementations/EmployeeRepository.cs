using EmployeeMGMTUsingDBFirst.Models;
using EmployeeMGMTUsingDBFirst.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMGMTUsingDBFirst.Repositories.Implementations;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly EmployeeManagementDbContext _context;

    public EmployeeRepository(EmployeeManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee> AddAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<bool> UpdateAsync(int id, Employee employee)
    {
        var existing = await _context.Employees.FindAsync(id);

        if (existing == null)
            return false;

        existing.FirstName = employee.FirstName;
        existing.LastName = employee.LastName;
        existing.JobTitle = employee.JobTitle;
        existing.Salary = employee.Salary;
        existing.HireDate = employee.HireDate;
        existing.DepartmentId = employee.DepartmentId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null)
            return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Employee>> GetEmployeesWithDepartmentAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .ToListAsync();
    }
}