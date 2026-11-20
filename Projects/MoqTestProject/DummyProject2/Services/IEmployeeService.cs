using System.Collections.Generic;
using DummyProject.Models;

namespace DummyProject.Services
{
    public interface IEmployeeService
    {
        // Core business & data access operations
        List<Employee> GetAll();
        Employee? GetById(int id);
        int Create(Employee employee);
        int Update(Employee employee);
        string Delete(int id);

        // Descriptive business operations
        List<Employee> GetAllEmployees();
        Employee? GetEmployeeById(int id);
        List<Employee> GetEmployeesByDepartmentId(int departmentId);
        int AddEmployee(Employee employee);
        int UpdateEmployee(Employee employee);
        string DeleteEmployee(int id);
    }
}
