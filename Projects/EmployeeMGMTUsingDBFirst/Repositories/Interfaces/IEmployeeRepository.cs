using EmployeeMGMTUsingDBFirst.Models;

namespace EmployeeMGMTUsingDBFirst.Repositories.Interfaces;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee> AddAsync(Employee employee);
    Task<bool> UpdateAsync(int id, Employee employee);
    Task<bool> DeleteAsync(int id);

    Task<IEnumerable<Employee>> GetEmployeesWithDepartmentAsync();
}