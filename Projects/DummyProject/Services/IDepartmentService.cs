using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Models;

namespace DummyProject.Services
{
    public interface IDepartmentService
    {
         List<Department> GetAllDepartment();

        Department GetById(int id);

        int Add(Department department);

        int Update(Department department);

        int Delete(int id);
    }
}