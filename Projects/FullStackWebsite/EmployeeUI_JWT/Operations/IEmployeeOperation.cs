using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeUI_JWT.Models;

namespace EmployeeUI_JWT.Operations
{
    public interface IEmployeeOperation
    {
        List<Employee>GetEmployees();
        Employee CreateEmployee(Employee employee);
    }
}