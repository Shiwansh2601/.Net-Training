using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using EmployeeAPI.Repository;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Services
{
    public class EmployeeServices : IEmployeeService
    {

       private readonly HcltrainingDbAzureContext dbctxt;
        public EmployeeServices(HcltrainingDbAzureContext dbctxt)
        {
           this.dbctxt=dbctxt;
        }
        async Task<Employee> IEmployeeService.AddEmployee(Employee employee)
        {
             await dbctxt.Employees.AddAsync(employee);
            await dbctxt.SaveChangesAsync();
             return employee;
        }

        async Task<bool> IEmployeeService.DeleteEmployee(int id)
        {
           var res= await dbctxt.Employees.FindAsync(id);
            if (res != null)
            {
                dbctxt.Employees.Remove(res);
               await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<List<Employee>> IEmployeeService.GetAllEmployees()
        {
            return await dbctxt.Employees.ToListAsync();
        }

        async Task<Employee?> IEmployeeService.GetEmployeeById(int id)
        {
           return await dbctxt.Employees.FindAsync(id);
        }

        async Task<Employee?> IEmployeeService.UpdateEmployee(int id, Employee employee)
        {
          var res=await dbctxt.Employees.FindAsync(id);
            if (res != null)
            {
                res.Department=employee.Department;
                res.Email=employee.Email;
                res.EmployeeName=employee.EmployeeName;
                res.Salary=employee.Salary;
              await  dbctxt.SaveChangesAsync();
            }
            return employee;
        }
    }
}