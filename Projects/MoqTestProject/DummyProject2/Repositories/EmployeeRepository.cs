using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Data;
using DummyProject.Models;

namespace DummyProject.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
       
        DummyProjectContext Context;
        public EmployeeRepository(DummyProjectContext Context)
        {
            this.Context = Context;
           
        }

        int IEmployeeRepository.Create(Employee employee)
        {
             Context.employees.Add(employee);
            
             return Context.SaveChanges();
        }
        string IEmployeeRepository.Delete(int Id)
        {
            var emp = Context.employees.FirstOrDefault(a=>a.EId==Id);
            Context.employees.Remove(emp);
            Context.SaveChanges();
            return "Record Successfully Delete";
        }

        List<Employee> IEmployeeRepository.GetAll()
        {
            return Context.employees.ToList();
        }

        Employee IEmployeeRepository.GetById(int Id)
        {
            var result = Context.employees.FirstOrDefault(a=>a.EId==Id);
            return result;
        }

        int IEmployeeRepository.Update(Employee employee)
        {
            Context.employees.Update(employee);
            return Context.SaveChanges();
        }
    }
}