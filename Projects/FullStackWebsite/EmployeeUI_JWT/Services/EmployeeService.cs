using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeUI_JWT.Data;
using EmployeeUI_JWT.Models;
using EmployeeUI_JWT.Operations;

namespace EmployeeUI_JWT.Services
{
  public class EmployeeService : IEmployeeOperation
  {
    
    public FullStackDbContext fullStackDbContext;

    public EmployeeService(FullStackDbContext fullStackDbContext)  // Dependancy Injection(Constructor injection )
    {
      this.fullStackDbContext = fullStackDbContext;
    }   
    
     Employee IEmployeeOperation.CreateEmployee(Employee employee)
    {
      fullStackDbContext.Employees.Add(employee);// Table me one record add hoga locally ,but save krunga tab hoga.
      fullStackDbContext.SaveChanges();   // Actually database me save hoga..

      // Non TPl-->SaveChanges()
      // TPl-> SaveChangesAsync()

      return employee;
    }

    List<Employee> IEmployeeOperation.GetEmployees()
    {
      return fullStackDbContext.Employees.ToList();
    }
  }
}