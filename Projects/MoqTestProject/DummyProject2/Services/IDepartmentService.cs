using System.Collections.Generic;
using DummyProject.Models;

namespace DummyProject.Services
{
    public interface IDepartmentService
    {
        // Core business & data access operations
        List<Department> GetAll();
        Department? GetById(int id);
        Department Add(Department department);
        Department? Update(Department department);
        bool Delete(int id);

        // Descriptive business operations
        List<Department> GetAllDepartments();
        Department? GetDepartmentById(int id);
        Department? GetDepartmentWithEmployees(int id);
        Department AddDepartment(Department department);
        Department? UpdateDepartment(Department department);
        bool DeleteDepartment(int id);
    }
}
