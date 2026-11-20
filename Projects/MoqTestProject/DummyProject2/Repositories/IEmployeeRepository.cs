using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DummyProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace DummyProject.Repositories
{
    public interface IEmployeeRepository
    {
        Employee GetById(int Id);
        List<Employee> GetAll();
        int Create(Employee employee);
        int Update(Employee employee);
        String Delete(int Id);
    }
}