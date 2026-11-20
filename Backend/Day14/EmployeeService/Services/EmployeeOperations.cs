using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Data;
using EmployeeService.Models;
using EmployeeService.Operations;
// Mummy -->
namespace EmployeeService.Services
{
  public class EmployeeOperations : IEmployeeOperations
  {
    EmployeeDbContext context=new EmployeeDbContext(); // We are doing tight coupling here...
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