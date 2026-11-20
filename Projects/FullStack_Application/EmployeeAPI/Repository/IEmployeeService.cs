using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;

namespace EmployeeAPI.Repository
{
    public interface IEmployeeService
    {
         Task<List<Employee>> GetAllEmployees();
    Task<Employee?> GetEmployeeById(int id);
    Task<Employee> AddEmployee(Employee employee);
    Task<Employee?> UpdateEmployee(int id, Employee employee);
    Task<bool> DeleteEmployee(int id);
    }
}