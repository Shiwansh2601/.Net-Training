using EmployeeMGMTUsingDBFirst.Models;

namespace EmployeeMGMTUsingDBFirst.Repositories.Interfaces;

public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task<Department> AddAsync(Department department);
    Task<bool> UpdateAsync(int id, Department department);
    Task<bool> DeleteAsync(int id);
}