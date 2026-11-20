using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Middleware.Models;
using Middleware.Operations;

namespace Middleware.Services
{
  public class EmployeeOperations : IEmployeeOperations
  {
    List<Employee> IEmployeeOperations.GetAll()
    {
      List<Employee> employees=new List<Employee>();
      Employee employee=new Employee();
      employee.Id=1;
      employee.Name="Shuwid";

      employees.Add(employee);

      return employees;
    }
  }
}