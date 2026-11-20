using Day15_EmployeeService.Data;
using Day15_EmployeeService.Models;
using Day15_EmployeeService.Operations;

namespace Day15_EmployeeService.Services
{
    public class EmployeeOperations : IEmployeeOperations   
    {
        EmployeeDbContext context = new EmployeeDbContext(); // We are doing tight coupling here...
        Employee IEmployeeOperations.CreateEmployee(Employee employee)
        {
            context.employees.Add(employee);// Table me one record add hoga locally ,but save krunga tab hoga.
            context.SaveChanges();   // Actually database me save hoga..

            // Non TPl-->SaveChanges()
            // TPl-> SaveChangesAsync()

            return employee;
        }

        List<Employee> IEmployeeOperations.GetEmployees()
        {
            return context.employees.ToList();
        }
    }
}
