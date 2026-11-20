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