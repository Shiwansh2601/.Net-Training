using EmployeeService.Operations;
using EmployeeService.Models;
using EmployeeService.Data;
// Mummy -->
namespace EmployeeService.Services
{
  public class EmployeeOperations : IEmployeeOperations
  {
    //  EmployeeDbContext context=new EmployeeDbContext(); // We are doing tight coupling here...

    public EmployeeDbContext employeeDbContext;

    public EmployeeOperations(EmployeeDbContext _employeeDbContext)  // Dependancy Injection(Constructor injection )
    {
      this.employeeDbContext = _employeeDbContext;
    }
    Employee IEmployeeOperations.CreateEmployee(Employee employee)
    {
      employeeDbContext.employees.Add(employee);// Table me one record add hoga locally ,but save krunga tab hoga.
      employeeDbContext.SaveChanges();   // Actually database me save hoga..

      // Non TPl-->SaveChanges()
      // TPl-> SaveChangesAsync()

      return employee;
    }

    List<Employee> IEmployeeOperations.GetEmployees()
    {
      return employeeDbContext.employees.ToList();
    }
  }
}