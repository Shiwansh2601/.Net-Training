using EmployeeMGMTUsingDBFirst.Models;

namespace EmployeeMGMTUsingDBFirst.Services.Interfaces;

public interface IDepartmentService
{
    Task<IEnumerable<Department>> GetAllAsync();

    Task<Department?> GetByIdAsync(int id);

    Task<Department> AddAsync(Department department);

    Task<bool> UpdateAsync(int id, Department department);

    Task<bool> DeleteAsync(int id);
}