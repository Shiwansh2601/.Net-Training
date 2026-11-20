using Day15_EmployeeService.Models;

namespace Day15_EmployeeService.Operations
{
    public interface IEmployeeOperations
    {


        public List<Employee> GetEmployees();
        public Employee CreateEmployee(Employee employee);
    }
}
