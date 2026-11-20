using EmployeeMGMTUsingDBFirst.Models;
using EmployeeMGMTUsingDBFirst.Repositories.Interfaces;
using EmployeeMGMTUsingDBFirst.Services.Interfaces;

namespace EmployeeMGMTUsingDBFirst.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Employee> AddAsync(Employee employee)
    {
        return await _repository.AddAsync(employee);
    }

    public async Task<bool> UpdateAsync(int id, Employee employee)
    {
        return await _repository.UpdateAsync(id, employee);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Employee>> GetEmployeesWithDepartmentAsync()
    {
        return await _repository.GetEmployeesWithDepartmentAsync();
    }
}