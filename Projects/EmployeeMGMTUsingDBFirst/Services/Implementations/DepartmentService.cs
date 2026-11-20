using EmployeeMGMTUsingDBFirst.Models;
using EmployeeMGMTUsingDBFirst.Repositories.Interfaces;
using EmployeeMGMTUsingDBFirst.Services.Interfaces;

namespace EmployeeMGMTUsingDBFirst.Services.Implementations;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;

    public DepartmentService(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Department> AddAsync(Department department)
    {
        return await _repository.AddAsync(department);
    }

    public async Task<bool> UpdateAsync(int id, Department department)
    {
        return await _repository.UpdateAsync(id, department);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}