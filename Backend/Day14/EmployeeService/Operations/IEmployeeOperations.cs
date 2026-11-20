using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;
// papa.....
namespace EmployeeService.Operations
{
    // Blocking operations . Recommended apply TPL.
    public interface IEmployeeOperations
    { 

        
        public List<Employee> GetEmployees();
        public Employee CreateEmployee(Employee employee);
    }
}