using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace DummyProject.Repositories
{
    public interface IDepartmentRepository
    {
        List<Department> GetAll();
        Department GetById(int Id);

        Department Add(Department department);
        Department Update(Department department);
        int Delete(int Id);
        
    }
}